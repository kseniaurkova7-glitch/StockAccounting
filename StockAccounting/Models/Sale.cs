namespace StockAccounting.Models
{
    /// <summary>
    /// Продажа товара покупателю по кассовому чеку (строка файла sales.csv).
    /// </summary>
    public class Sale : Operation
    {
        public override string OperationTitle
        {
            get { return "Продажа"; }
        }

        public override string DocumentTitle
        {
            get { return "Чек"; }
        }

        /// <summary>Продажа уменьшает остаток товара.</summary>
        public override int GetStockChange()
        {
            return -Quantity;
        }
    }
}
