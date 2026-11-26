using System;
using System.Globalization;
using System.Linq;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class FormattingTests
{
    // جمعه، 14 آذر 1393 ساعت 13:50:27.123
    private static PersianDateTime Sample(bool persianNumber = false) =>
        new(1393, 9, 14, 13, 50, 27, 123) { PersianNumber = persianNumber };

    private static string ToPersianDigits(string input) =>
        string.Concat(input.Select(c => c is >= '0' and <= '9' ? (char)('۰' + (c - '0')) : c));

    [Fact]
    public void ToString_WithoutFormat_UsesDefaultFormat()
    {
        const string expected = "1393/09/14   13:50:27";

        Assert.Equal(expected, Sample().ToString());
        Assert.Equal(expected, Sample().ToString(""));
        Assert.Equal(expected, Sample().ToString((string)null));
        Assert.Equal(expected, Sample().ToString(CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ToString_ReplacesAllSupportedTokens()
    {
        // 1404/07/05 شنبه است
        var date = new PersianDateTime(1404, 7, 5, 14, 8, 9, 345);

        var result = date.ToString("yyyy yy MMMM MM M dddd dd d HH H hh h mm m ss s fff ff f tt t");

        Assert.Equal("1404 04 مهر 07 7 شنبه 05 5 14 14 02 2 08 8 09 9 345 34 3 ب.ظ ب", result);
    }

    [Fact]
    public void ToString_TrimsFormat()
    {
        Assert.Equal("1393", Sample().ToString("  yyyy  "));
    }

    [Fact]
    public void ToString_IgnoresFormatProvider()
    {
        Assert.Equal("1393/09/14", Sample().ToString("yyyy/MM/dd", new CultureInfo("fa-IR")));
        Assert.Equal("1393/09/14", Sample().ToString("yyyy/MM/dd", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ToString_UsesPersianDigitsWhenRequested()
    {
        Assert.Equal("۱۳۹۳/۰۹/۱۴ ۱۳:۵۰", Sample(true).ToString("yyyy/MM/dd HH:mm"));
    }

    [Fact]
    public void ToString_WithWhitespaceFormat_ReturnsEmptyString()
    {
        Assert.Equal(string.Empty, Sample().ToString("   "));
        Assert.Equal(string.Empty, Sample(true).ToString("   "));
    }

    [Fact]
    public void StringConversions_UseLatinOrPersianDigits()
    {
        AssertBoth(d => d.ToShortDateString(), "1393/09/14");
        AssertBoth(d => d.ToShortDate1String(), "ج 14 آذر 93");
        AssertBoth(d => d.ToLongDateString(), "جمعه، 14 آذر 1393");
        AssertBoth(d => d.ToLongDateTimeString(), "جمعه، 14 آذر 1393 ساعت 13:50:27");
        AssertBoth(d => d.ToShortDateTimeString(), "جمعه، 14 آذر 1393 13:50");
        AssertBoth(d => d.ToShortTimeString(), "01:50 ب.ظ");
        AssertBoth(d => d.ToLongTimeString(), "13:50:27");
        AssertBoth(d => d.TimeOfDay, "13:50:27:123");
        AssertBoth(d => d.LongTimeOfDay, "ساعت 01:50:27:123 ب.ظ");
        AssertBoth(d => d.ShortTimeOfDay, "01:50:27 ب.ظ");
        AssertBoth(d => d.ToString(), "1393/09/14   13:50:27");
        return;

        static void AssertBoth(Func<PersianDateTime, string> format, string expected)
        {
            Assert.Equal(expected, format(Sample()));
            Assert.Equal(ToPersianDigits(expected), format(Sample(true)));
        }
    }

    [Fact]
    public void NumericConversions_ReturnPersianDateAsNumber()
    {
        var date = Sample();

        Assert.Equal(13930914, date.ToShortDateInt());
        Assert.Equal(13930914135027123L, date.ToLongDateTimeInt());
        Assert.Equal(135027, date.ToTimeInt());
        Assert.Equal((short)1350, date.ToTimeShort());
    }

    [Fact]
    public void NumericConversions_PadSmallValues()
    {
        var date = new PersianDateTime(1404, 1, 2, 3, 4, 5, 6);

        Assert.Equal(14040102, date.ToShortDateInt());
        Assert.Equal(14040102030405006L, date.ToLongDateTimeInt());
        Assert.Equal(30405, date.ToTimeInt());
        Assert.Equal((short)304, date.ToTimeShort());
    }

    [Fact]
    public void ElapsedTime_ReturnsFullDateAfterNinetyDays()
    {
        var date = new PersianDateTime(DateTime.Now.AddDays(-100));
        Assert.Equal(date.ToShortDateTimeString(), date.ElapsedTime());
    }

    [Fact]
    public void ElapsedTime_ReturnsAtLeastOneMinute()
    {
        Assert.Equal("1 دقیقه قبل", new PersianDateTime(DateTime.Now).ElapsedTime());
    }

    [Fact]
    public void ElapsedTime_UsesPersianDigitsWhenRequested()
    {
        var date = new PersianDateTime(DateTime.Now.AddMinutes(-5.5)) { PersianNumber = true };
        Assert.Equal("۵ دقیقه قبل", date.ElapsedTime());
    }
}
