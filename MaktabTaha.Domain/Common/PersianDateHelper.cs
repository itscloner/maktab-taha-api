
using System.Globalization;

namespace MaktabTaha.Domain.Common
{
    public static class PersianDateHelper
    {
        private const string DateFormat = "yyyy/MM/dd";

        #region Validation and Parsing

        /// <summary>
        /// تبدیل ارقام فارسی و عربی به انگلیسی
        /// </summary>
        private static string NormalizeDigits(string value)
        {
            var chars = value.ToCharArray();

            for (int i = 0; i < chars.Length; i++)
            {
                // Persian digits: ۰۱۲۳۴۵۶۷۸۹
                if (chars[i] >= '\u06F0' && chars[i] <= '\u06F9')
                {
                    chars[i] = (char)('0' + chars[i] - '\u06F0');
                }
                // Arabic digits: ٠١٢٣٤٥٦٧٨٩
                else if (chars[i] >= '\u0660' && chars[i] <= '\u0669')
                {
                    chars[i] = (char)('0' + chars[i] - '\u0660');
                }
            }

            return new string(chars);
        }

        /// <summary>
        /// اعتبارسنجی تاریخ شمسی و تبدیل آن به DateOnly میلادی
        /// </summary>
        public static bool TryParse(
            string? persianDate,
            out DateOnly gregorianDate)
        {
            gregorianDate = default;

            if (string.IsNullOrWhiteSpace(persianDate))
                return false;

            string date = NormalizeDigits(persianDate.Trim());

            // فرمت دقیق yyyy/MM/dd
            if (date.Length != 10 ||
                date[4] != '/' ||
                date[7] != '/')
                return false;

            for (int i = 0; i < date.Length; i++)
            {
                if (i == 4 || i == 7)
                    continue;

                if (!char.IsAsciiDigit(date[i]))
                    return false;
            }

            if (!int.TryParse(
                    date.AsSpan(0, 4),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out int year) ||

                !int.TryParse(
                    date.AsSpan(5, 2),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out int month) ||

                !int.TryParse(
                    date.AsSpan(8, 2),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out int day))
            {
                return false;
            }

            try
            {
                var calendar = new PersianCalendar();

                DateTime result = calendar.ToDateTime(
                    year,
                    month,
                    day,
                    0, 0, 0, 0);

                gregorianDate = DateOnly.FromDateTime(result);

                return true;
            }
            catch (ArgumentOutOfRangeException)
            {
                return false;
            }
        }

        /// <summary>
        /// بررسی معتبر بودن تاریخ شمسی
        /// </summary>
        public static bool IsValid(string? persianDate)
        {
            return TryParse(persianDate, out _);
        }

        /// <summary>
        /// تبدیل رشته شمسی به DateOnly میلادی
        /// در صورت نامعتبر بودن تاریخ، FormatException می‌دهد.
        /// </summary>
        public static DateOnly Parse(string persianDate)
        {
            if (!TryParse(persianDate, out var result))
                throw new FormatException(
                    $"تاریخ شمسی نامعتبر است: {persianDate}");

            return result;
        }

        /// <summary>
        /// استانداردسازی تاریخ شمسی
        /// خروجی همیشه yyyy/MM/dd با ارقام انگلیسی است.
        /// </summary>
        public static string Normalize(string persianDate)
        {
            return FromGregorianDate(Parse(persianDate));
        }

        #endregion

        #region Conversions

        /// <summary>
        /// تبدیل تاریخ شمسی به DateTime میلادی
        /// ساعت خروجی 00:00:00 است.
        /// </summary>
        public static DateTime ToGregorianDateTime(string persianDate)
        {
            return Parse(persianDate).ToDateTime(TimeOnly.MinValue);
        }

        /// <summary>
        /// تبدیل DateTime میلادی به رشته شمسی
        /// </summary>
        public static string FromGregorianDateTime(DateTime dateTime)
        {
            var calendar = new PersianCalendar();
            var date = dateTime.Date;

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0:0000}/{1:00}/{2:00}",
                calendar.GetYear(date),
                calendar.GetMonth(date),
                calendar.GetDayOfMonth(date));
        }

        /// <summary>
        /// تبدیل DateOnly میلادی به رشته شمسی
        /// </summary>
        public static string FromGregorianDate(DateOnly date)
        {
            return FromGregorianDateTime(
                date.ToDateTime(TimeOnly.MinValue));
        }

        #endregion

        #region Date Parts

        /// <summary>
        /// استخراج سال، ماه و روز شمسی
        /// </summary>
        public static (int Year, int Month, int Day) GetParts(
            string persianDate)
        {
            DateTime date = Parse(persianDate)
                .ToDateTime(TimeOnly.MinValue);

            var calendar = new PersianCalendar();

            return (
                calendar.GetYear(date),
                calendar.GetMonth(date),
                calendar.GetDayOfMonth(date)
            );
        }

        #endregion

        #region Comparisons

        /// <summary>
        /// مقایسه دو تاریخ شمسی
        /// -1: تاریخ اول کوچک‌تر
        ///  0: برابر
        ///  1: تاریخ اول بزرگ‌تر
        /// </summary>
        public static int Compare(
            string firstDate,
            string secondDate)
        {
            return Parse(firstDate).CompareTo(Parse(secondDate));
        }

        /// <summary>
        /// مقایسه تاریخ شمسی با DateTime میلادی
        /// مقایسه در سطح روز است و ساعت نادیده گرفته می‌شود.
        /// </summary>
        public static int CompareWithDateTime(
            string persianDate,
            DateTime dateTime)
        {
            var firstDate = Parse(persianDate);
            var secondDate = DateOnly.FromDateTime(dateTime);

            return firstDate.CompareTo(secondDate);
        }

        #endregion

        #region Today

        /// <summary>
        /// دریافت تاریخ شمسی امروز بر اساس ساعت محلی سرور
        /// </summary>
        public static string Today()
        {
            return FromGregorianDateTime(DateTime.Now);
        }

        /// <summary>
        /// دریافت تاریخ شمسی امروز بر اساس منطقه زمانی مشخص
        /// </summary>
        public static string Today(TimeZoneInfo timeZone)
        {
            ArgumentNullException.ThrowIfNull(timeZone);

            var now = TimeZoneInfo.ConvertTime(
                DateTimeOffset.UtcNow,
                timeZone);

            return FromGregorianDateTime(now.DateTime);
        }

        #endregion
    }
}
