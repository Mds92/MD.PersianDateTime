using System;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class PropertyTests
{
    [Fact]
    public void DateAndTimeParts_AreReadFromPersianCalendar()
    {
        var date = new PersianDateTime(1393, 9, 14, 13, 50, 27, 123);

        Assert.Equal(1393, date.Year);
        Assert.Equal(9, date.Month);
        Assert.Equal(14, date.Day);
        Assert.Equal(13, date.Hour);
        Assert.Equal(1, date.ShortHour);
        Assert.Equal(50, date.Minute);
        Assert.Equal(27, date.Second);
        Assert.Equal(123, date.Millisecond);
        Assert.Equal(93, date.GetShortYear);
        Assert.Equal(DayOfWeek.Friday, date.DayOfWeek);
        Assert.Equal(new DateTime(2014, 12, 5, 13, 50, 27, 123), date.ToDateTime());
    }

    [Fact]
    public void MinValue_ReturnsDefaultsInsteadOfCalendarParts()
    {
        var min = PersianDateTime.MinValue;

        Assert.Equal(DateTime.MinValue, min.ToDateTime());
        Assert.Equal(default, min);
        Assert.Equal(1, min.Year);
        Assert.Equal(1, min.Month);
        Assert.Equal(1, min.Day);
        Assert.Equal(DayOfWeek.Monday, min.DayOfWeek);
        Assert.Equal(0, min.Hour);
        Assert.Equal(12, min.ShortHour);
        Assert.Equal(0, min.Minute);
        Assert.Equal(0, min.Second);
        Assert.Equal(0, min.Millisecond);
        Assert.Equal(0, min.GetWeekOfYear);
        Assert.Equal(0, min.GetWeekOfMonth);
        Assert.Equal(0, min.GetDayOfYear);
        Assert.False(min.IsLeapYear);
        Assert.Equal(31, min.GetMonthDays);
    }

    [Fact]
    public void MaxValue_WrapsDateTimeMaxValue()
    {
        Assert.Equal(DateTime.MaxValue, PersianDateTime.MaxValue.ToDateTime());
        Assert.True(PersianDateTime.MaxValue > PersianDateTime.MinValue);
    }

    [Fact]
    public void Now_ReturnsCurrentLocalTime()
    {
        var before = DateTime.Now;
        var now = PersianDateTime.Now.ToDateTime();
        var after = DateTime.Now;

        Assert.InRange(now, before, after);
    }

    [Fact]
    public void Today_ReturnsCurrentDateWithoutTime()
    {
        var before = DateTime.Today;
        var today = PersianDateTime.Today.ToDateTime();
        var after = DateTime.Today;

        Assert.InRange(today, before, after);
        Assert.Equal(TimeSpan.Zero, today.TimeOfDay);
    }

    [Fact]
    public void PersianNumber_IsFalseByDefaultAndCanBeSet()
    {
        var date = new PersianDateTime(1404, 1, 1);
        Assert.False(date.PersianNumber);

        date.PersianNumber = true;
        Assert.True(date.PersianNumber);
    }

    [Theory]
    [InlineData(23, PersianDayOfWeek.Saturday, DayOfWeek.Saturday, "شنبه", "ش")]
    [InlineData(24, PersianDayOfWeek.Sunday, DayOfWeek.Sunday, "یکشنبه", "ی")]
    [InlineData(25, PersianDayOfWeek.Monday, DayOfWeek.Monday, "دوشنبه", "د")]
    [InlineData(26, PersianDayOfWeek.Tuesday, DayOfWeek.Tuesday, "سه شنبه", "س")]
    [InlineData(27, PersianDayOfWeek.Wednesday, DayOfWeek.Wednesday, "چهارشنبه", "چ")]
    [InlineData(28, PersianDayOfWeek.Thursday, DayOfWeek.Thursday, "پنج شنبه", "پ")]
    [InlineData(29, PersianDayOfWeek.Friday, DayOfWeek.Friday, "جمعه", "ج")]
    public void DayOfWeekProperties_ReturnExpectedValues(int day, PersianDayOfWeek persianDayOfWeek, DayOfWeek dayOfWeek, string longName, string shortName)
    {
        var date = new PersianDateTime(1401, 7, day);

        Assert.Equal(persianDayOfWeek, date.PersianDayOfWeek);
        Assert.Equal(dayOfWeek, date.DayOfWeek);
        Assert.Equal(longName, date.GetLongDayOfWeekName);
        Assert.Equal(shortName, date.GetShortDayOfWeekName);
        Assert.Equal(longName, date.ToString("dddd"));
    }

    [Theory]
    [InlineData(1, "فروردین")]
    [InlineData(2, "اردیبهشت")]
    [InlineData(3, "خرداد")]
    [InlineData(4, "تیر")]
    [InlineData(5, "مرداد")]
    [InlineData(6, "شهریور")]
    [InlineData(7, "مهر")]
    [InlineData(8, "آبان")]
    [InlineData(9, "آذر")]
    [InlineData(10, "دی")]
    [InlineData(11, "بهمن")]
    [InlineData(12, "اسفند")]
    public void MonthNames_ReturnPersianName(int month, string expected)
    {
        var date = new PersianDateTime(1404, month, 1);

        Assert.Equal(expected, date.MonthName);
        Assert.Equal(expected, date.GetLongMonthName);
        Assert.Equal(expected, date.ToString("MMMM"));
        Assert.Equal(expected, PersianDateTime.GetPersianMonthName(month));
        Assert.Equal(month, date.GetMonthEnum(expected));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void GetPersianMonthName_ReturnsEmptyForInvalidMonth(int month)
    {
        Assert.Equal(string.Empty, PersianDateTime.GetPersianMonthName(month));
    }

    [Fact]
    public void GetMonthEnum_ThrowsForUnknownName()
    {
        Assert.Throws<ArgumentException>(() => new PersianDateTime(1404, 1, 1).GetMonthEnum("January"));
    }

    [Theory]
    [InlineData(1404, 1, 31)]
    [InlineData(1404, 2, 31)]
    [InlineData(1404, 3, 31)]
    [InlineData(1404, 4, 31)]
    [InlineData(1404, 5, 31)]
    [InlineData(1404, 6, 31)]
    [InlineData(1404, 7, 30)]
    [InlineData(1404, 8, 30)]
    [InlineData(1404, 9, 30)]
    [InlineData(1404, 10, 30)]
    [InlineData(1404, 11, 30)]
    [InlineData(1404, 12, 29)]
    [InlineData(1403, 12, 30)]
    public void GetMonthDays_ReturnsNumberOfDaysInMonth(int year, int month, int expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, month, 1).GetMonthDays);
    }

    [Theory]
    [InlineData(1399, true)]
    [InlineData(1403, true)]
    [InlineData(1404, false)]
    [InlineData(1405, false)]
    public void IsLeapYear_DetectsPersianLeapYears(int year, bool expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, 6, 1).IsLeapYear);
    }

    [Theory]
    [InlineData(1404, 1, 1, 1)]
    [InlineData(1404, 2, 1, 32)]
    [InlineData(1404, 7, 1, 187)]
    [InlineData(1404, 12, 29, 365)]
    [InlineData(1403, 12, 30, 366)]
    public void GetDayOfYear_ReturnsDayNumberInPersianYear(int year, int month, int day, int expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, month, day).GetDayOfYear);
    }

    [Theory]
    [InlineData(1404, 1, 1, 1)] // جمعه
    [InlineData(1404, 1, 2, 2)] // شنبه، شروع هفته جدید
    [InlineData(1404, 1, 8, 2)]
    [InlineData(1404, 1, 9, 3)]
    [InlineData(1404, 2, 1, 6)]
    public void GetWeekOfYear_StartsWeeksOnSaturday(int year, int month, int day, int expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, month, day).GetWeekOfYear);
    }

    [Theory]
    [InlineData(1404, 1, 1, 1)]
    [InlineData(1404, 1, 2, 2)]
    [InlineData(1404, 2, 1, 1)] // دوشنبه
    [InlineData(1404, 2, 5, 1)] // جمعه
    [InlineData(1404, 2, 6, 2)] // شنبه
    public void GetWeekOfMonth_StartsWeeksOnSaturday(int year, int month, int day, int expected)
    {
        Assert.Equal(expected, new PersianDateTime(year, month, day).GetWeekOfMonth);
    }

    [Theory]
    [InlineData(0, 12, "ق.ظ")]
    [InlineData(1, 1, "ق.ظ")]
    [InlineData(11, 11, "ق.ظ")]
    [InlineData(12, 12, "ب.ظ")]
    [InlineData(13, 1, "ب.ظ")]
    [InlineData(23, 11, "ب.ظ")]
    public void ShortHourAndAmPm_UseTwelveHourClock(int hour, int expectedShortHour, string expectedAmPm)
    {
        var date = new PersianDateTime(1404, 1, 1, hour, 0, 0);

        Assert.Equal(expectedShortHour, date.ShortHour);
        Assert.Equal(expectedAmPm, date.GetPersianAmPm);
    }

    [Fact]
    public void TimeOfDayProperties_FormatTime()
    {
        var date = new PersianDateTime(1393, 9, 14, 13, 47, 40, 530);

        Assert.Equal("13:47:40:530", date.TimeOfDay);
        Assert.Equal("ساعت 01:47:40:530 ب.ظ", date.LongTimeOfDay);
        Assert.Equal("01:47:40 ب.ظ", date.ShortTimeOfDay);
    }

    [Fact]
    public void TimeOfDayProperties_UsePersianDigitsWhenRequested()
    {
        var date = new PersianDateTime(1393, 9, 14, 13, 47, 40, 530) { PersianNumber = true };

        Assert.Equal("۱۳:۴۷:۴۰:۵۳۰", date.TimeOfDay);
        Assert.Equal("ساعت ۰۱:۴۷:۴۰:۵۳۰ ب.ظ", date.LongTimeOfDay);
        Assert.Equal("۰۱:۴۷:۴۰ ب.ظ", date.ShortTimeOfDay);
    }

    [Fact]
    public void Date_RemovesTimePart()
    {
        var date = new PersianDateTime(1404, 5, 26, 13, 47, 58, 900);

        Assert.Equal(new PersianDateTime(1404, 5, 26), date.Date);
        Assert.Equal(TimeSpan.Zero, date.Date.GetTime());
    }
}
