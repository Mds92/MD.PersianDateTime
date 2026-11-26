using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class OperationsTests
{
    #region Constructors

    [Fact]
    public void Constructor_FromDateTime_KeepsValue()
    {
        var dateTime = new DateTime(2025, 10, 9, 15, 30, 45, 678, DateTimeKind.Utc);
        var date = new PersianDateTime(dateTime);

        Assert.Equal(dateTime, date.ToDateTime());
        Assert.Equal(DateTimeKind.Utc, date.ToDateTime().Kind);
        Assert.False(date.PersianNumber);
    }

    [Fact]
    public void Constructor_FromNullableDateTime_UsesMinValueForNull()
    {
        var dateTime = new DateTime(2025, 10, 9);

        Assert.Equal(PersianDateTime.MinValue, new PersianDateTime((DateTime?)null));
        Assert.Equal(dateTime, new PersianDateTime((DateTime?)dateTime).ToDateTime());
    }

    [Fact]
    public void Constructor_FromPersianParts_ConvertsToGregorian()
    {
        Assert.Equal(new DateTime(2025, 3, 21), new PersianDateTime(1404, 1, 1).ToDateTime());
        Assert.Equal(new DateTime(2025, 3, 21, 10, 20, 30), new PersianDateTime(1404, 1, 1, 10, 20, 30).ToDateTime());
        Assert.Equal(new DateTime(2025, 3, 21, 10, 20, 30, 400), new PersianDateTime(1404, 1, 1, 10, 20, 30, 400).ToDateTime());
    }

    [Theory]
    [InlineData(1404, 13, 1)]
    [InlineData(1404, 12, 30)]
    [InlineData(1404, 1, 0)]
    public void Constructor_ThrowsForInvalidDate(int year, int month, int day)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PersianDateTime(year, month, day));
    }

    #endregion

    #region Arithmetic

    [Fact]
    public void AddMethods_AddToUnderlyingDateTimeAndKeepPersianNumber()
    {
        var date = new PersianDateTime(1404, 1, 1, 10, 0, 0) { PersianNumber = true };
        var dateTime = date.ToDateTime();

        AssertAdded(dateTime.Add(TimeSpan.FromHours(30)), date.Add(TimeSpan.FromHours(30)));
        AssertAdded(dateTime.Add(TimeSpan.FromHours(30)), date + TimeSpan.FromHours(30));
        AssertAdded(dateTime.AddDays(-3), date.AddDays(-3));
        AssertAdded(dateTime.AddHours(5), date.AddHours(5));
        AssertAdded(dateTime.AddMinutes(-75), date.AddMinutes(-75));
        AssertAdded(dateTime.AddSeconds(3601), date.AddSeconds(3601));
        AssertAdded(dateTime.AddMilliseconds(1500), date.AddMilliseconds(1500));
        return;

        static void AssertAdded(DateTime expected, PersianDateTime actual)
        {
            Assert.Equal(expected, actual.ToDateTime());
            Assert.True(actual.PersianNumber);
        }
    }

    [Theory]
    [InlineData(1404, 1, 15, 3, 1404, 4, 15)]
    [InlineData(1404, 11, 10, 2, 1405, 1, 10)]
    [InlineData(1403, 6, 31, 1, 1403, 7, 30)]
    [InlineData(1404, 1, 31, -1, 1403, 12, 30)]
    public void AddMonths_UsesPersianMonths(int year, int month, int day, int months, int expectedYear, int expectedMonth, int expectedDay)
    {
        var result = new PersianDateTime(year, month, day) { PersianNumber = true }.AddMonths(months);

        Assert.Equal(new PersianDateTime(expectedYear, expectedMonth, expectedDay), result);
        Assert.True(result.PersianNumber);
    }

    [Theory]
    [InlineData(1404, 5, 26, 1, 1405, 5, 26)]
    [InlineData(1404, 5, 26, -4, 1400, 5, 26)]
    [InlineData(1403, 12, 30, 1, 1404, 12, 29)]
    public void AddYears_UsesPersianYears(int year, int month, int day, int years, int expectedYear, int expectedMonth, int expectedDay)
    {
        var result = new PersianDateTime(year, month, day) { PersianNumber = true }.AddYears(years);

        Assert.Equal(new PersianDateTime(expectedYear, expectedMonth, expectedDay), result);
        Assert.True(result.PersianNumber);
    }

    [Fact]
    public void Subtract_ReturnsTimeSpanBetweenDates()
    {
        var first = new PersianDateTime(1404, 1, 2, 12, 0, 0);
        var second = new PersianDateTime(1404, 1, 1, 6, 0, 0);

        Assert.Equal(TimeSpan.FromHours(30), first.Subtract(second));
        Assert.Equal(TimeSpan.FromHours(30), first - second);
        Assert.Equal(TimeSpan.FromHours(-30), second - first);
    }

    [Fact]
    public void GetTime_ReturnsTimeOfDay()
    {
        var date = new PersianDateTime(1404, 1, 1, 13, 47, 58, 900);
        Assert.Equal(new TimeSpan(0, 13, 47, 58, 900), date.GetTime());
    }

    [Fact]
    public void GetPersianDateOfLastDayOfYear_HandlesLeapYear()
    {
        Assert.Equal(new PersianDateTime(1403, 12, 30), new PersianDateTime(1403, 4, 10).GetPersianDateOfLastDayOfYear());
        Assert.Equal(new PersianDateTime(1404, 12, 29), new PersianDateTime(1404, 4, 10).GetPersianDateOfLastDayOfYear());
    }

    #endregion

    #region Comparison and equality

    [Fact]
    public void ComparisonOperators_CompareUnderlyingDateTime()
    {
        var earlier = new PersianDateTime(1404, 1, 1);
        var later = new PersianDateTime(1404, 1, 2);
        var same = new PersianDateTime(1404, 1, 1);

        Assert.True(later > earlier);
        Assert.False(earlier > later);
        Assert.True(earlier < later);
        Assert.False(later < earlier);
        Assert.True(later >= earlier);
        Assert.True(same >= earlier);
        Assert.False(earlier >= later);
        Assert.True(earlier <= later);
        Assert.True(same <= earlier);
        Assert.False(later <= earlier);
        Assert.True(same == earlier);
        Assert.False(same != earlier);
    }

    [Fact]
    public void CompareTo_ReturnsSignLikeDateTime()
    {
        var earlier = new PersianDateTime(1404, 1, 1);
        var later = new PersianDateTime(1404, 1, 2);

        Assert.True(earlier.CompareTo(later) < 0);
        Assert.True(later.CompareTo(earlier) > 0);
        Assert.Equal(0, earlier.CompareTo(new PersianDateTime(1404, 1, 1)));

        Assert.True(earlier.CompareTo(later.ToDateTime()) < 0);
        Assert.True(later.CompareTo(earlier.ToDateTime()) > 0);
        Assert.Equal(0, earlier.CompareTo(earlier.ToDateTime()));
    }

    [Fact]
    public void Equals_ComparesWithPersianDateTimeAndDateTime()
    {
        var date = new PersianDateTime(1404, 1, 1);

        Assert.True(date.Equals(new DateTime(2025, 3, 21)));
        Assert.False(date.Equals(new DateTime(2025, 3, 22)));
        Assert.True(date.Equals(new PersianDateTime(1404, 1, 1) { PersianNumber = true }));
        Assert.False(date.Equals((object)new DateTime(2025, 3, 21)));
        Assert.False(date.Equals("1404/01/01"));
        Assert.False(date.Equals(null));
    }

    [Fact]
    public void ImplicitConversion_ReturnsDateTime()
    {
        DateTime dateTime = new PersianDateTime(1404, 1, 1, 10, 20, 30);
        Assert.Equal(new DateTime(2025, 3, 21, 10, 20, 30), dateTime);
    }

    #endregion

    #region Other conversions

    [Fact]
    public void ToUniversalTime_ConvertsLocalTime()
    {
        var local = new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Local);
        Assert.Equal(local.ToUniversalTime(), new PersianDateTime(local).ToUniversalTime().ToDateTime());
    }

    [Theory]
    [InlineData(1970, 1, 1, 0, 0, 0, 0)]
    [InlineData(1970, 1, 2, 0, 0, 0, 86400)]
    [InlineData(2001, 9, 9, 1, 46, 40, 1000000000)]
    public void ToEpochTime_ReturnsSecondsSinceUnixEpoch(int year, int month, int day, int hour, int minute, int second, int expected)
    {
        var date = new PersianDateTime(new DateTime(year, month, day, hour, minute, second));
        Assert.Equal(expected, date.ToEpochTime());
    }

    [Fact]
    public void IsSqlDateTime_ChecksSqlServerMinimumDate()
    {
        Assert.True(PersianDateTime.IsSqlDateTime(new DateTime(1753, 1, 1)));
        Assert.True(PersianDateTime.IsSqlDateTime(new DateTime(2025, 1, 1)));
        Assert.False(PersianDateTime.IsSqlDateTime(new DateTime(1752, 12, 31)));
        Assert.False(PersianDateTime.IsSqlDateTime(DateTime.MinValue));
    }

    [Theory]
    [InlineData(1, "محرم")]
    [InlineData(2, "صفر")]
    [InlineData(3, "ربیع الاول")]
    [InlineData(4, "ربیع الثانی")]
    [InlineData(5, "جمادی الاولی")]
    [InlineData(6, "جمادی الاخره")]
    [InlineData(7, "رجب")]
    [InlineData(8, "شعبان")]
    [InlineData(9, "رمضان")]
    [InlineData(10, "شوال")]
    [InlineData(11, "ذوالقعده")]
    [InlineData(12, "ذوالحجه")]
    public void ToHijri_ReturnsHijriDateAndMonthName(int month, string expectedMonthName)
    {
        var date = new PersianDateTime(new HijriCalendar().ToDateTime(1446, month, 10, 0, 0, 0, 0));

        var hijri = date.ToHijri();

        Assert.Equal(1446, hijri.Year);
        Assert.Equal(month, hijri.Month);
        Assert.Equal(10, hijri.Day);
        Assert.Equal(expectedMonthName, hijri.MonthName);
    }

    [Fact]
    public void ToHijri_AppliesAdjustment()
    {
        var date = new PersianDateTime(new HijriCalendar().ToDateTime(1446, 5, 10, 0, 0, 0, 0));

        Assert.Equal(11, date.ToHijri(1).Day);
        Assert.Equal(9, date.ToHijri(-1).Day);
    }

    [Fact]
    public void Serialization_RoundTripsThroughISerializable()
    {
        var original = new PersianDateTime(1404, 7, 5, 14, 8, 9, 345) { PersianNumber = true };
        var serializer = new DataContractSerializer(typeof(PersianDateTime));

        using var stream = new MemoryStream();
        serializer.WriteObject(stream, original);
        stream.Position = 0;
        var restored = (PersianDateTime)serializer.ReadObject(stream)!;

        Assert.Equal(original, restored);
        Assert.Equal(original.ToDateTime(), restored.ToDateTime());
        Assert.True(restored.PersianNumber);
    }

    #endregion
}
