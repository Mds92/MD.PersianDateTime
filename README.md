# MD.PersianDateTime

[![NuGet](https://img.shields.io/nuget/v/MD.PersianDateTime.Standard.svg?label=MD.PersianDateTime.Standard)](https://www.nuget.org/packages/MD.PersianDateTime.Standard)
[![NuGet](https://img.shields.io/nuget/v/MD.PersianDateTime.svg?label=MD.PersianDateTime)](https://www.nuget.org/packages/MD.PersianDateTime)
[![Downloads](https://img.shields.io/nuget/dt/MD.PersianDateTime.Standard.svg)](https://www.nuget.org/packages/MD.PersianDateTime.Standard)

کتابخانه‌ای سبک برای کار با **تاریخ شمسی** در C# که استفاده از آن به سادگی `DateTime` است. با این کتابخانه می‌توانید تاریخ شمسی بسازید، انواع رشته‌های تاریخ فارسی را پارس کنید، خروجی‌های متنی و عددی متنوع بگیرید، تاریخ‌ها را مقایسه و جمع و تفریق کنید و آن‌ها را به تاریخ میلادی و هجری قمری تبدیل کنید.

## فهرست مطالب

- [امکانات](#امکانات)
- [نصب](#نصب)
- [شروع سریع](#شروع-سریع)
- [ساخت نمونه](#ساخت-نمونه)
- [پارس کردن رشته و عدد](#پارس-کردن-رشته-و-عدد)
- [خصوصیات](#خصوصیات)
- [خروجی متنی و عددی](#خروجی-متنی-و-عددی)
- [اعداد فارسی](#اعداد-فارسی)
- [محاسبات تاریخ](#محاسبات-تاریخ)
- [مقایسه تاریخ](#مقایسه-تاریخ)
- [ابزارهای هفته و ماه](#ابزارهای-هفته-و-ماه)
- [تاریخ هجری قمری](#تاریخ-هجری-قمری)
- [زمان سپری شده](#زمان-سپری-شده)
- [تبدیل به DateTime و انواع دیگر](#تبدیل-به-datetime-و-انواع-دیگر)
- [متدهای کمکی](#متدهای-کمکی)
- [تفاوت دو نسخه](#تفاوت-دو-نسخه)
- [نکات مهم](#نکات-مهم)
- [مرجع کامل API](#مرجع-کامل-api)
- [توسعه و مشارکت](#توسعه-و-مشارکت)

## امکانات

- ساختاری سبک (`struct`) که فقط یک `DateTime` را در خود نگه می‌دارد؛ بنابراین تبدیل رفت و برگشت بین شمسی و میلادی بدون از دست رفتن اطلاعات انجام می‌شود.
- تبدیل ضمنی (implicit) به `DateTime`؛ هر جا که `DateTime` لازم است می‌توانید مستقیماً `PersianDateTime` بدهید.
- پارس انواع رشته‌های تاریخ فارسی با ارقام فارسی، عربی یا انگلیسی، با نام ماه یا عدد ماه، همراه با ساعت و «ق.ظ / ب.ظ».
- قالب‌بندی دلخواه با `ToString` و بیش از ده خروجی آماده متنی و عددی.
- نمایش خروجی‌ها با ارقام فارسی، مثل `۱۴۰۵/۰۹/۰۵`.
- عملگرهای مقایسه (`==`، `!=`، `<`، `>`، `<=`، `>=`) و جمع و تفریق با `TimeSpan`.
- تبدیل به تاریخ هجری قمری و محاسبه روز شروع ماه رمضان.
- نمایش «زمان سپری‌شده» مانند «۳ ساعت قبل».
- خروجی مستقل از Culture سیستم؛ نتیجه روی سرور انگلیسی و ویندوز فارسی یکسان است.
- پیاده‌سازی رابط‌های `IComparable`، `IEquatable`، `IFormattable`، `IConvertible` و `ISerializable`.

## نصب

دو بسته NuGet منتشر شده است. برای پروژه‌های جدید نسخه Standard را نصب کنید:

| پلتفرم | نام بسته و فضای نام |
|---|---|
| نسخه دات‌نت استاندارد 2.0 (پیشنهادی)؛ قابل استفاده در دات‌نت 5 به بعد، دات‌نت کور 2.0 به بعد و دات‌نت فریم‌ورک 4.6.1 به بعد | `MD.PersianDateTime.Standard` |
| نسخه دات‌نت فریم‌ورک 2.0 به بعد (برای پروژه‌های قدیمی) | `MD.PersianDateTime` |

```shell
dotnet add package MD.PersianDateTime.Standard
```

یا از طریق Package Manager Console در ویژوال استودیو:

```powershell
Install-Package MD.PersianDateTime.Standard
```

برای نسخه دات‌نت فریم‌ورک:

```powershell
Install-Package MD.PersianDateTime
```

> همه مثال‌های این راهنما با نسخه Standard نوشته شده‌اند و `using MD.PersianDateTime.Standard;` را فرض می‌کنند. در نسخه دات‌نت فریم‌ورک فضای نام `MD.PersianDateTime` است و چند متد وجود ندارد (جزئیات در بخش [تفاوت دو نسخه](#تفاوت-دو-نسخه)).

## شروع سریع

```csharp
using MD.PersianDateTime.Standard;

// تاریخ و ساعت فعلی
var now = PersianDateTime.Now;
Console.WriteLine(now.ToLongDateString());          // مثلاً: پنج شنبه، 05 آذر 1405

// پارس یک رشته و نمایش با فرمت دلخواه
var date = PersianDateTime.Parse("1405/09/05 14:35");
Console.WriteLine(date.ToString("dddd d MMMM yyyy ساعت HH:mm"));
// پنج شنبه 5 آذر 1405 ساعت 14:35

// محاسبه روی تاریخ شمسی
var nextMonth = date.AddMonths(1);
Console.WriteLine(nextMonth.ToShortDateString());   // 1405/10/05

// تبدیل خودکار به DateTime میلادی
DateTime gregorian = date;                          // 2026-11-26 14:35:00
```

## ساخت نمونه

### سازنده‌ها

```csharp
// از روی DateTime میلادی
var p1 = new PersianDateTime(DateTime.Now);

// از روی DateTime قابل نال؛ اگر null باشد، MinValue ساخته می‌شود
DateTime? birthDate = null;
var p2 = new PersianDateTime(birthDate);                     // PersianDateTime.MinValue

// با سال، ماه و روز شمسی (ساعت 00:00:00)
var p3 = new PersianDateTime(1405, 9, 5);

// به همراه ساعت، دقیقه و ثانیه
var p4 = new PersianDateTime(1405, 9, 5, 14, 35, 20);

// به همراه میلی‌ثانیه
var p5 = new PersianDateTime(1405, 9, 5, 14, 35, 20, 250);

// همراه با تنظیم نمایش ارقام فارسی
var p6 = new PersianDateTime(DateTime.Now) { PersianNumber = true };
```

اگر سال، ماه یا روز نامعتبر باشد (مثلاً `new PersianDateTime(1405, 12, 30)` در حالی که سال 1405 کبیسه نیست) استثنای `ArgumentOutOfRangeException` پرتاب می‌شود.

### مقادیر ایستا

```csharp
var now   = PersianDateTime.Now;       // تاریخ و ساعت فعلی سیستم
var today = PersianDateTime.Today;     // تاریخ امروز با ساعت 00:00:00
var min   = PersianDateTime.MinValue;  // معادل DateTime.MinValue
var max   = PersianDateTime.MaxValue;  // معادل DateTime.MaxValue، یعنی 9378/10/13 23:59:59
```

مقدار پیش‌فرض این ساختار (`default(PersianDateTime)`) برابر `MinValue` است. برای این مقدار، `Year` و `Month` و `Day` عدد 1 و اجزای زمان عدد 0 برمی‌گردانند.

## پارس کردن رشته و عدد

### متد Parse برای رشته

```csharp
public static PersianDateTime Parse(string persianDateTimeInString, string dateSeparatorPattern = @"\/|-")
```

قواعد پارس:

- ارقام فارسی (`۱۴۰۵`)، عربی (`١٤٠٥`) و انگلیسی (`1405`) پذیرفته می‌شوند.
- جداکننده پیش‌فرض اجزای تاریخ `/` یا `-` است.
- اگر جداکننده‌ای در کار نباشد، نام فارسی ماه (فروردین تا اسفند) باید در متن باشد؛ ترتیب روز و ماه و سال در این حالت مهم نیست.
- نام روز هفته و کلمه «ساعت» نادیده گرفته می‌شوند و نام روز با تاریخ تطبیق داده نمی‌شود.
- اجزای زمان با `:` جدا می‌شوند: `ساعت:دقیقه`، `ساعت:دقیقه:ثانیه` یا `ساعت:دقیقه:ثانیه:میلی‌ثانیه`.
- عبارت‌های «ق.ظ» و «ب.ظ» پشتیبانی می‌شوند؛ «12 ق.ظ» یعنی نیمه‌شب و «12 ب.ظ» یعنی ظهر.
- سال دو رقمی با 1300 جمع می‌شود: `93` به `1393` تبدیل می‌شود ولی `03` به `1303`. برای سال‌های 1400 به بعد حتماً سال را چهار رقمی بنویسید.
- حروف عربی «ي» و «ك» به «ی» و «ک» فارسی تبدیل می‌شوند.

```csharp
PersianDateTime.Parse("1393/02/01");                       // 1393/02/01 00:00:00
PersianDateTime.Parse("1405/9/5");                         // 1405/09/05 00:00:00
PersianDateTime.Parse("۱۴۰۵/۰۹/۰۵");                       // 1405/09/05 00:00:00
PersianDateTime.Parse("1393/02/01 02:03");                 // 1393/02/01 02:03:00
PersianDateTime.Parse("1393-02-01 02:03:10:30");           // 1393/02/01 02:03:10.030
PersianDateTime.Parse("93-1-1 3:15 ب.ظ");                  // 1393/01/01 15:15:00
PersianDateTime.Parse("جمعه 93/2/1 ساعت 3:2 ب.ظ");         // 1393/02/01 15:02:00
PersianDateTime.Parse("1405/09/05 12:30 ق.ظ");             // 1405/09/05 00:30:00
PersianDateTime.Parse("24 آذر 1393");                      // 1393/09/24 00:00:00
PersianDateTime.Parse("1405 آذر 5");                       // 1405/09/05 00:00:00
PersianDateTime.Parse("5 آذر 1405 18:45:30");              // 1405/09/05 18:45:30
PersianDateTime.Parse("دوشنبه 05 مرداد 1395 ساعت 04:03");  // 1395/05/05 04:03:00
PersianDateTime.Parse("چهارشنبه، ۱۰ دی ۱۳۹۳ ۱۲:۳۸");       // 1393/10/10 12:38:00
PersianDateTime.Parse("د 24 آذر 1393 4:2:5:5 ب.ظ");        // 1393/09/24 16:02:05.005
```

### جداکننده دلخواه

پارامتر دوم یک **عبارت منظم (Regex)** است که جداکننده اجزای تاریخ را مشخص می‌کند:

```csharp
PersianDateTime.Parse("1405.09.05 10:20", @"\.");          // 1405/09/05 10:20:00
PersianDateTime.Parse(@"1405\09\05", @"\/|-|\\");          // 1405/09/05 00:00:00
```

> اگر نقطه را جداکننده قرار دهید، عبارت‌های «ق.ظ» و «ب.ظ» (که خودشان نقطه دارند) تشخیص داده نمی‌شوند؛ در این حالت ساعت را ۲۴ ساعته بنویسید.

### متد TryParse

برای ورودی کاربر از `TryParse` استفاده کنید. در صورت شکست، مقدار `false` برمی‌گردد و خروجی برابر `MinValue` می‌شود:

```csharp
if (PersianDateTime.TryParse("1405/09/05", out var date))
    Console.WriteLine(date.ToLongDateString());   // پنج شنبه، 05 آذر 1405
else
    Console.WriteLine("تاریخ نامعتبر است");

PersianDateTime.TryParse("سلام", out var bad);        // false
PersianDateTime.TryParse("1405/13/40", out var bad2); // false
PersianDateTime.TryParse("1405.09.05", out var d, @"\."); // true، با جداکننده دلخواه
```

متد `Parse` در صورت نامعتبر بودن ورودی، بسته به نوع خطا، استثناهایی مانند `Exception` (با پیام فارسی، مثلاً «عدد یا حرف ماه در رشته ورودی وجود ندارد»)، `FormatException` یا `ArgumentOutOfRangeException` پرتاب می‌کند.

### پارس عدد

این دو overload، عکس متدهای `ToShortDateInt()` و `ToLongDateTimeInt()` هستند و برای ذخیره تاریخ به شکل عدد در دیتابیس مناسب‌اند:

```csharp
// عدد ۸ رقمی با قالب yyyyMMdd
var d1 = PersianDateTime.Parse(14050905);               // 1405/09/05 00:00:00

// عدد ۱۷ رقمی (long) با قالب yyyyMMddHHmmssfff
var d2 = PersianDateTime.Parse(14050905143520250);      // 1405/09/05 14:35:20.250

PersianDateTime.TryParse(14050905, out var d3);          // true
PersianDateTime.TryParse(1405095, out var d4);           // false، عدد ۸ رقمی نیست
PersianDateTime.TryParse(14050905143520250, out var d5); // true
```

اگر طول عدد درست نباشد، `Parse` استثنای `InvalidCastException` پرتاب می‌کند.

## خصوصیات

همه خروجی‌های نمونه در جدول‌های این بخش برای نمونه زیر هستند:

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20, 250);   // پنج شنبه 5 آذر 1405، ساعت 14:35:20.250

Console.WriteLine($"{p.Day} {p.MonthName} {p.Year}");      // 5 آذر 1405
Console.WriteLine(p.GetMonthDays);                         // 30
Console.WriteLine(p.IsLeapYear);                           // False
```

### اجزای تاریخ و زمان

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| سال شمسی | `Year` | `int` | `1405` |
| ماه شمسی (1 تا 12) | `Month` | `int` | `9` |
| روز ماه | `Day` | `int` | `5` |
| ساعت (0 تا 23) | `Hour` | `int` | `14` |
| ساعت در قالب ۱۲ ساعته (1 تا 12) | `ShortHour` | `int` | `2` |
| دقیقه | `Minute` | `int` | `35` |
| ثانیه | `Second` | `int` | `20` |
| میلی‌ثانیه | `Millisecond` | `int` | `250` |
| دو رقم آخر سال (عدد) | `GetShortYear` | `int` | `5` |

### نام‌ها

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| نام فارسی ماه | `MonthName` | `string` | `آذر` |
| نام فارسی ماه (معادل `MonthName`) | `GetLongMonthName` | `string` | `آذر` |
| نام کامل روز هفته | `GetLongDayOfWeekName` | `string` | `پنج شنبه` |
| حرف اول نام روز هفته | `GetShortDayOfWeekName` | `string` | `پ` |
| قبل یا بعد از ظهر | `GetPersianAmPm` | `string` | `ب.ظ` |

### روز هفته

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| روز هفته به شکل استاندارد دات‌نت | `DayOfWeek` | `System.DayOfWeek` | `Thursday` |
| روز هفته با ترتیب شمسی (شنبه = 0) | `PersianDayOfWeek` | `PersianDayOfWeek` | `Thursday` (عدد 5) |

مقادیر شمارشی `PersianDayOfWeek` از شنبه (`Saturday = 0`) تا جمعه (`Friday = 6`) مرتب شده‌اند؛ بنابراین عدد آن مستقیماً شماره ستون روز در تقویم‌های شمسی است.

### اطلاعات تقویمی

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| تعداد روزهای ماه جاری (31، 30 یا 29) | `GetMonthDays` | `int` | `30` |
| شماره هفته در سال (هفته از شنبه شروع می‌شود) | `GetWeekOfYear` | `int` | `36` |
| شماره هفته در ماه | `GetWeekOfMonth` | `int` | `1` |
| شماره روز در سال | `GetDayOfYear` | `int` | `251` |
| کبیسه بودن سال | `IsLeapYear` | `bool` | `False` (سال 1403 کبیسه است) |

> پراپرتی‌هایی که با `Get` شروع می‌شوند متد نیستند و بدون پرانتز نوشته می‌شوند: `p.GetMonthDays` و نه `p.GetMonthDays()`.

### زمان به صورت رشته

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| زمان کامل ۲۴ ساعته | `TimeOfDay` | `string` | `14:35:20:250` |
| زمان کامل ۱۲ ساعته با کلمه «ساعت» | `LongTimeOfDay` | `string` | `ساعت 02:35:20:250 ب.ظ` |
| زمان ۱۲ ساعته تا ثانیه | `ShortTimeOfDay` | `string` | `02:35:20 ب.ظ` |

> برخلاف `DateTime.TimeOfDay`، پراپرتی `TimeOfDay` در اینجا رشته برمی‌گرداند. برای گرفتن `TimeSpan` از متد `GetTime()` استفاده کنید.

### سایر خصوصیات

| توضیح | پراپرتی | نوع | خروجی نمونه |
|---|---|---|---|
| تاریخ بدون ساعت (ساعت 00:00:00) | `Date` | `PersianDateTime` | `1405/09/05 00:00:00` |
| نمایش ارقام خروجی‌ها به فارسی (قابل تغییر) | `PersianNumber` | `bool` | `false` |
| تاریخ و ساعت فعلی (ایستا) | `Now` | `PersianDateTime` | — |
| تاریخ امروز (ایستا) | `Today` | `PersianDateTime` | — |
| کمترین مقدار (ایستا) | `MinValue` | `PersianDateTime` | `1/01/01 00:00:00` |
| بیشترین مقدار (ایستا) | `MaxValue` | `PersianDateTime` | `9378/10/13 23:59:59` |

## خروجی متنی و عددی

### فرمت دلخواه با ToString

```csharp
public string ToString(string format, IFormatProvider fp = null)
```

نشانه‌های قابل استفاده در `format`:

| توضیح | نشانه | خروجی نمونه |
|---|---|---|
| سال چهار رقمی | `yyyy` | `1405` |
| سال دو رقمی | `yy` | `05` |
| نام فارسی ماه | `MMMM` | `آذر` |
| ماه دو رقمی | `MM` | `09` |
| ماه بدون صفر ابتدایی | `M` | `9` |
| نام فارسی روز هفته | `dddd` | `پنج شنبه` |
| روز دو رقمی | `dd` | `05` |
| روز بدون صفر ابتدایی | `d` | `5` |
| ساعت ۲۴ ساعته دو رقمی (00 تا 23) | `HH` | `14` |
| ساعت ۲۴ ساعته (0 تا 23) | `H` | `14` |
| ساعت ۱۲ ساعته دو رقمی (01 تا 12) | `hh` | `02` |
| ساعت ۱۲ ساعته (1 تا 12) | `h` | `2` |
| دقیقه دو رقمی | `mm` | `35` |
| دقیقه بدون صفر ابتدایی | `m` | `35` |
| ثانیه دو رقمی | `ss` | `20` |
| ثانیه بدون صفر ابتدایی | `s` | `20` |
| میلی‌ثانیه سه رقمی | `fff` | `250` |
| صدم ثانیه (دو رقم) | `ff` | `25` |
| دهم ثانیه (یک رقم) | `f` | `2` |
| قبل یا بعد از ظهر | `tt` | `ب.ظ` |
| حرف اول «ق.ظ» یا «ب.ظ» | `t` | `ب` |

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20, 250);

p.ToString();                                 // "1405/09/05   14:35:20"  (فرمت پیش‌فرض: yyyy/MM/dd   HH:mm:ss)
p.ToString("yyyy/MM/dd");                     // 1405/09/05
p.ToString("yy/M/d");                         // 05/9/5
p.ToString("dddd d MMMM yyyy");               // پنج شنبه 5 آذر 1405
p.ToString("dddd، dd MMMM yyyy ساعت HH:mm");  // پنج شنبه، 05 آذر 1405 ساعت 14:35
p.ToString("hh:mm tt");                       // 02:35 ب.ظ
p.ToString("HH:mm:ss.fff");                   // 14:35:20.250

// پشتیبانی از IFormattable در رشته‌های درون‌یابی‌شده
Console.WriteLine($"تاریخ: {p:yyyy/MM/dd}");  // تاریخ: 1405/09/05
```

> **هشدار:** هر حرف لاتینی که در `format` بیاید، به عنوان نشانه تفسیر می‌شود و سازوکاری برای escape وجود ندارد. مثلاً `p.ToString("Date: yyyy")` خروجی `Daبe: 1405` می‌دهد (حرف `t` با «ب» جایگزین شده است). متن ثابت را فقط با حروف فارسی و علامت‌ها بنویسید.

> پارامتر `IFormatProvider` فقط برای سازگاری با `IFormattable` است و تأثیری در خروجی ندارد؛ خروجی همیشه مستقل از Culture سیستم است.

### متدهای آماده

| توضیح | متد | نوع خروجی | خروجی نمونه |
|---|---|---|---|
| تاریخ کوتاه | `ToShortDateString()` | `string` | `1405/09/05` |
| تاریخ کوتاه با حرف اول روز و سال دو رقمی | `ToShortDate1String()` | `string` | `پ 05 آذر 05` |
| تاریخ بلند | `ToLongDateString()` | `string` | `پنج شنبه، 05 آذر 1405` |
| تاریخ بلند همراه با ساعت کامل | `ToLongDateTimeString()` | `string` | `پنج شنبه، 05 آذر 1405 ساعت 14:35:20` |
| تاریخ بلند همراه با ساعت و دقیقه | `ToShortDateTimeString()` | `string` | `پنج شنبه، 05 آذر 1405 14:35` |
| زمان کوتاه ۱۲ ساعته | `ToShortTimeString()` | `string` | `02:35 ب.ظ` |
| زمان کامل ۲۴ ساعته | `ToLongTimeString()` | `string` | `14:35:20` |
| تاریخ به صورت عدد `yyyyMMdd` | `ToShortDateInt()` | `int` | `14050905` |
| تاریخ و زمان به صورت عدد ۱۷ رقمی | `ToLongDateTimeInt()` | `long` | `14050905143520250` |
| زمان به صورت عدد `HHmmss` | `ToTimeInt()` | `int` | `143520` |
| ساعت و دقیقه به صورت عدد `HHmm` | `ToTimeShort()` | `short` | `1435` |
| فقط بخش زمان | `GetTime()` | `TimeSpan` | `14:35:20.2500000` |
| زمان سپری‌شده تا الان | `ElapsedTime()` | `string` | `3 ساعت قبل` (بخش [زمان سپری شده](#زمان-سپری-شده)) |

> خروجی‌های عددی برای ذخیره و مرتب‌سازی در دیتابیس مناسب‌اند و با `Parse(int)` و `Parse(long)` دوباره به تاریخ تبدیل می‌شوند. توجه کنید که صفر ابتدایی در خروجی عددی حذف می‌شود؛ مثلاً `ToTimeInt()` برای ساعت 09:05:03 عدد `90503` را برمی‌گرداند.

## اعداد فارسی

با فعال کردن `PersianNumber`، همه خروجی‌های متنی با ارقام فارسی نمایش داده می‌شوند:

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20);
p.PersianNumber = true;

p.ToString("yyyy/MM/dd HH:mm");     // ۱۴۰۵/۰۹/۰۵ ۱۴:۳۵
p.ToLongDateTimeString();           // پنج شنبه، ۰۵ آذر ۱۴۰۵ ساعت ۱۴:۳۵:۲۰
p.AddDays(1).ToShortDateString();   // ۱۴۰۵/۰۹/۰۶  (تنظیم حفظ می‌شود)
```

- تمام متدها و پراپرتی‌های رشته‌ای (`ToString`، `To...String`، `TimeOfDay`، `LongTimeOfDay`، `ShortTimeOfDay` و `ElapsedTime`) از این تنظیم پیروی می‌کنند. خروجی‌های عددی طبیعتاً تغییری نمی‌کنند.
- متدهای `Add...`، `Add`، `SetTime`، پراپرتی `Date` و عملگر `+` مقدار `PersianNumber` را به نتیجه منتقل می‌کنند. سایر متدهایی که نمونه جدید می‌سازند (مانند `Parse`، `Now`، `GetFirstDayOfWeek` و `ToUniversalTime`) با مقدار پیش‌فرض `false` شروع می‌کنند.
- چون `PersianDateTime` یک `struct` است، ابتدا آن را در یک متغیر بریزید و سپس پراپرتی را تنظیم کنید. عبارت `PersianDateTime.Now.PersianNumber = true;` کامپایل نمی‌شود.

## محاسبات تاریخ

همه این متدها نمونه **جدیدی** برمی‌گردانند و نمونه اصلی تغییر نمی‌کند. برای کم کردن، عدد منفی بدهید. برخلاف `DateTime`، پارامتر این متدها از نوع `int` است.

| توضیح | متد |
|---|---|
| افزودن یا کم کردن سال | `AddYears(int years)` |
| افزودن یا کم کردن ماه | `AddMonths(int months)` |
| افزودن یا کم کردن روز | `AddDays(int days)` |
| افزودن یا کم کردن ساعت | `AddHours(int hours)` |
| افزودن یا کم کردن دقیقه | `AddMinutes(int minutes)` |
| افزودن یا کم کردن ثانیه | `AddSeconds(int seconds)` |
| افزودن یا کم کردن میلی‌ثانیه | `AddMilliseconds(int milliseconds)` |
| افزودن یک بازه زمانی | `Add(TimeSpan timeSpan)` |
| تنظیم ساعت با حفظ تاریخ | `SetTime(int hour, int minute, int second = 0, int millisecond = 0)` |
| تفاضل دو تاریخ | `Subtract(PersianDateTime persianDateTime)` ← `TimeSpan` |
| اختلاف بر حسب ماه شمسی | `MonthDifference(DateTime dateTime)` ← `int` |
| تعداد فصل‌های شمسی بین دو تاریخ | `GetDifferenceQuarter(DateTime targetDateTime)` ← `int` |

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20);

p.AddYears(1);                       // 1406/09/05 14:35:20
p.AddMonths(-2);                     // 1405/07/05 14:35:20
p.AddDays(30);                       // 1405/10/05 14:35:20
p.AddHours(12);                      // 1405/09/06 02:35:20
p.AddMinutes(-90);                   // 1405/09/05 13:05:20
p.AddSeconds(45);                    // 1405/09/05 14:36:05
p.AddMilliseconds(800);              // 1405/09/05 14:35:20.800
p.Add(new TimeSpan(2, 3, 0, 0));     // 1405/09/07 17:35:20  (۲ روز و ۳ ساعت)
p.Add(TimeSpan.FromMinutes(-30));    // 1405/09/05 14:05:20

p.SetTime(8, 30);                    // 1405/09/05 08:30:00
p.SetTime(23, 59, 59, 999);          // 1405/09/05 23:59:59.999
```

محاسبه ماه و سال بر اساس تقویم شمسی انجام می‌شود و در صورت نیاز روز به آخرین روز معتبر ماه منتقل می‌شود:

```csharp
new PersianDateTime(1405, 6, 31).AddMonths(1);    // 1405/07/30  (مهر ۳۰ روزه است)
new PersianDateTime(1403, 12, 30).AddYears(1);    // 1404/12/29  (سال 1404 کبیسه نیست)
```

### عملگرهای + و -

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20);

var later   = p + TimeSpan.FromMinutes(12);    // 1405/09/05 14:47:20
var earlier = p + TimeSpan.FromMinutes(-12);   // 1405/09/05 14:23:20

var start = new PersianDateTime(1405, 1, 1);
TimeSpan diff = p - start;                      // 250.14:35:20
Console.WriteLine(diff.Days);                   // 250
TimeSpan same = p.Subtract(start);              // همان نتیجه
TimeSpan fromGregorian = p - new DateTime(2026, 1, 1);  // تفاضل با DateTime هم کار می‌کند
```

> عملگر `-` بین `PersianDateTime` و `TimeSpan` تعریف نشده است. برای کم کردن یک بازه زمانی از `p + (-span)`، `p.Add(-span)` یا متدهای `Add...` با عدد منفی استفاده کنید.

### اختلاف بر حسب ماه و فصل

```csharp
var p = new PersianDateTime(1405, 9, 5);

// تعداد ماه‌های شمسی بین دو تاریخ (قدر مطلق، بدون توجه به روز)
p.MonthDifference(new PersianDateTime(1404, 11, 20));                            // 10
new PersianDateTime(1405, 1, 31).MonthDifference(new PersianDateTime(1405, 2, 1)); // 1

// تعداد فصل‌های شمسی بین دو تاریخ، با احتساب فصل هر دو تاریخ
p.GetDifferenceQuarter(new PersianDateTime(1405, 7, 1));    // 1  (هر دو در پاییز)
p.GetDifferenceQuarter(new PersianDateTime(1405, 1, 15));   // 3  (بهار، تابستان، پاییز)
```

پارامتر هر دو متد از نوع `DateTime` است، اما به دلیل تبدیل ضمنی می‌توانید `PersianDateTime` هم بدهید.

## مقایسه تاریخ

```csharp
var a = new PersianDateTime(1396, 3, 28);
var b = new PersianDateTime(1396, 3, 29);
var c = new PersianDateTime(1396, 3, 28);

Console.WriteLine(a > b);    // False
Console.WriteLine(a < b);    // True
Console.WriteLine(a == c);   // True
Console.WriteLine(a != c);   // False
Console.WriteLine(a >= c);   // True
Console.WriteLine(a <= b);   // True

a.CompareTo(b);              // -1  (منفی: کوچک‌تر، صفر: برابر، مثبت: بزرگ‌تر)
a.Equals(c);                 // true
a.Equals(a.ToDateTime());    // true  (مقایسه با DateTime)
a.CompareTo(DateTime.Now);   // مقایسه مستقیم با DateTime

// مقایسه با DateTime از طریق تبدیل ضمنی
bool isPast = a < DateTime.Now;   // true
```

مقایسه بر اساس مقدار `DateTime` داخلی انجام می‌شود و `PersianNumber` در آن نقشی ندارد. چون `IComparable` و `IEquatable` و `GetHashCode` پیاده‌سازی شده‌اند، می‌توانید از `List.Sort()`، متدهای LINQ مانند `OrderBy` و `Max`، و `HashSet` و `Dictionary` استفاده کنید:

```csharp
var dates = new List<PersianDateTime> { b, a, PersianDateTime.Now };
dates.Sort();                    // مرتب‌سازی صعودی
var latest = dates.Max();        // جدیدترین تاریخ
```

## ابزارهای هفته و ماه

| توضیح | عضو | خروجی برای 1405/09/05 |
|---|---|---|
| اولین روز هفته (شنبه)، بدون ساعت | `GetFirstDayOfWeek()` | `1405/08/30` |
| آخرین روز هفته (جمعه)، بدون ساعت | `GetPersianWeekend()` | `1405/09/06` |
| آخرین روز ماه | `GetPersianDateOfLastDayOfMonth()` | `1405/09/30` |
| آخرین روز سال (۲۹ یا ۳۰ اسفند) | `GetPersianDateOfLastDayOfYear()` | `1405/12/29` |
| نام ماه از روی شماره (ایستا) | `GetPersianMonthName(int monthNumber)` | `GetPersianMonthName(9)` ← `آذر` |
| شماره ماه از روی نام | `GetMonthEnum(string longMonthName)` | `GetMonthEnum("آذر")` ← `9` |

```csharp
var p = new PersianDateTime(1405, 9, 5);   // پنج شنبه

p.GetFirstDayOfWeek().ToLongDateString();  // شنبه، 30 آبان 1405
p.GetPersianWeekend().ToLongDateString();  // جمعه، 06 آذر 1405
p.GetPersianDateOfLastDayOfMonth();        // 1405/09/30
p.GetPersianDateOfLastDayOfYear();         // 1405/12/29

PersianDateTime.GetPersianMonthName(9);    // آذر
p.GetMonthEnum("آذر");                     // 9
```

- متد `GetPersianMonthName` برای عدد خارج از بازه 1 تا 12 رشته خالی برمی‌گرداند.
- متد `GetMonthEnum` یک متد نمونه‌ای است (روی هر نمونه‌ای قابل فراخوانی است) و برای نام نامعتبر `ArgumentException` پرتاب می‌کند.

مثال کاربردی، ساخت تقویم ماه جاری:

```csharp
var today = PersianDateTime.Today;
var first = new PersianDateTime(today.Year, today.Month, 1);
var last  = first.GetPersianDateOfLastDayOfMonth();

for (var day = first; day <= last; day = day.AddDays(1))
    Console.WriteLine($"{day:dd} {day.GetLongDayOfWeekName} (ستون {(int)day.PersianDayOfWeek})");
```

## تاریخ هجری قمری

### تبدیل به هجری قمری

```csharp
public HijriDateTime ToHijri(int hijriAdjustment = 0)
```

```csharp
var p = new PersianDateTime(1405, 9, 5);

var hijri = p.ToHijri();
Console.WriteLine($"{hijri.Day} {hijri.MonthName} {hijri.Year}");   // 16 جمادی الاخره 1448

var adjusted = p.ToHijri(-1);                                       // 15 جمادی الاخره 1448
```

ساختار `HijriDateTime` این خصوصیات را دارد:

| توضیح | پراپرتی | نوع |
|---|---|---|
| سال قمری | `Year` | `int` |
| شماره ماه قمری (1 تا 12) | `Month` | `int` |
| نام ماه قمری (محرم تا ذوالحجه) | `MonthName` | `string` |
| روز ماه قمری | `Day` | `int` |

> محاسبه بر پایه `HijriCalendar` دات‌نت (الگوریتم محاسباتی) است و ممکن است با تقویم رسمی که بر اساس رؤیت هلال تنظیم می‌شود یک یا دو روز اختلاف داشته باشد. با پارامتر `hijriAdjustment` می‌توانید بین 2- تا 2+ روز اصلاح کنید؛ مقدار خارج از این بازه باعث `ArgumentOutOfRangeException` می‌شود.

### روز شروع ماه رمضان

```csharp
public PersianDateTime[] GetStartDayOfRamadan(int hijriAdjustment)
```

روز شروع ماه رمضان را در **سال شمسی همان تاریخ** برمی‌گرداند (روز و ماه نمونه اهمیتی ندارد). چون سال قمری حدود ۱۱ روز از سال شمسی کوتاه‌تر است، گاهی یک سال شمسی دو بار شروع رمضان دارد؛ به همین دلیل خروجی آرایه است:

```csharp
foreach (var day in new PersianDateTime(1405, 1, 1).GetStartDayOfRamadan(0))
    Console.WriteLine(day.ToLongDateString());   // یکشنبه، 18 بهمن 1405

// سال 1402 دو بار شروع رمضان داشت
new PersianDateTime(1402, 1, 1).GetStartDayOfRamadan(0);   // [1402/01/02, 1402/12/20]
```

## زمان سپری شده

متد `ElapsedTime()` فاصله تاریخ را تا `DateTime.Now` به شکل خوانا برمی‌گرداند:

| فاصله تا الان | خروجی |
|---|---|
| کمتر از یک ساعت | «n دقیقه قبل» (حداقل 1) |
| از یک ساعت تا کمتر از یک روز | «n ساعت قبل» |
| از یک روز تا ۳۰ روز | «n روز قبل» |
| بیش از ۳۰ تا ۹۰ روز | «n ماه قبل» |
| بیش از ۹۰ روز | خروجی `ToShortDateTimeString()` |

```csharp
var now = PersianDateTime.Now;

now.AddSeconds(-20).ElapsedTime();   // 1 دقیقه قبل
now.AddMinutes(-45).ElapsedTime();   // 45 دقیقه قبل
now.AddHours(-5).ElapsedTime();      // 5 ساعت قبل
now.AddDays(-3).ElapsedTime();       // 3 روز قبل
now.AddDays(-45).ElapsedTime();      // 1 ماه قبل
now.AddDays(-100).ElapsedTime();     // تاریخ کامل، مثلاً: سه شنبه، 27 مرداد 1405 21:31
```

- اعداد به سمت پایین گرد می‌شوند؛ مثلاً ۵۹ دقیقه و ۴۰ ثانیه «59 دقیقه قبل» نمایش داده می‌شود.
- مبنای مقایسه ساعت محلی سیستم است؛ پس تاریخ باید به وقت محلی باشد، نه UTC.
- برای تاریخ‌های آینده خروجی «1 دقیقه قبل» است.

## تبدیل به DateTime و انواع دیگر

### تبدیل به میلادی و برعکس

```csharp
var p = new PersianDateTime(1405, 9, 5, 14, 35, 20);

DateTime dt1 = p;                  // تبدیل ضمنی: 2026-11-26 14:35:20
DateTime dt2 = p.ToDateTime();     // روش صریح

// از میلادی به شمسی (تبدیل ضمنی در این جهت وجود ندارد)
var back = new PersianDateTime(dt1);
```

به دلیل تبدیل ضمنی، `PersianDateTime` را می‌توان مستقیماً به هر متدی که `DateTime` می‌گیرد داد. روش پیشنهادی برای دیتابیس و JSON این است که `DateTime` ذخیره شود و فقط هنگام نمایش به `PersianDateTime` تبدیل شود:

```csharp
Console.WriteLine(new PersianDateTime(order.CreatedAt).ToLongDateTimeString());
```

### زمان جهانی و Epoch

```csharp
var now = PersianDateTime.Now;

var utc = now.ToUniversalTime();                  // تبدیل از وقت محلی سیستم به UTC
int seconds = now.ToEpochTime();                  // ثانیه‌های گذشته از 1970/01/01 میلادی
int unixTimestamp = now.ToUniversalTime().ToEpochTime();
```

> متد `ToEpochTime()` منطقه زمانی را تبدیل نمی‌کند و مستقیماً از مقدار ذخیره‌شده محاسبه می‌کند؛ برای Unix timestamp واقعی ابتدا `ToUniversalTime()` را صدا بزنید. نوع خروجی `int` است و فقط تا ژانویه 2038 معتبر است. این دو متد فقط در نسخه Standard وجود دارند.

### پیاده‌سازی IConvertible

```csharp
object boxed = new PersianDateTime(1405, 9, 5, 14, 35, 20);

Convert.ToInt32(boxed);      // 14050905             (همان ToShortDateInt)
Convert.ToInt64(boxed);      // 14050905143520000    (همان ToLongDateTimeInt)
Convert.ToDecimal(boxed);    // 14050905143520000
Convert.ToDateTime(boxed);   // 2026-11-26 14:35:20
Convert.ToString(boxed);     // 1405/09/05   14:35:20
Convert.ToBoolean(boxed);    // true  (برای MinValue مقدار false)
```

- تبدیل به `Boolean`، `DateTime`، `Decimal`، `Double`، `Int32`، `Int64`، `UInt32`، `UInt64` و `String` پشتیبانی می‌شود. تبدیل به `Byte`، `Char`، `Int16`، `SByte`، `Single` و `UInt16` استثنای `InvalidCastException` پرتاب می‌کند.
- **مهم:** فراخوانی `Convert.ToInt32(p)` روی متغیری از نوع `PersianDateTime` به دلیل تبدیل ضمنی، overload مربوط به `DateTime` را انتخاب می‌کند و خطا می‌دهد. مقدار را ابتدا به `object` یا `IConvertible` تبدیل کنید (مانند مثال بالا).

### سریال‌سازی

این ساختار `[Serializable]` است و `ISerializable` را پیاده‌سازی می‌کند؛ مقدار `DateTime` و `PersianNumber` ذخیره و بازیابی می‌شوند.

## متدهای کمکی

```csharp
// تشخیص تقریبی تاریخ میلادی در یک رشته
PersianDateTime.IsChristianDate("2024-05-01");      // true
PersianDateTime.IsChristianDate("Monday 5 May");    // true
PersianDateTime.IsChristianDate("10:30 PM");        // true
PersianDateTime.IsChristianDate("1403/02/12");      // false

// بررسی سازگاری با نوع datetime در SQL Server (از 1753/01/01 میلادی به بعد)
PersianDateTime.IsSqlDateTime(DateTime.MinValue);   // false
PersianDateTime.IsSqlDateTime(DateTime.Now);        // true
```

- متد `IsChristianDate` وقتی `true` برمی‌گرداند که رشته شامل نام انگلیسی روز یا ماه، عبارت `am`/`pm`، یا عددی چهار رقمی بین 1800 تا 9999 باشد. این بررسی تقریبی است و برای رشته‌هایی که اجزایشان با جداکننده از هم جدا شده‌اند مناسب است.
- متد `IsSqlDateTime` پیش از ذخیره در ستون `datetime` مفید است؛ چون `DateTime.MinValue` در این نوع ستون قابل ذخیره نیست.

## تفاوت دو نسخه

| موضوع | نسخه Standard | نسخه Framework |
|---|---|---|
| فضای نام | `MD.PersianDateTime.Standard` | `MD.PersianDateTime` |
| حداقل پلتفرم | دات‌نت استاندارد 2.0 | دات‌نت فریم‌ورک 2.0 |
| متد `ToUniversalTime()` | دارد | ندارد |
| متد `ToEpochTime()` | دارد | ندارد |
| متد `GetDifferenceQuarter()` | دارد | ندارد |

توسعه فعال روی نسخه Standard انجام می‌شود و اصلاحات جدید ابتدا در این نسخه اعمال می‌شوند؛ برای پروژه‌های جدید از همین نسخه استفاده کنید.

## نکات مهم

- **ساختار مقداری:** `PersianDateTime` یک `struct` است؛ مقدار پیش‌فرض آن `MinValue` است و برای تغییر `PersianNumber` باید آن را در متغیر نگه دارید.
- **سال دو رقمی:** در `Parse` با 1300 جمع می‌شود (`03` ← `1303`)؛ سال را چهار رقمی بنویسید.
- **حروف لاتین در فرمت:** هر حرف لاتین در `ToString(format)` نشانه فرمت حساب می‌شود.
- **پراپرتی‌های Get:** `GetMonthDays`، `GetWeekOfYear`، `GetWeekOfMonth`، `GetDayOfYear` و مشابه آن‌ها پراپرتی هستند و پرانتز ندارند.
- **کم کردن زمان:** عملگر `p - timeSpan` وجود ندارد؛ از `p + (-timeSpan)` یا `Add...` با عدد منفی استفاده کنید.
- **تبدیل Convert:** مقدار را پیش از `Convert.ToInt32` و مشابه آن به `object` تبدیل کنید.
- **تاریخ قمری:** ممکن است با تقویم رسمی یک یا دو روز اختلاف داشته باشد؛ از `hijriAdjustment` استفاده کنید.
- **ورودی کاربر:** برای پارس ورودی کاربر از `TryParse` استفاده کنید تا با استثنا مواجه نشوید.

## مرجع کامل API

| دسته | اعضا | توضیحات |
|---|---|---|
| سازنده‌ها | `PersianDateTime(DateTime)`، `PersianDateTime(DateTime?)`، `PersianDateTime(int year, int month, int day)`، `PersianDateTime(int year, int month, int day, int hour, int minute, int second)`، `PersianDateTime(int year, int month, int day, int hour, int minute, int second, int milliseconds)` | [ساخت نمونه](#ساخت-نمونه) |
| پراپرتی‌های ایستا | `Now`، `Today`، `MinValue`، `MaxValue` | [ساخت نمونه](#ساخت-نمونه) |
| اجزای تاریخ و زمان | `Year`، `Month`، `Day`، `Hour`، `ShortHour`، `Minute`، `Second`، `Millisecond`، `GetShortYear` | [خصوصیات](#خصوصیات) |
| نام‌ها و روز هفته | `MonthName`، `GetLongMonthName`، `GetLongDayOfWeekName`، `GetShortDayOfWeekName`، `GetPersianAmPm`، `DayOfWeek`، `PersianDayOfWeek` | [خصوصیات](#خصوصیات) |
| اطلاعات تقویمی | `GetMonthDays`، `GetWeekOfYear`، `GetWeekOfMonth`، `GetDayOfYear`، `IsLeapYear` | [خصوصیات](#خصوصیات) |
| زمان و تاریخ مشتق | `TimeOfDay`، `LongTimeOfDay`، `ShortTimeOfDay`، `Date`، `PersianNumber` | [خصوصیات](#خصوصیات) |
| پارس | `Parse(string, string dateSeparatorPattern)`، `Parse(int)`، `Parse(long)`، `TryParse(string, out PersianDateTime, string dateSeparatorPattern)`، `TryParse(int, out PersianDateTime)`، `TryParse(long, out PersianDateTime)` | [پارس کردن رشته و عدد](#پارس-کردن-رشته-و-عدد) |
| خروجی متنی | `ToString()`، `ToString(string format, IFormatProvider)`، `ToString(IFormatProvider)`، `ToShortDateString()`، `ToShortDate1String()`، `ToLongDateString()`، `ToLongDateTimeString()`، `ToShortDateTimeString()`، `ToShortTimeString()`، `ToLongTimeString()` | [خروجی متنی و عددی](#خروجی-متنی-و-عددی) |
| خروجی عددی و زمان | `ToShortDateInt()`، `ToLongDateTimeInt()`، `ToTimeInt()`، `ToTimeShort()`، `GetTime()` | [خروجی متنی و عددی](#خروجی-متنی-و-عددی) |
| محاسبات | `Add(TimeSpan)`، `AddYears`، `AddMonths`، `AddDays`، `AddHours`، `AddMinutes`، `AddSeconds`، `AddMilliseconds`، `SetTime`، `Subtract`، `MonthDifference`، `GetDifferenceQuarter` | [محاسبات تاریخ](#محاسبات-تاریخ) |
| عملگرها | `==`، `!=`، `<`، `>`، `<=`، `>=`، `PersianDateTime + TimeSpan`، `PersianDateTime - PersianDateTime`، تبدیل ضمنی به `DateTime` | [محاسبات تاریخ](#محاسبات-تاریخ) و [مقایسه تاریخ](#مقایسه-تاریخ) |
| مقایسه | `CompareTo(PersianDateTime)`، `CompareTo(DateTime)`، `Equals(PersianDateTime)`، `Equals(DateTime)`، `Equals(object)`، `GetHashCode()` | [مقایسه تاریخ](#مقایسه-تاریخ) |
| هفته و ماه و سال | `GetFirstDayOfWeek()`، `GetPersianWeekend()`، `GetPersianDateOfLastDayOfMonth()`، `GetPersianDateOfLastDayOfYear()`، `GetPersianMonthName(int)`، `GetMonthEnum(string)` | [ابزارهای هفته و ماه](#ابزارهای-هفته-و-ماه) |
| هجری قمری | `ToHijri(int hijriAdjustment = 0)`، `GetStartDayOfRamadan(int hijriAdjustment)`، ساختار `HijriDateTime` | [تاریخ هجری قمری](#تاریخ-هجری-قمری) |
| زمان سپری‌شده | `ElapsedTime()` | [زمان سپری شده](#زمان-سپری-شده) |
| تبدیل | `ToDateTime()`، `ToUniversalTime()`، `ToEpochTime()`، اعضای `IConvertible`، `GetObjectData` | [تبدیل به DateTime و انواع دیگر](#تبدیل-به-datetime-و-انواع-دیگر) |
| بررسی‌ها | `IsChristianDate(string)`، `IsSqlDateTime(DateTime)` | [متدهای کمکی](#متدهای-کمکی) |
| نوع‌های کمکی | شمارشی `PersianDayOfWeek` (شنبه = 0 تا جمعه = 6)، ساختار `HijriDateTime` | [خصوصیات](#خصوصیات) و [تاریخ هجری قمری](#تاریخ-هجری-قمری) |

## توسعه و مشارکت

برای ساخت و اجرای تست‌ها به SDK دات‌نت 10 نیاز دارید:

```shell
git clone https://github.com/Mds92/MD.PersianDateTime.git
cd MD.PersianDateTime
dotnet test
```

گزارش باگ، پیشنهاد و Pull Request در [مخزن گیت‌هاب](https://github.com/Mds92/MD.PersianDateTime) با کمال میل پذیرفته می‌شود.
