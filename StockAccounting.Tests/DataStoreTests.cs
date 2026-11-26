using StockAccounting.Models;
using StockAccounting.Storage;

namespace StockAccounting.Tests
{
    /// <summary>
    /// Интеграционные тесты: класс DataStore вместе с классами модели и CSV-файлами.
    /// Каждый тест работает во временной папке, которая удаляется после теста.
    /// </summary>
    [TestClass]
    public class DataStoreTests
    {
        private string folder;
        private DataStore store;

        [TestInitialize]
        public void CreateTestBase()
        {
            folder = Path.Combine(Path.GetTempPath(), "StockAccountingTest_" + Guid.NewGuid());
            Directory.CreateDirectory(folder);
            store = new DataStore();
            store.Create(folder);

            Product milk = new Product();
            milk.Name = "Молоко";
            milk.Price = 2.45m;
            milk.InitialStock = 10;
            store.AddProduct(milk);
        }

        [TestCleanup]
        public void DeleteTestBase()
        {
            Directory.Delete(folder, true);
        }

        private static Operation MakeOperation(Operation operation, int quantity)
        {
            operation.Date = DateTime.Today;
            operation.ProductId = 1;
            operation.Quantity = quantity;
            operation.Price = 2.45m;
            operation.Document = "1";
            return operation;
        }

        [TestMethod]
        public void AddReceiptAndSale_ChangesStock()
        {
            store.AddOperation(MakeOperation(new Receipt(), 5));
            store.AddOperation(MakeOperation(new Sale(), 12));
            Assert.AreEqual(3, store.GetStock(1));    // 10 + 5 - 12
        }

        [TestMethod]
        public void SaleMoreThanStock_ThrowsException()
        {
            Assert.ThrowsException<InvalidOperationException>(
                () => store.AddOperation(MakeOperation(new Sale(), 11)));
            Assert.AreEqual(0, store.Operations.Count);
        }

        [TestMethod]
        public void RemoveProductWithOperations_ThrowsException()
        {
            store.AddOperation(MakeOperation(new Sale(), 1));
            Assert.ThrowsException<InvalidOperationException>(
                () => store.RemoveProduct(store.Products[0]));
        }

        [TestMethod]
        public void DuplicateName_ThrowsException()
        {
            Product copy = new Product();
            copy.Name = "МОЛОКО";
            Assert.ThrowsException<InvalidOperationException>(() => store.AddProduct(copy));
        }

        [TestMethod]
        public void SaveAndOpen_RestoresAllData()
        {
            store.AddOperation(MakeOperation(new Receipt(), 5));
            store.AddOperation(MakeOperation(new Sale(), 2));
            store.Save();

            DataStore opened = new DataStore();
            opened.Open(folder);

            Assert.AreEqual(1, opened.Products.Count);
            Assert.AreEqual(2, opened.Operations.Count);
            Assert.AreEqual(13, opened.GetStock(1));
            Assert.IsFalse(opened.IsModified);
        }

        [TestMethod]
        public void OpenDamagedFile_ThrowsInvalidDataException()
        {
            store.Save();
            File.AppendAllText(Path.Combine(folder, "sales.csv"), "1;2026-13-45;1;1;1.00;1\r\n");
            DataStore opened = new DataStore();
            Assert.ThrowsException<InvalidDataException>(() => opened.Open(folder));
        }

        [TestMethod]
        public void OpenFolderWithoutFiles_ThrowsFileNotFoundException()
        {
            string empty = Path.Combine(folder, "empty");
            Directory.CreateDirectory(empty);
            Assert.ThrowsException<FileNotFoundException>(() => new DataStore().Open(empty));
        }
    }
}
