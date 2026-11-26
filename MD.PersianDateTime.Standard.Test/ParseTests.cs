using System;
using System.Linq;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class ParseTests
{
    private static string ConvertDigits(string input, char zero) =>
        string.Concat(input.Select(c => c is >= '0' and <= '9' ? (char)(zero + (c - '0')) : c));

    [Theory]
    [InlineData("1404/05/26", 1404, 5, 26, 0, 0, 0, 0)]
    [InlineData("1404-05-26 13:47", 1404, 5, 26, 13, 47, 0, 0)]
    [InlineData("1404/05/26 13:47:58", 1404, 5, 26, 13, 47, 58, 0)]
    [InlineData("1404/05/26 13:47:58:900", 1404, 5, 26, 13, 47, 58, 900)]
    [InlineData("1404/05/26&nbsp;13:47", 1404, 5, 26, 13, 47, 0, 0)]
    [InlineData("93/09/14", 1393, 9, 14, 0, 0, 0, 0)]
    [InlineData("جمعه، 14 آذر 1393", 1393, 9, 14, 0, 0, 0, 0)]
    [InlineData("14 آذر 93", 1393, 9, 14, 0, 0, 0, 0)]
    [InlineData("14 آذر 1393 10:20", 1393, 9, 14, 10, 20, 0, 0)]
    [InlineData("5 اسفند 1403 ب.ظ 01:30", 1403, 12, 5, 13, 30, 0, 0)]
    public void Parse_String_ReadsDateAndTime(string input, int year, int month, int day, int hour, int minute, int second, int millisecond)
    {
        var expected = new PersianDateTime(year, month, day, hour, minute, second, millisecond);

        Assert.Equal(expected, PersianDateTime.Parse(input));
        Assert.True(PersianDateTime.TryParse(input, out var result));
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData('۰')] // ارقام فارسی
    [InlineData('٠')] // ارقام عربی
    public void Parse_String_AcceptsPersianAndArabicDigits(char zero)
    {
        // همه ارقام 0 تا 9 در این رشته وجود دارند
        var input = ConvertDigits("1404/05/26 13:47:58:900", zero);

        Assert.Equal(new PersianDateTime(1404, 5, 26, 13, 47, 58, 900), PersianDateTime.Parse(input));
    }

    [Fact]
    public void Parse_String_NormalizesArabicLetters()
    {
        // ي و ك عربی باید به ی و ک فارسی تبدیل شوند
        Assert.Equal(new PersianDateTime(1403, 10, 5), PersianDateTime.Parse("5 دي 1403"));
    }

    [Fact]
    public void Parse_String_UsesCustomSeparatorPattern()
    {
        Assert.Equal(new PersianDateTime(1404, 1, 15), PersianDateTime.Parse("1404.01.15", @"\."));
        Assert.True(PersianDateTime.TryParse("1404.01.15", out var result, @"\."));
        Assert.Equal(new PersianDateTime(1404, 1, 15), result);
    }

    [Theory]
    [InlineData("14 1393", "عدد یا حرف ماه در رشته ورودی وجود ندارد")]
    [InlineData("آذر 1393", "عدد روز در رشته ورودی وجود ندارد")]
    [InlineData("14 آذر", "عدد سال در رشته ورودی وجود ندارد")]
    public void Parse_String_ThrowsWhenPartIsMissing(string input, string expectedMessage)
    {
        var exception = Assert.Throws<Exception>(() => PersianDateTime.Parse(input));
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public void Parse_String_ThrowsForEmptyInput()
    {
        Assert.ThrowsAny<Exception>(() => PersianDateTime.Parse(""));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1404/13/01")]
    public void TryParse_String_ReturnsFalseForInvalidInput(string input)
    {
        Assert.False(PersianDateTime.TryParse(input, out var result));
        Assert.Equal(PersianDateTime.MinValue, result);
    }

    [Fact]
    public void Parse_Int_ReadsNumericDate()
    {
        Assert.Equal(new PersianDateTime(1404, 5, 26), PersianDateTime.Parse(14040526));
        Assert.True(PersianDateTime.TryParse(14040526, out var result));
        Assert.Equal(new PersianDateTime(1404, 5, 26), result);
    }

    [Fact]
    public void Parse_Int_ThrowsWhenNumberDoesNotHaveEightDigits()
    {
        Assert.Throws<InvalidCastException>(() => PersianDateTime.Parse(140405));
    }

    [Theory]
    [InlineData(140405)]
    [InlineData(14041301)]
    public void TryParse_Int_ReturnsFalseForInvalidInput(int input)
    {
        Assert.False(PersianDateTime.TryParse(input, out var result));
        Assert.Equal(PersianDateTime.MinValue, result);
    }

    [Fact]
    public void Parse_Long_ReadsNumericDateTime()
    {
        var expected = new PersianDateTime(1396, 12, 23, 10, 22, 32, 461);

        Assert.Equal(expected, PersianDateTime.Parse(13961223102232461L));
        Assert.True(PersianDateTime.TryParse(13961223102232461L, out var result));
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_Long_ThrowsWhenNumberDoesNotHaveSeventeenDigits()
    {
        Assert.Throws<InvalidCastException>(() => PersianDateTime.Parse(1396122310L));
    }

    [Theory]
    [InlineData(1396122310L)]
    [InlineData(13961323102232461L)]
    public void TryParse_Long_ReturnsFalseForInvalidInput(long input)
    {
        Assert.False(PersianDateTime.TryParse(input, out var result));
        Assert.Equal(PersianDateTime.MinValue, result);
    }

    [Fact]
    public void NumericConversions_RoundTripThroughParse()
    {
        var date = new PersianDateTime(1404, 5, 26, 13, 47, 58, 900);

        Assert.Equal(date.Date, PersianDateTime.Parse(date.ToShortDateInt()));
        Assert.Equal(date, PersianDateTime.Parse(date.ToLongDateTimeInt()));
        Assert.Equal(date, PersianDateTime.Parse(date.ToString("yyyy/MM/dd HH:mm:ss:fff")));
    }

    [Theory]
    [InlineData("Monday, 10 June", true)]
    [InlineData("15 march", true)]
    [InlineData("10:30 PM", true)]
    [InlineData("2024/01/01", true)]
    [InlineData("1899/05/05", true)]
    [InlineData("1403/01/01", false)]
    [InlineData("14 آذر 1393", false)]
    public void IsChristianDate_DetectsGregorianDates(string input, bool expected)
    {
        Assert.Equal(expected, PersianDateTime.IsChristianDate(input));
    }
}
