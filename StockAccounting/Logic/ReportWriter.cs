using System.Text;

namespace StockAccounting.Logic
{
    /// <summary>
    /// Сохранение отчета об анализе запасов: в текстовый файл (.txt)
    /// или в файл для Microsoft Excel (.csv).
    /// </summary>
    public static class ReportWriter
    {
        private const string TextRowFormat = "{0,-32}{1,9}{2,9}{3,9}{4,9}{5,9}{6,14}  {7}";

        /// <summary>Выбирает формат отчета по расширению файла и сохраняет отчет.</summary>
        public static void Save(string path, List<StockRow> rows, DateTime from, DateTime to)
        {
            if (Path.GetExtension(path).ToLower() == ".csv")
            {
                SaveCsv(path, rows);
            }
            else
            {
                SaveText(path, rows, from, to);
            }
        }

        private static void SaveText(string path, List<StockRow> rows, DateTime from, DateTime to)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("Отчет о движении и остатках товаров. Магазин «Копеечка»");
                writer.WriteLine("Период: с " + from.ToString("dd.MM.yyyy") + " по " + to.ToString("dd.MM.yyyy"));
                writer.WriteLine();
                writer.WriteLine(TextRowFormat, "Наименование", "Зн", "П", "Р", "Зк", "Коб", "Стоимость", "");
                writer.WriteLine(new string('-', 105));
                foreach (StockRow row in rows)
                {
                    writer.WriteLine(TextRowFormat, Shorten(row.Product.Name, 30),
                        row.OpeningStock, row.Received, row.Sold, row.ClosingStock,
                        row.Turnover.ToString("0.00"), row.StockValue.ToString("N2"),
                        row.IsDeficit ? "дефицит" : "");
                }
                writer.WriteLine(new string('-', 105));
                writer.WriteLine("Стоимость запасов на конец периода: " + StockAnalyzer.TotalValue(rows).ToString("N2") + " руб.");
                writer.WriteLine("Сумма поступлений за период: " + StockAnalyzer.TotalReceived(rows).ToString("N2") + " руб.");
                writer.WriteLine("Выручка от продаж за период: " + StockAnalyzer.TotalRevenue(rows).ToString("N2") + " руб.");
                writer.WriteLine("Дефицитных товаров: " + StockAnalyzer.CountDeficit(rows));
            }
        }

        private static void SaveCsv(string path, List<StockRow> rows)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("Наименование;Остаток на начало;Поступило;Продано;Остаток на конец;"
                    + "Средний запас;Оборачиваемость;Стоимость остатка;Дефицит");
                foreach (StockRow row in rows)
                {
                    string deficit = row.IsDeficit ? "да" : "нет";
                    writer.WriteLine(row.Product.Name + ";" + row.OpeningStock + ";" + row.Received + ";"
                        + row.Sold + ";" + row.ClosingStock + ";" + row.AverageStock + ";" + row.Turnover + ";"
                        + row.StockValue + ";" + deficit);
                }
            }
        }

        /// <summary>Обрезает длинное наименование, чтобы столбцы отчета не съезжали.</summary>
        private static string Shorten(string text, int maxLength)
        {
            if (text.Length <= maxLength)
            {
                return text;
            }
            return text.Substring(0, maxLength - 1) + "…";
        }
    }
}
