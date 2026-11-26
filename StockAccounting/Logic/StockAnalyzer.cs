using StockAccounting.Models;

namespace StockAccounting.Logic
{
    /// <summary>
    /// Анализ товарных запасов за период (индивидуальное задание).
    /// </summary>
    public static class StockAnalyzer
    {
        /// <summary>Строит строку анализа для каждого товара за период с from по to.</summary>
        public static List<StockRow> Analyze(List<Product> products, List<Operation> operations,
            DateTime from, DateTime to)
        {
            List<StockRow> rows = new List<StockRow>();
            foreach (Product product in products)
            {
                rows.Add(BuildRow(product, operations, from.Date, to.Date));
            }
            return rows;
        }

        /// <summary>Только дефицитные товары.</summary>
        public static List<StockRow> OnlyDeficit(List<StockRow> rows)
        {
            List<StockRow> found = new List<StockRow>();
            foreach (StockRow row in rows)
            {
                if (row.IsDeficit)
                {
                    found.Add(row);
                }
            }
            return found;
        }

        public static int CountDeficit(List<StockRow> rows)
        {
            return OnlyDeficit(rows).Count;
        }

        /// <summary>Общая стоимость запасов С = Σ Цi × Зi, формула (1.3), руб.</summary>
        public static decimal TotalValue(List<StockRow> rows)
        {
            decimal total = 0;
            foreach (StockRow row in rows)
            {
                total += row.StockValue;
            }
            return total;
        }

        /// <summary>Выручка от продаж за период, руб.</summary>
        public static decimal TotalRevenue(List<StockRow> rows)
        {
            decimal total = 0;
            foreach (StockRow row in rows)
            {
                total += row.SoldSum;
            }
            return total;
        }

        /// <summary>Сумма поступлений за период, руб.</summary>
        public static decimal TotalReceived(List<StockRow> rows)
        {
            decimal total = 0;
            foreach (StockRow row in rows)
            {
                total += row.ReceivedSum;
            }
            return total;
        }

        /// <summary>Средняя цена товара, руб.</summary>
        public static decimal AveragePrice(List<Product> products)
        {
            if (products.Count == 0)
            {
                return 0;
            }
            decimal sum = 0;
            foreach (Product product in products)
            {
                sum += product.Price;
            }
            return Math.Round(sum / products.Count, 2);
        }

        private static StockRow BuildRow(Product product, List<Operation> operations,
            DateTime from, DateTime to)
        {
            StockRow row = new StockRow(product);
            foreach (Operation operation in operations)
            {
                if (operation.ProductId == product.Id)
                {
                    row.Apply(operation, from, to);
                }
            }
            return row;
        }
    }
}
