using System.Globalization;

namespace StockAccounting.Storage
{
    /// <summary>
    /// Единые правила записи значений в CSV-файлы базы учета.
    /// Числа и даты пишутся в инвариантном формате, чтобы файл одинаково
    /// читался на компьютерах с любыми региональными настройками.
    /// </summary>
    public static class CsvFormat
    {
        public const char Separator = ';';

        private const string DateFormat = "yyyy-MM-dd";
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        public static string FormatDecimal(decimal value)
        {
            return value.ToString("0.00", Culture);
        }

        public static decimal ParseDecimal(string text)
        {
            return decimal.Parse(text, NumberStyles.Number, Culture);
        }

        public static int ParseInt(string text)
        {
            return int.Parse(text, Culture);
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString(DateFormat, Culture);
        }

        public static DateTime ParseDate(string text)
        {
            return DateTime.ParseExact(text, DateFormat, Culture);
        }
    }
}
