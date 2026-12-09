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

        /// <summary>Открывает базу: читает все три файла и проверяет ключи, связи и хронологию остатков.</summary>
        public void Open(string folder)
        {
            CheckFileExists(productFile, folder);
            CheckFileExists(receiptFile, folder);
            CheckFileExists(saleFile, folder);

            List<Product> newProducts = new List<Product>();
            HashSet<int> productIds = new HashSet<int>();
            List<string[]> rows = productFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Product product = new Product();
                ReadRecord(product, rows[i], productFile, i + 1);
                if (!productIds.Add(product.Id))
                {
                    throw productFile.MakeError(i + 1, "повторяющийся код товара " + product.Id + ".");
                }
                newProducts.Add(product);
            }

            List<Operation> newOperations = new List<Operation>();
            HashSet<int> receiptIds = new HashSet<int>();
            rows = receiptFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Receipt receipt = new Receipt();
                ReadRecord(receipt, rows[i], receiptFile, i + 1);
                if (!receiptIds.Add(receipt.Id))
                {
                    throw receiptFile.MakeError(i + 1, "повторяющийся код прихода " + receipt.Id + ".");
                }
                if (!productIds.Contains(receipt.ProductId))
                {
                    throw receiptFile.MakeError(i + 1, "не найден товар с кодом " + receipt.ProductId + ".");
                }
                newOperations.Add(receipt);
            }

            HashSet<int> saleIds = new HashSet<int>();
            rows = saleFile.ReadRows(folder);
            for (int i = 0; i < rows.Count; i++)
            {
                Sale sale = new Sale();
                ReadRecord(sale, rows[i], saleFile, i + 1);
                if (!saleIds.Add(sale.Id))
                {
                    throw saleFile.MakeError(i + 1, "повторяющийся код продажи " + sale.Id + ".");
                }
                if (!productIds.Contains(sale.ProductId))
                {
                    throw saleFile.MakeError(i + 1, "не найден товар с кодом " + sale.ProductId + ".");
                }
                newOperations.Add(sale);
            }

            ValidateLoadedChronology(newProducts, newOperations);

            products = newProducts;
            operations = newOperations;
            folderPath = folder;
            isModified = false;
        }

        /// <summary>Записывает все списки в файлы с восстановлением при сбое записи.</summary>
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

            WriteAllFilesSafely(productLines, receiptLines, saleLines);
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
            if (product.Id <= 0)
            {
                product.Id = GetNextProductId();
            }
            else if (FindProduct(product.Id) != null)
            {
                throw new InvalidOperationException("Товар с кодом " + product.Id + " уже существует.");
            }
            products.Add(product);
            isModified = true;
        }

        /// <summary>Заменяет данные товара новыми (код товара сохраняется).</summary>
        public void ReplaceProduct(Product oldProduct, Product newProduct)
        {
            CheckNameIsFree(newProduct.Name, oldProduct.Id);
            CheckChronologicalStock(
                oldProduct.Id,
                newProduct.InitialStock,
                null,
                null,
                DateTime.MaxValue);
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
            Product product = FindProduct(operation.ProductId);
            if (product == null)
            {
                throw new InvalidOperationException("Выбран несуществующий товар.");
            }
            CheckChronologicalStock(operation.ProductId, product.InitialStock, null, operation, DateTime.MaxValue);
            if (operation.Id <= 0)
            {
                operation.Id = GetNextOperationId(operation);
            }
            operations.Add(operation);
            isModified = true;
        }

        /// <summary>Заменяет операцию новой (код операции сохраняется).</summary>
        public void ReplaceOperation(Operation oldOperation, Operation newOperation)
        {
            Product newProduct = FindProduct(newOperation.ProductId);
            if (newProduct == null)
            {
                throw new InvalidOperationException("Выбран несуществующий товар.");
            }

            if (oldOperation.ProductId == newOperation.ProductId)
            {
                CheckChronologicalStock(
                    newOperation.ProductId,
                    newProduct.InitialStock,
                    oldOperation,
                    newOperation,
                    DateTime.MaxValue);
            }
            else
            {
                Product oldProduct = FindProduct(oldOperation.ProductId);
                int oldInitial = oldProduct != null ? oldProduct.InitialStock : 0;
                CheckChronologicalStock(
                    oldOperation.ProductId,
                    oldInitial,
                    oldOperation,
                    null,
                    DateTime.MaxValue);
                CheckChronologicalStock(
                    newOperation.ProductId,
                    newProduct.InitialStock,
                    null,
                    newOperation,
                    DateTime.MaxValue);
            }

            newOperation.Id = oldOperation.Id;
            int index = operations.IndexOf(oldOperation);
            operations[index] = newOperation;
            isModified = true;
        }

        public void RemoveOperation(Operation operation)
        {
            Product product = FindProduct(operation.ProductId);
            int initialStock = product != null ? product.InitialStock : 0;
            CheckChronologicalStock(operation.ProductId, initialStock, operation, null, DateTime.MaxValue);
            operations.Remove(operation);
            isModified = true;
        }

        /// <summary>Текущий остаток товара по всем операциям, шт. (формула 1.1).</summary>
        public int GetStock(int productId)
        {
            return GetStockWithout(productId, null);
        }

        // ================= Вспомогательные методы =================

        private static void ValidateLoadedChronology(
            List<Product> loadedProducts,
            List<Operation> loadedOperations)
        {
            foreach (Product product in loadedProducts)
            {
                List<Operation> timeline = new List<Operation>();
                foreach (Operation op in loadedOperations)
                {
                    if (op.ProductId == product.Id)
                    {
                        timeline.Add(op);
                    }
                }

                timeline.Sort((a, b) =>
                {
                    int cmp = a.Date.Date.CompareTo(b.Date.Date);
                    if (cmp != 0)
                    {
                        return cmp;
                    }
                    int kindA = a is Receipt ? 0 : 1;
                    int kindB = b is Receipt ? 0 : 1;
                    if (kindA != kindB)
                    {
                        return kindA.CompareTo(kindB);
                    }
                    return a.Id.CompareTo(b.Id);
                });

                int runningStock = product.InitialStock;
                foreach (Operation op in timeline)
                {
                    runningStock += op.GetStockChange();
                    if (runningStock < 0)
                    {
                        throw new InvalidOperationException(
                            "Недостаточно товара «" + product.Name + "» на дату "
                            + op.Date.ToString("dd.MM.yyyy") + ": остаток станет " + runningStock + " шт.");
                    }
                }
            }
        }

        private void WriteAllFilesSafely(
            List<string> productLines,
            List<string> receiptLines,
            List<string> saleLines)
        {
            (CsvFile File, List<string> Lines, byte[] Backup)[] targets =
            {
                (productFile, productLines, ReadBackup(productFile)),
                (receiptFile, receiptLines, ReadBackup(receiptFile)),
                (saleFile, saleLines, ReadBackup(saleFile))
            };

            List<string> restoreErrors = new List<string>();
            try
            {
                foreach (var target in targets)
                {
                    target.File.WriteLines(folderPath, target.Lines);
                }
            }
            catch (Exception ex)
            {
                foreach (var target in targets)
                {
                    string err = RestoreBackup(target.File, target.Backup);
                    if (err != null)
                    {
                        restoreErrors.Add(err);
                    }
                }
                if (restoreErrors.Count > 0)
                {
                    throw new IOException(
                        ex.Message + " Не удалось полностью восстановить файлы: " + string.Join("; ", restoreErrors),
                        ex);
                }
                throw;
            }
        }

        private byte[] ReadBackup(CsvFile file)
        {
            string path = file.GetPath(folderPath);
            return File.Exists(path) ? File.ReadAllBytes(path) : null;
        }

        private string RestoreBackup(CsvFile file, byte[] backup)
        {
            string path = file.GetPath(folderPath);
            try
            {
                if (backup != null)
                {
                    File.WriteAllBytes(path, backup);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }
                return null;
            }
            catch (Exception ex)
            {
                return file.FileName + ": " + ex.Message;
            }
        }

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
        /// Проверяет хронологический остаток товара до указанной даты:
        /// остаток не должен уходить в минус ни на одной операции по хронологии.
        /// При совпадении дат сначала учитываются приходы, затем продажи и далее код записи.
        /// </summary>
        private void CheckChronologicalStock(
            int productId,
            int initialStock,
            Operation removed,
            Operation added,
            DateTime throughDate)
        {
            List<Operation> timeline = new List<Operation>();
            foreach (Operation op in operations)
            {
                if (op.ProductId == productId && op != removed && op.Date.Date <= throughDate.Date)
                {
                    timeline.Add(op);
                }
            }
            if (added != null && added.ProductId == productId && added.Date.Date <= throughDate.Date)
            {
                timeline.Add(added);
            }

            timeline.Sort((a, b) =>
            {
                int cmp = a.Date.Date.CompareTo(b.Date.Date);
                if (cmp != 0)
                {
                    return cmp;
                }
                int kindA = a is Receipt ? 0 : 1;
                int kindB = b is Receipt ? 0 : 1;
                if (kindA != kindB)
                {
                    return kindA.CompareTo(kindB);
                }
                return a.Id.CompareTo(b.Id);
            });

            int runningStock = initialStock;
            foreach (Operation op in timeline)
            {
                runningStock += op.GetStockChange();
                if (runningStock < 0)
                {
                    Product product = FindProduct(productId);
                    string name = product != null ? product.Name : ("ID " + productId);
                    throw new InvalidOperationException(
                        "Недостаточно товара «" + name + "» на дату "
                        + op.Date.ToString("dd.MM.yyyy") + ": остаток станет " + runningStock + " шт.");
                }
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