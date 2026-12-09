using StockAccounting.Models;

namespace StockAccounting.Logic
{
    /// <summary>
    /// Строка анализа запасов: движение одного товара за выбранный период.
    /// </summary>
    public class StockRow
    {
        public StockRow(Product product)
        {
            Product = product;
            OpeningStock = product.InitialStock;
        }

        public Product Product { get; }

        /// <summary>Остаток на начало периода Зн, шт.</summary>
        public int OpeningStock { get; private set; }

        /// <summary>Поступило за период П, шт.</summary>
        public int Received { get; private set; }

        /// <summary>Продано за период Р, шт.</summary>
        public int Sold { get; private set; }

        /// <summary>Сумма поступлений за период, руб.</summary>
        public decimal ReceivedSum { get; private set; }

        /// <summary>Выручка от продаж за период, руб.</summary>
        public decimal SoldSum { get; private set; }

        /// <summary>Остаток на конец периода Зк = Зн + П − Р, формула (1.1).</summary>
        public int ClosingStock
        {
            get { return OpeningStock + Received - Sold; }
        }

        /// <summary>Средний запас Зср = (Зн + Зк) / 2, формула (1.4).</summary>
        public decimal AverageStock
        {
            get { return (OpeningStock + ClosingStock) / 2m; }
        }

        /// <summary>Коэффициент оборачиваемости Коб = Р / Зср, формула (1.2).</summary>
        public decimal Turnover
        {
            get { return AverageStock > 0 ? Math.Round(Sold / AverageStock, 2) : 0; }
        }

        /// <summary>
        /// Оценочная стоимость остатка по текущей розничной цене: Ц × Зк, руб. (формула 1.3).
        /// </summary>
        public decimal StockValue
        {
            get { return Product.Price * ClosingStock; }
        }

        /// <summary>
        /// Товар дефицитный, если остаток меньше минимального либо равен нулю (ФТ-09).
        /// </summary>
        public bool IsDeficit
        {
            get { return ClosingStock <= 0 || ClosingStock < Product.MinStock; }
        }

        /// <summary>
        /// Учитывает операцию: до начала периода она меняет остаток на начало,
        /// внутри периода — поступление или продажи, после периода не учитывается.
        /// </summary>
        public void Apply(Operation operation, DateTime from, DateTime to)
        {
            if (operation.Date < from)
            {
                OpeningStock += operation.GetStockChange();
            }
            else if (operation.Date <= to)
            {
                AddInPeriod(operation);
            }
        }

        private void AddInPeriod(Operation operation)
        {
            if (operation is Receipt)
            {
                Received += operation.Quantity;
                ReceivedSum += operation.Sum;
            }
            else
            {
                Sold += operation.Quantity;
                SoldSum += operation.Sum;
            }
        }
    }
}