using System;
using Xunit;

namespace MD.PersianDateTime.Test;

public class OperationsTests
{
    #region ToUniversalTime

    [Fact]
    public void ToUniversalTime_ConvertsLocalTime()
    {
        var local = new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Local);
        var universal = new PersianDateTime(local).ToUniversalTime().ToDateTime();

        Assert.Equal(local.ToUniversalTime(), universal);
        Assert.Equal(DateTimeKind.Utc, universal.Kind);
    }

    [Fact]
    public void ToUniversalTime_KeepsUtcValue()
    {
        var utc = new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Utc);
        Assert.Equal(utc, new PersianDateTime(utc).ToUniversalTime().ToDateTime());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ToUniversalTime_KeepsPersianNumber(bool persianNumber)
    {
        var date = new PersianDateTime(1404, 5, 26, 13, 47, 0) { PersianNumber = persianNumber };
        Assert.Equal(persianNumber, date.ToUniversalTime().PersianNumber);
    }

    #endregion

    #region ToEpochTime

    [Theory]
    [InlineData(1970, 1, 1, 0, 0, 0, 0)]
    [InlineData(1970, 1, 2, 0, 0, 0, 86400)]
    [InlineData(1969, 12, 31, 0, 0, 0, -86400)]
    [InlineData(2001, 9, 9, 1, 46, 40, 1000000000)]
    public void ToEpochTime_ReturnsSecondsSinceUnixEpoch(int year, int month, int day, int hour, int minute, int second, int expected)
    {
        var date = new PersianDateTime(new DateTime(year, month, day, hour, minute, second));
        Assert.Equal(expected, date.ToEpochTime());
    }

    [Fact]
    public void ToEpochTime_FromPersianDate()
    {
        // 1348/10/11 شمسی برابر با 1970/01/01 میلادی است
        Assert.Equal(0, new PersianDateTime(1348, 10, 11).ToEpochTime());
        Assert.Equal(3600, new PersianDateTime(1348, 10, 11, 1, 0, 0).ToEpochTime());
    }

    [Fact]
    public void ToEpochTime_IgnoresDateTimeKind()
    {
        var local = new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Local);
        var utc = new DateTime(2025, 10, 9, 15, 30, 0, DateTimeKind.Utc);

        Assert.Equal(new PersianDateTime(utc).ToEpochTime(), new PersianDateTime(local).ToEpochTime());
    }

    #endregion

    #region GetDifferenceQuarter

    [Theory]
    [InlineData(1404, 1, 1, 1404, 3, 31, 1)]
    [InlineData(1404, 3, 31, 1404, 4, 1, 2)]
    [InlineData(1404, 1, 1, 1404, 12, 29, 4)]
    [InlineData(1403, 12, 1, 1404, 1, 1, 2)]
    [InlineData(1403, 2, 1, 1404, 1, 1, 5)]
    [InlineData(1403, 3, 1, 1404, 4, 1, 6)]
    [InlineData(1405, 9, 5, 1405, 7, 1, 1)]
    [InlineData(1405, 9, 5, 1405, 1, 15, 3)]
    public void GetDifferenceQuarter_CountsPersianSeasonsInclusive(int year1, int month1, int day1, int year2, int month2, int day2, int expected)
    {
        var first = new PersianDateTime(year1, month1, day1);
        var second = new PersianDateTime(year2, month2, day2);

        Assert.Equal(expected, first.GetDifferenceQuarter(second));
        Assert.Equal(expected, second.GetDifferenceQuarter(first));
    }

    [Fact]
    public void GetDifferenceQuarter_AcceptsGregorianDateTime()
    {
        // 2025/03/21 میلادی برابر با 1404/01/01 شمسی (بهار) است
        var date = new PersianDateTime(1404, 7, 1);
        Assert.Equal(3, date.GetDifferenceQuarter(new DateTime(2025, 3, 21)));
    }

    [Fact]
    public void GetDifferenceQuarter_IgnoresTimeOfDay()
    {
        var morning = new PersianDateTime(1404, 6, 31, 0, 0, 0);
        var night = new PersianDateTime(1404, 6, 31, 23, 59, 59);

        Assert.Equal(1, morning.GetDifferenceQuarter(night));
    }

    #endregion
}
