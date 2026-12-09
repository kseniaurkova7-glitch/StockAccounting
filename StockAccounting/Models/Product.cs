using StockAccounting.Storage;

namespace StockAccounting.Models
{
    /// <summary>
    /// Товар магазина (строка файла products.csv).
    /// </summary>
    public class Product : Entity
    {
        private string name = "";
        private decimal price;
        private int initialStock;
        private int minStock = 5;

        /// <summary>Наименование товара.</summary>
        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Наименование товара не может быть пустым.");
                }
                if (value.Contains(CsvFormat.Separator))
                {
                    throw new ArgumentException("Наименование не может содержать символ «;».");
                }
                name = value.Trim();
            }
        }

        /// <summary>Розничная цена за единицу, руб.</summary>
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

        /// <summary>Остаток на момент начала ведения учета, шт.</summary>
        public int InitialStock
        {
            get { return initialStock; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Начальный остаток не может быть отрицательным.");
                }
                initialStock = value;
            }
        }

        /// <summary>Минимальный остаток: если остаток меньше, товар считается дефицитным, шт.</summary>
        public int MinStock
        {
            get { return minStock; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Минимальный остаток не может быть отрицательным.");
                }
                minStock = value;
            }
        }

        /// <summary>Строка файла: Код;Наименование;Цена;НачальныйОстаток;МинимальныйОстаток</summary>
        public override string ToCsv()
        {
            return Id + ";" + Name + ";" + CsvFormat.FormatDecimal(Price) + ";"
                + InitialStock + ";" + MinStock;
        }

        public override void ReadCsv(string[] parts)
        {
            Id = CsvFormat.ParseInt(parts[0]);
            Name = parts[1];
            Price = CsvFormat.ParseDecimal(parts[2]);
            InitialStock = CsvFormat.ParseInt(parts[3]);
            MinStock = CsvFormat.ParseInt(parts[4]);
        }

        /// <summary>Наименование товара — так товар показывается в раскрывающихся списках.</summary>
        public override string ToString()
        {
            return Name;
        }
    }
}
