using StockAccounting.Storage;

namespace StockAccounting.Models
{
    /// <summary>
    /// Абстрактная операция движения товара: общие данные прихода и продажи.
    /// </summary>
    public abstract class Operation : Entity
    {
        private DateTime date = DateTime.Today;
        private int productId;
        private int quantity;
        private decimal price;
        private string document = "";

        /// <summary>Дата операции.</summary>
        public DateTime Date
        {
            get { return date; }
            set { date = value.Date; }
        }

        /// <summary>Код товара (ссылка на запись в products.csv).</summary>
        public int ProductId
        {
            get { return productId; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Не выбран товар.");
                }
                productId = value;
            }
        }

        /// <summary>Количество товара, шт.</summary>
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Количество должно быть больше нуля.");
                }
                quantity = value;
            }
        }

        /// <summary>Цена за единицу в этой операции, руб.</summary>
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Цена не может быть отрицательной.");
                }
                price = value;
            }
        }

        /// <summary>Номер документа (накладной или чека).</summary>
        public string Document
        {
            get { return document; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Не указан номер документа.");
                }
                if (value.Contains(CsvFormat.Separator))
                {
                    throw new ArgumentException("Номер документа не может содержать символ «;».");
                }
                document = value.Trim();
            }
        }

        /// <summary>Сумма операции, руб.</summary>
        public decimal Sum
        {
            get { return Quantity * Price; }
        }

        /// <summary>Название операции для заголовков окон («Приход», «Продажа»).</summary>
        public abstract string OperationTitle { get; }

        /// <summary>Название документа операции («Накладная», «Чек»).</summary>
        public abstract string DocumentTitle { get; }

        /// <summary>
        /// На сколько операция изменяет остаток товара:
        /// приход увеличивает остаток, продажа уменьшает.
        /// </summary>
        public abstract int GetStockChange();

        /// <summary>Строка файла: Код;Дата;КодТовара;Количество;Цена;Документ</summary>
        public override string ToCsv()
        {
            return Id + ";" + CsvFormat.FormatDate(Date) + ";" + ProductId + ";" + Quantity + ";"
                + CsvFormat.FormatDecimal(Price) + ";" + Document;
        }

        public override void ReadCsv(string[] parts)
        {
            Id = CsvFormat.ParseInt(parts[0]);
            Date = CsvFormat.ParseDate(parts[1]);
            ProductId = CsvFormat.ParseInt(parts[2]);
            Quantity = CsvFormat.ParseInt(parts[3]);
            Price = CsvFormat.ParseDecimal(parts[4]);
            Document = parts[5];
        }

        /// <summary>Краткое описание операции для сообщений.</summary>
        public override string ToString()
        {
            return OperationTitle + " от " + Date.ToString("dd.MM.yyyy") + ", № " + Document;
        }
    }
}
