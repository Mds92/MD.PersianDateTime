using System;
using System.Globalization;
using System.Reflection;
using Xunit;

namespace MD.PersianDateTime.Standard.Test;

public class ConvertibleTests
{
    // جمعه، 14 آذر 1393 ساعت 13:50:27.123
    private static readonly PersianDateTime Sample = new(1393, 9, 14, 13, 50, 27, 123);
    private static readonly IFormatProvider Provider = CultureInfo.InvariantCulture;

    /// <summary>
    /// نوعی که TypeCode تعریف نشده (17) را برمی‌گرداند تا شاخه پیش‌فرض ToType اجرا شود
    /// </summary>
    private sealed class UndefinedTypeCodeType() : TypeDelegator(typeof(object))
    {
        protected override TypeCode GetTypeCodeImpl() => (TypeCode)17;
    }

    [Fact]
    public void GetTypeCode_ReturnsDateTime()
    {
        Assert.Equal(TypeCode.DateTime, Sample.GetTypeCode());
    }

    [Fact]
    public void SupportedConversions_ReturnExpectedValues()
    {
        Assert.True(Sample.ToBoolean(Provider));
        Assert.False(PersianDateTime.MinValue.ToBoolean(Provider));
        Assert.Equal(Sample.ToDateTime(), Sample.ToDateTime(Provider));
        Assert.Equal(13930914135027123m, Sample.ToDecimal(Provider));
        Assert.Equal(13930914135027123d, Sample.ToDouble(Provider));
        Assert.Equal(13930914, Sample.ToInt32(Provider));
        Assert.Equal(13930914135027123L, Sample.ToInt64(Provider));
        Assert.Equal(13930914u, Sample.ToUInt32(Provider));
        Assert.Equal(13930914135027123UL, Sample.ToUInt64(Provider));
        Assert.Equal("1393/09/14   13:50:27", Sample.ToString(Provider));
    }

    [Fact]
    public void UnsupportedConversions_ThrowInvalidCastException()
    {
        Assert.Throws<InvalidCastException>(() => Sample.ToByte(Provider));
        Assert.Throws<InvalidCastException>(() => Sample.ToChar(Provider));
        Assert.Throws<InvalidCastException>(() => Sample.ToInt16(Provider));
        Assert.Throws<InvalidCastException>(() => Sample.ToSByte(Provider));
        Assert.Throws<InvalidCastException>(() => Sample.ToSingle(Provider));
        Assert.Throws<InvalidCastException>(() => Sample.ToUInt16(Provider));
    }

    [Fact]
    public void ToType_ReturnsValueForSupportedTypes()
    {
        Assert.True((bool)Sample.ToType(typeof(bool), Provider));
        Assert.Equal(Sample.ToDateTime(), Sample.ToType(typeof(DateTime), Provider));
        Assert.Equal(13930914135027123m, Sample.ToType(typeof(decimal), Provider));
        Assert.Equal(13930914135027123d, Sample.ToType(typeof(double), Provider));
        Assert.Equal(13930914, Sample.ToType(typeof(int), Provider));
        Assert.Equal(13930914135027123L, Sample.ToType(typeof(long), Provider));
        Assert.Equal(13930914u, Sample.ToType(typeof(uint), Provider));
        Assert.Equal(13930914135027123UL, Sample.ToType(typeof(ulong), Provider));
        Assert.Equal("1393/09/14   13:50:27", Sample.ToType(typeof(string), Provider));
        Assert.Equal(Sample, Sample.ToType(typeof(PersianDateTime), Provider));
    }

    [Theory]
    [InlineData(typeof(byte))]
    [InlineData(typeof(char))]
    [InlineData(typeof(short))]
    [InlineData(typeof(sbyte))]
    [InlineData(typeof(float))]
    [InlineData(typeof(ushort))]
    [InlineData(typeof(object))]
    [InlineData(typeof(Guid))]
    [InlineData(typeof(DBNull))]
    [InlineData(null)]
    public void ToType_ThrowsForUnsupportedTypes(Type conversionType)
    {
        Assert.Throws<InvalidCastException>(() => Sample.ToType(conversionType, Provider));
    }

    [Fact]
    public void ToType_ThrowsForUndefinedTypeCode()
    {
        var exception = Assert.Throws<InvalidCastException>(() => Sample.ToType(new UndefinedTypeCodeType(), Provider));
        Assert.Equal("Conversion to Object is not supported.", exception.Message);
    }

    [Fact]
    public void ConvertClass_UsesIConvertibleImplementation()
    {
        // تبدیل به object لازم است، وگرنه تبدیل ضمنی به DateTime باعث انتخاب overload مربوط به DateTime می‌شود
        object boxed = Sample;

        Assert.Equal(13930914, Convert.ToInt32(boxed));
        Assert.Equal(13930914135027123L, Convert.ToInt64(boxed));
        Assert.Equal(Sample.ToDateTime(), Convert.ToDateTime(boxed));
        Assert.Equal("1393/09/14   13:50:27", Convert.ToString(boxed, Provider));
        Assert.Equal(Sample, Convert.ChangeType(boxed, typeof(PersianDateTime)));
    }
}
