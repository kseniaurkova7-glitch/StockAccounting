namespace StockAccounting.Models
{
    /// <summary>
    /// Базовый абстрактный класс для всех записей, которые хранятся в CSV-файлах.
    /// Каждая запись имеет уникальный код (ключ) и умеет сохранять себя
    /// в строку файла и читать себя из строки файла.
    /// </summary>
    public abstract class Entity
    {
        private int id;

        /// <summary>Код записи (ключ). Назначается базой учета.</summary>
        public int Id
        {
            get { return id; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Код записи должен быть больше нуля.");
                }
                id = value;
            }
        }

        /// <summary>Преобразует запись в строку CSV-файла.</summary>
        public abstract string ToCsv();

        /// <summary>Заполняет запись из полей строки CSV-файла.</summary>
        public abstract void ReadCsv(string[] parts);
    }
}
