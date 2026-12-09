namespace StockAccounting.Models
{
    /// <summary>
    /// Приход товара от поставщика по товарной накладной (строка файла receipts.csv).
    /// </summary>
    public class Receipt : Operation
    {
        public override string OperationTitle
        {
            get { return "Приход"; }
        }

        public override string DocumentTitle
        {
            get { return "Накладная"; }
        }

        /// <summary>Приход увеличивает остаток товара.</summary>
        public override int GetStockChange()
        {
            return Quantity;
        }
    }
}
