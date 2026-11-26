using System;
using System.Globalization;
using System.Linq;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class RegressionTests
{
    [Theory]
    [InlineData(0, 30, "12:30 ق.ظ")]
    [InlineData(11, 5, "11:05 ق.ظ")]
    [InlineData(12, 0, "12:00 ب.ظ")]
    [InlineData(13, 45, "01:45 ب.ظ")]
    [InlineData(23, 59, "11:59 ب.ظ")]
    public void ToShortTimeString_UsesTwelveHourClock(int hour, int minute, string expected)
    {
        var date = new PersianDateTime(1404, 1, 1, hour, minute, 0);
        Assert.Equal(expected, date.ToShortTimeString());
        Assert.Equal(expected, date.ToString("hh:mm tt"));
    }

    [Theory]
    [InlineData("1404/01/01 12:30 ق.ظ", 0)]
    [InlineData("1404/01/01 11:30 ق.ظ", 11)]
    [InlineData("1404/01/01 12:30 ب.ظ", 12)]
    [InlineData("1404/01/01 01:30 ب.ظ", 13)]
    [InlineData("1404/01/01 12:30", 12)]
    public void Parse_HandlesTwelveHourClock(string input, int expectedHour)
    {
        Assert.Equal(expectedHour, PersianDateTime.Parse(input).Hour);
    }

    [Fact]
    public void ShortTimeString_RoundTripsThroughParse()
    {
        for (var hour = 0; hour < 24; hour++)
        {
            var date = new PersianDateTime(1404, 1, 1, hour, 15, 0);
            var parsed = PersianDateTime.Parse($"{date.ToShortDateString()} {date.ToShortTimeString()}");
            Assert.Equal(date, parsed);
        }
    }

    [Fact]
    public void ToShortDate1String_PadsTwoDigitYear()
    {
        var date = new PersianDateTime(1405, 9, 5);
        Assert.EndsWith(" 05", date.ToShortDate1String());
    }

    [Fact]
    public void Equality_IsConsistentWithGetHashCodeAndComparison()
    {
        var baseDateTime = new DateTime(2025, 1, 1, 10, 0, 0);
        var first = new PersianDateTime(baseDateTime.AddTicks(1));
        var second = new PersianDateTime(baseDateTime.AddTicks(2));

        Assert.True(first < second);
        Assert.False(first == second);
        Assert.True(first != second);
        Assert.False(first.Equals(second));
        Assert.False(first.Equals((object)second));

        var same = new PersianDateTime(baseDateTime.AddTicks(1));
        Assert.True(first == same);
        Assert.True(first.Equals((object)same));
        Assert.Equal(first.GetHashCode(), same.GetHashCode());
    }

    [Fact]
    public void GetStartDayOfRamadan_EarlyInYear_ReturnsRamadanOfSamePersianYear()
    {
        var result = new PersianDateTime(1404, 1, 5).GetStartDayOfRamadan(0);
        var startOfRamadan = Assert.Single(result);
        Assert.Equal(1404, startOfRamadan.Year);
    }

    [Fact]
    public void GetStartDayOfRamadan_ReturnsEveryRamadanStartInPersianYear()
    {
        var hijriCalendar = new HijriCalendar();
        var expectedByPersianYear = Enumerable.Range(1300, 300)
            .Select(hijriYear => new PersianDateTime(hijriCalendar.ToDateTime(hijriYear, 9, 1, 0, 0, 0, 0)))
            .GroupBy(startOfRamadan => startOfRamadan.Year)
            .ToDictionary(group => group.Key, group => group.ToArray());

        // سال‌هایی هستند که دو بار شروع رمضان دارند، مثل 1369
        Assert.Equal(2, expectedByPersianYear[1369].Length);

        for (var year = 1300; year <= 1500; year++)
        {
            foreach (var (month, day) in new[] { (1, 1), (6, 31), (12, 29) })
            {
                var actual = new PersianDateTime(year, month, day).GetStartDayOfRamadan(0);
                Assert.Equal(expectedByPersianYear[year], actual);
            }
        }
    }

    [Theory]
    [InlineData(1404, 1, 1, 1404, 3, 31, 1)]
    [InlineData(1404, 3, 31, 1404, 4, 1, 2)]
    [InlineData(1404, 1, 1, 1404, 12, 29, 4)]
    [InlineData(1403, 12, 1, 1404, 1, 1, 2)]
    [InlineData(1403, 2, 1, 1404, 1, 1, 5)]
    [InlineData(1403, 3, 1, 1404, 4, 1, 6)]
    public void GetDifferenceQuarter_CountsPersianSeasonsInclusive(int year1, int month1, int day1, int year2, int month2, int day2, int expected)
    {
        var first = new PersianDateTime(year1, month1, day1);
        var second = new PersianDateTime(year2, month2, day2);
        Assert.Equal(expected, first.GetDifferenceQuarter(second));
        Assert.Equal(expected, second.GetDifferenceQuarter(first));
    }

    [Theory]
    [InlineData(1403, 12, 30, 1404, 1, 1, 1)]
    [InlineData(1404, 1, 1, 1404, 1, 31, 0)]
    [InlineData(1403, 5, 10, 1404, 7, 1, 14)]
    public void MonthDifference_UsesPersianMonths(int year1, int month1, int day1, int year2, int month2, int day2, int expected)
    {
        var first = new PersianDateTime(year1, month1, day1);
        var second = new PersianDateTime(year2, month2, day2);
        Assert.Equal(expected, first.MonthDifference(second));
        Assert.Equal(expected, second.MonthDifference(first));
    }

    [Fact]
    public void IsChristianDate_IsCultureInvariant()
    {
        using (new CultureScope("tr-TR"))
        {
            Assert.True(PersianDateTime.IsChristianDate("FRIDAY"));
            Assert.True(PersianDateTime.IsChristianDate("APRIL 1"));
        }
    }

    [Fact]
    public void ToHijri_ReturnsCorrectMonthName()
    {
        var date = new PersianDateTime(new HijriCalendar().ToDateTime(1446, 5, 10, 0, 0, 0, 0));
        var hijri = date.ToHijri();
        Assert.Equal(5, hijri.Month);
        Assert.Equal("جمادی الاولی", hijri.MonthName);
    }

    [Theory]
    [InlineData(1404, 7, 16, "چهارشنبه")]
    [InlineData(1404, 7, 17, "پنج شنبه")]
    public void GetLongDayOfWeekName_ReturnsCorrectName(int year, int month, int day, string expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, month, day).GetLongDayOfWeekName);
    }

    [Fact]
    public void Date_PreservesKindPersianNumberAndMinValue()
    {
        Assert.Equal(PersianDateTime.MinValue, PersianDateTime.MinValue.Date);

        var utc = new PersianDateTime(new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Utc)) { PersianNumber = true };
        var date = utc.Date;
        Assert.Equal(new DateTime(2025, 10, 9), date.ToDateTime());
        Assert.Equal(DateTimeKind.Utc, date.ToDateTime().Kind);
        Assert.True(date.PersianNumber);
    }

    [Fact]
    public void MinValue_HourMatchesUnderlyingDateTime()
    {
        Assert.Equal(0, PersianDateTime.MinValue.Hour);
        Assert.Equal("00:00", PersianDateTime.MinValue.ToString("HH:mm"));
    }

    [Fact]
    public void SetTime_KeepsDateKindAndPersianNumber()
    {
        var date = new PersianDateTime(new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Utc)) { PersianNumber = true };
        var result = date.SetTime(8, 5, 3, 2);
        Assert.Equal(new DateTime(2025, 10, 9, 8, 5, 3, 2), result.ToDateTime());
        Assert.Equal(DateTimeKind.Utc, result.ToDateTime().Kind);
        Assert.True(result.PersianNumber);
    }

    [Fact]
    public void AddOperator_KeepsPersianNumber()
    {
        var date = new PersianDateTime(1404, 1, 1) { PersianNumber = true };
        var result = date + TimeSpan.FromDays(1);
        Assert.Equal("۱۴۰۴/۰۱/۰۲", result.ToShortDateString());
    }

    [Fact]
    public void ElapsedTime_DoesNotRoundUpToNextUnit()
    {
        Assert.Equal("59 دقیقه قبل", new PersianDateTime(DateTime.Now.AddMinutes(-59.6)).ElapsedTime());
        Assert.Equal("23 ساعت قبل", new PersianDateTime(DateTime.Now.AddHours(-23.6)).ElapsedTime());
        Assert.Equal("1 روز قبل", new PersianDateTime(DateTime.Now.AddDays(-1.6)).ElapsedTime());
        Assert.Equal("1 ماه قبل", new PersianDateTime(DateTime.Now.AddDays(-50)).ElapsedTime());
    }

    [Theory]
    [InlineData(@"1404\05\26", 1404, 5, 26, 0, 0)]
    [InlineData(@"1404\5\6", 1404, 5, 6, 0, 0)]
    [InlineData(@"1404\05\26 13:47", 1404, 5, 26, 13, 47)]
    [InlineData(@"1404\05\26 01:47 ب.ظ", 1404, 5, 26, 13, 47)]
    public void Parse_AcceptsBackslashAsDateSeparator(string input, int year, int month, int day, int hour, int minute)
    {
        var expected = new PersianDateTime(year, month, day, hour, minute, 0);

        Assert.Equal(expected, PersianDateTime.Parse(input));
        Assert.True(PersianDateTime.TryParse(input, out var result));
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_AcceptsBackslashWithCustomSeparatorPattern()
    {
        Assert.Equal(new PersianDateTime(1404, 5, 26), PersianDateTime.Parse(@"1404\05\26", @"\."));
    }

    [Fact]
    public void ToString_WithWhitespaceFormatAndPersianNumber_ReturnsEmptyStringInsteadOfNull()
    {
        var date = new PersianDateTime(1404, 1, 1) { PersianNumber = true };
        Assert.Equal(string.Empty, date.ToString("   "));
    }

    [Fact]
    public void Parse_EmptyString_ReportsMissingDateInsteadOfArgumentNullException()
    {
        var exception = Assert.Throws<Exception>(() => PersianDateTime.Parse(""));
        Assert.Equal("عدد یا حرف ماه در رشته ورودی وجود ندارد", exception.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DerivedDates_KeepPersianNumber(bool persianNumber)
    {
        // 1404/05/26 یکشنبه است
        var date = new PersianDateTime(1404, 5, 26, 13, 47, 0) { PersianNumber = persianNumber };

        var firstDayOfWeek = date.GetFirstDayOfWeek();
        var weekend = date.GetPersianWeekend();
        var lastDayOfMonth = date.GetPersianDateOfLastDayOfMonth();
        var lastDayOfYear = date.GetPersianDateOfLastDayOfYear();
        var universalTime = date.ToUniversalTime();
        var startDaysOfRamadan = date.GetStartDayOfRamadan(0);

        Assert.Equal(new PersianDateTime(1404, 5, 25), firstDayOfWeek);
        Assert.Equal(new PersianDateTime(1404, 5, 31), weekend);
        Assert.Equal(new PersianDateTime(1404, 5, 31), lastDayOfMonth);
        Assert.Equal(new PersianDateTime(1404, 12, 29), lastDayOfYear);
        Assert.Equal(date.ToDateTime().ToUniversalTime(), universalTime.ToDateTime());
        Assert.NotEmpty(startDaysOfRamadan);

        Assert.Equal(persianNumber, firstDayOfWeek.PersianNumber);
        Assert.Equal(persianNumber, weekend.PersianNumber);
        Assert.Equal(persianNumber, lastDayOfMonth.PersianNumber);
        Assert.Equal(persianNumber, lastDayOfYear.PersianNumber);
        Assert.Equal(persianNumber, universalTime.PersianNumber);
        Assert.All(startDaysOfRamadan, startDayOfRamadan => Assert.Equal(persianNumber, startDayOfRamadan.PersianNumber));
    }

    [Fact]
    public void DerivedDates_UsePersianDigitsWhenSourceDoes()
    {
        var date = new PersianDateTime(1404, 5, 26) { PersianNumber = true };

        Assert.Equal("۱۴۰۴/۰۵/۲۵", date.GetFirstDayOfWeek().ToShortDateString());
        Assert.Equal("۱۴۰۴/۰۵/۳۱", date.GetPersianWeekend().ToShortDateString());
        Assert.Equal("۱۴۰۴/۰۵/۳۱", date.GetPersianDateOfLastDayOfMonth().ToShortDateString());
        Assert.Equal("۱۴۰۴/۱۲/۲۹", date.GetPersianDateOfLastDayOfYear().ToShortDateString());
    }
}
