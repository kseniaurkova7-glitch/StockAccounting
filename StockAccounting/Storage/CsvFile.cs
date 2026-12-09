using System.Text;

namespace StockAccounting.Storage
{
    /// <summary>
    /// Один CSV-файл базы учета: чтение строк, запись строк, проверка и удаление файла.
    /// Первая строка файла — заголовок с названиями столбцов.
    /// </summary>
    public class CsvFile
    {
        private readonly string fileName;
        private readonly string header;

        public CsvFile(string fileName, string header)
        {
            this.fileName = fileName;
            this.header = header;
        }

        /// <summary>Имя файла, например products.csv.</summary>
        public string FileName
        {
            get { return fileName; }
        }

        /// <summary>Сколько полей должно быть в каждой строке (по заголовку).</summary>
        public int ColumnCount
        {
            get { return header.Split(CsvFormat.Separator).Length; }
        }

        public string GetPath(string folder)
        {
            return Path.Combine(folder, fileName);
        }

        public bool Exists(string folder)
        {
            return File.Exists(GetPath(folder));
        }

        public void Delete(string folder)
        {
            File.Delete(GetPath(folder));
        }

        /// <summary>
        /// Читает все строки файла (кроме заголовка и пустых строк)
        /// и разбивает каждую строку на поля по символу «;».
        /// </summary>
        public List<string[]> ReadRows(string folder)
        {
            List<string[]> rows = new List<string[]>();
            using (StreamReader reader = new StreamReader(GetPath(folder), Encoding.UTF8))
            {
                reader.ReadLine(); // пропускаем строку заголовка
                string line = reader.ReadLine();
                while (line != null)
                {
                    if (line.Trim() != "")
                    {
                        rows.Add(SplitLine(line, rows.Count + 1));
                    }
                    line = reader.ReadLine();
                }
            }
            return rows;
        }

        /// <summary>Записывает заголовок и строки в файл (файл перезаписывается).</summary>
        public void WriteLines(string folder, List<string> lines)
        {
            using (StreamWriter writer = new StreamWriter(GetPath(folder), false, Encoding.UTF8))
            {
                writer.WriteLine(header);
                foreach (string line in lines)
                {
                    writer.WriteLine(line);
                }
            }
        }

        /// <summary>Создает исключение с понятным сообщением о поврежденной записи файла.</summary>
        public InvalidDataException MakeError(int recordNumber, string reason)
        {
            return new InvalidDataException("Файл " + fileName + ", запись " + recordNumber + ": " + reason);
        }

        private string[] SplitLine(string line, int recordNumber)
        {
            string[] parts = line.Split(CsvFormat.Separator);
            if (parts.Length != ColumnCount)
            {
                throw MakeError(recordNumber, "ожидается полей — " + ColumnCount + ", найдено — " + parts.Length + ".");
            }
            return parts;
        }
    }
}
