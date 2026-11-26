using StockAccounting.Models;

namespace StockAccounting.Storage
{
    /// <summary>
    /// База учета: папка с тремя CSV-файлами (товары, приход, продажи).
    /// Данные читаются из файлов один раз при открытии, дальше программа
    /// работает со списками в памяти и записывает их в файлы только при сохранении.
    /// </summary>
    public class DataStore
    {
        private readonly CsvFile productFile =
            new CsvFile("products.csv", "Код;Наименование;Цена;НачальныйОстаток;МинимальныйОстаток");
        private readonly CsvFile receiptFile =
            new CsvFile("receipts.csv", "Код;Дата;КодТовара;Количество;Цена;Накладная");
        private readonly CsvFile saleFile =
            new CsvFile("sales.csv", "Код;Дата;КодТовара;Количество;Цена;Чек");

        private string folderPath;
        private bool isModified;
        private List<Product> products = new List<Product>();
        private List<Operation> operations = new List<Operation>();

        /// <summary>Папка открытой базы; null, если база не открыта.</summary>
        public string FolderPath
        {
            get { return folderPath; }
        }

        public bool IsOpen
        {
            get { return folderPath != null; }
        }

        /// <summary>Есть ли изменения, не записанные в файлы.</summary>
        public bool IsModified
        {
            get { return isModified; }
        }

        /// <summary>Все товары.</summary>
        public List<Product> Products
        {
            get { return products; }
        }

        /// <summary>Все операции: и приход, и продажи.</summary>
        public List<Operation> Operations
        {
            get { return operations; }
        }

        // ================= Работа с файлами =================

        /// <summary>Есть ли в папке хотя бы один файл базы.</summary>
        public bool Exists(string folder)
        {
            return productFile.Exists(folder) || receiptFile.Exists(folder) || saleFile.Exists(folder);
        }

        /// <summary>Создает в папке пустую базу (три файла с заголовками).</summary>
        public void Create(string folder)
        {
            products = new List<Product>();
            operations = new List<Operation>();
            folderPath = folder;
            Save();
        }

        /// <summary>Открывает базу: читает все три файла.</summary>
        public void Open(string folder)
        {
            CheckFileExists(productFile, folder);
            CheckFileExists(receiptFile, folder);
            CheckFileExists(saleFile, folder);

            List<Product> newProducts = new List<Product>();
            List<string[]> rows = productFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Product product = new Product();
                ReadRecord(product, rows[i], productFile, i + 1);
                newProducts.Add(product);
            }

            List<Operation> newOperations = new List<Operation>();
            rows = receiptFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Receipt receipt = new Receipt();
                ReadRecord(receipt, rows[i], receiptFile, i + 1);
                newOperations.Add(receipt);
            }
            rows = saleFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Sale sale = new Sale();
                ReadRecord(sale, rows[i], saleFile, i + 1);
                newOperations.Add(sale);
            }

            // списки заменяются только после успешного чтения всех файлов
            products = newProducts;
            operations = newOperations;
            folderPath = folder;
            isModified = false;
        }

        /// <summary>Записывает все списки в файлы.</summary>
        public void Save()
        {
            List<string> productLines = new List<string>();
            foreach (Product product in products)
            {
                productLines.Add(product.ToCsv());
            }

            List<string> receiptLines = new List<string>();
            List<string> saleLines = new List<string>();
            foreach (Operation operation in operations)
            {
                if (operation is Receipt)
                {
                    receiptLines.Add(operation.ToCsv());
                }
                else
                {
                    saleLines.Add(operation.ToCsv());
                }
            }

            productFile.WriteLines(folderPath, productLines);
            receiptFile.WriteLines(folderPath, receiptLines);
            saleFile.WriteLines(folderPath, saleLines);
            isModified = false;
        }

        /// <summary>Удаляет файлы базы и закрывает ее.</summary>
        public void Delete()
        {
            productFile.Delete(folderPath);
            receiptFile.Delete(folderPath);
            saleFile.Delete(folderPath);
            folderPath = null;
            products = new List<Product>();
            operations = new List<Operation>();
            isModified = false;
        }

        // ================= Товары =================

        /// <summary>Находит товар по коду; null, если товара нет.</summary>
        public Product FindProduct(int productId)
        {
            foreach (Product product in products)
            {
                if (product.Id == productId)
                {
                    return product;
                }
            }
            return null;
        }

        public void AddProduct(Product product)
        {
            CheckNameIsFree(product.Name, 0);
            product.Id = GetNextProductId();
            products.Add(product);
            isModified = true;
        }

        /// <summary>Заменяет данные товара новыми (код товара сохраняется).</summary>
        public void ReplaceProduct(Product oldProduct, Product newProduct)
        {
            CheckNameIsFree(newProduct.Name, oldProduct.Id);
            int newStock = GetStock(oldProduct.Id) - oldProduct.InitialStock + newProduct.InitialStock;
            if (newStock < 0)
            {
                throw new InvalidOperationException(
                    "Нельзя уменьшить начальный остаток: текущий остаток станет " + newStock + " шт.");
            }
            newProduct.Id = oldProduct.Id;
            int index = products.IndexOf(oldProduct);
            products[index] = newProduct;
            isModified = true;
        }

        public void RemoveProduct(Product product)
        {
            if (HasOperations(product.Id))
            {
                throw new InvalidOperationException("Товар «" + product.Name
                    + "» нельзя удалить: по нему есть операции прихода или продажи.");
            }
            products.Remove(product);
            isModified = true;
        }

        // ================= Операции =================

        public void AddOperation(Operation operation)
        {
            CheckStock(operation.ProductId, null, operation);
            operation.Id = GetNextOperationId(operation);
            operations.Add(operation);
            isModified = true;
        }

        /// <summary>Заменяет операцию новой (код операции сохраняется).</summary>
        public void ReplaceOperation(Operation oldOperation, Operation newOperation)
        {
            CheckStock(newOperation.ProductId, oldOperation, newOperation);
            CheckStock(oldOperation.ProductId, oldOperation, newOperation);
            newOperation.Id = oldOperation.Id;
            int index = operations.IndexOf(oldOperation);
            operations[index] = newOperation;
            isModified = true;
        }

        public void RemoveOperation(Operation operation)
        {
            CheckStock(operation.ProductId, operation, null);
            operations.Remove(operation);
            isModified = true;
        }

        /// <summary>Текущий остаток товара по всем операциям, шт. (формула 1.1).</summary>
        public int GetStock(int productId)
        {
            return GetStockWithout(productId, null);
        }

        // ================= Вспомогательные методы =================

        /// <summary>Читает одну запись; при ошибке сообщает имя файла и номер записи.</summary>
        private static void ReadRecord(Entity record, string[] parts, CsvFile file, int number)
        {
            try
            {
                record.ReadCsv(parts);
            }
            catch (FormatException)
            {
                throw file.MakeError(number, "неверный формат числа или даты.");
            }
            catch (ArgumentException ex)
            {
                throw file.MakeError(number, ex.Message);
            }
        }

        /// <summary>Остаток товара без учета одной (исключаемой) операции.</summary>
        private int GetStockWithout(int productId, Operation excluded)
        {
            int stock = 0;
            Product product = FindProduct(productId);
            if (product != null)
            {
                stock = product.InitialStock;
            }
            foreach (Operation operation in operations)
            {
                if (operation.ProductId == productId && operation != excluded)
                {
                    stock += operation.GetStockChange();
                }
            }
            return stock;
        }

        /// <summary>
        /// Проверяет, что после замены операции removed на операцию added
        /// остаток товара не станет отрицательным.
        /// </summary>
        private void CheckStock(int productId, Operation removed, Operation added)
        {
            int stock = GetStockWithout(productId, removed);
            if (added != null && added.ProductId == productId)
            {
                stock += added.GetStockChange();
            }
            if (stock < 0)
            {
                Product product = FindProduct(productId);
                throw new InvalidOperationException("Недостаточно товара «" + product.Name
                    + "»: остаток станет " + stock + " шт.");
            }
        }

        private bool HasOperations(int productId)
        {
            foreach (Operation operation in operations)
            {
                if (operation.ProductId == productId)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Проверяет, что наименование не занято другим товаром (кроме exceptId).</summary>
        private void CheckNameIsFree(string name, int exceptId)
        {
            foreach (Product product in products)
            {
                if (product.Id != exceptId && product.Name.ToLower() == name.Trim().ToLower())
                {
                    throw new InvalidOperationException("Товар «" + name + "» уже есть в списке.");
                }
            }
        }

        private static void CheckFileExists(CsvFile file, string folder)
        {
            if (!file.Exists(folder))
            {
                throw new FileNotFoundException("В выбранной папке нет файла " + file.FileName + ".");
            }
        }

        private int GetNextProductId()
        {
            int maxId = 0;
            foreach (Product product in products)
            {
                if (product.Id > maxId)
                {
                    maxId = product.Id;
                }
            }
            return maxId + 1;
        }

        /// <summary>Следующий код среди операций того же вида (приход и продажи нумеруются отдельно).</summary>
        private int GetNextOperationId(Operation newOperation)
        {
            int maxId = 0;
            foreach (Operation operation in operations)
            {
                if (operation.GetType() == newOperation.GetType() && operation.Id > maxId)
                {
                    maxId = operation.Id;
                }
            }
            return maxId + 1;
        }
    }
}
