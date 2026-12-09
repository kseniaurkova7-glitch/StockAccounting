using StockAccounting.Logic;
using StockAccounting.Models;
using StockAccounting.Storage;
using System.IO;

namespace StockAccounting.Tests
{
    /// <summary>
    /// Интеграционные тесты: класс DataStore и экспорт отчетов вместе с классами модели и CSV-файлами.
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
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        private static Operation MakeOperation(Operation operation, int quantity, DateTime? date = null)
        {
            operation.Date = date ?? DateTime.Today;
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
        public void SaleBackdatedWhenFutureReceiptCoversTotal_ThrowsChronologicalException()
        {
            DateTime day1 = new DateTime(2026, 11, 1);
            DateTime day2 = new DateTime(2026, 11, 2);
            store.AddOperation(MakeOperation(new Receipt(), 10, day2));
            Assert.ThrowsException<InvalidOperationException>(
                () => store.AddOperation(MakeOperation(new Sale(), 15, day1)));
        }

        [TestMethod]
        public void RemoveReceiptWhenLaterSaleDependsOnIt_ThrowsException()
        {
            DateTime day1 = new DateTime(2026, 11, 1);
            DateTime day2 = new DateTime(2026, 11, 2);
            Receipt receipt = (Receipt)MakeOperation(new Receipt(), 10, day1);
            store.AddOperation(receipt);
            store.AddOperation(MakeOperation(new Sale(), 15, day2));
            Assert.ThrowsException<InvalidOperationException>(() => store.RemoveOperation(receipt));
        }

        [TestMethod]
        public void HistoricalNegativeOpeningStock_IsReflectedInAnalysis()
        {
            Product item = new Product();
            item.Id = 2;
            item.Name = "Товар с прошлым расходом";
            item.Price = 3.00m;
            item.InitialStock = 5;
            store.AddProduct(item);

            Operation pastSale = new Sale();
            pastSale.Date = new DateTime(2026, 10, 1);
            pastSale.ProductId = 2;
            pastSale.Quantity = 8;
            pastSale.Price = 3.00m;
            pastSale.Document = "Ч-1";
            store.Operations.Add(pastSale);

            List<StockRow> rows = StockAnalyzer.Analyze(
                store.Products, store.Operations,
                new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            StockRow row = rows.Find(r => r.Product.Id == 2);
            Assert.IsNotNull(row);
            Assert.AreEqual(-3, row.OpeningStock);
            Assert.AreEqual(-3, row.ClosingStock);
            Assert.IsTrue(row.IsDeficit);
        }

        [TestMethod]
        public void ZeroStockWithZeroMinStock_IsDeficit()
        {
            Product soap = new Product();
            soap.Name = "Мыло";
            soap.Price = 1.15m;
            soap.InitialStock = 0;
            soap.MinStock = 0;
            StockRow row = new StockRow(soap);
            Assert.IsTrue(row.IsDeficit);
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
        public void SaveAndReopen_RestoresAllData()
        {
            store.AddOperation(MakeOperation(new Receipt(), 5));
            store.AddOperation(MakeOperation(new Sale(), 2));
            store.Save();

            DataStore firstOpen = new DataStore();
            firstOpen.Open(folder);
            Assert.AreEqual(13, firstOpen.GetStock(1));

            DataStore secondOpen = new DataStore();
            secondOpen.Open(folder);
            Assert.AreEqual(1, secondOpen.Products.Count);
            Assert.AreEqual(2, secondOpen.Operations.Count);
            Assert.AreEqual(13, secondOpen.GetStock(1));
            Assert.IsFalse(secondOpen.IsModified);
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

        [TestMethod]
        public void ReportWriter_SavesTxtAndCsvReports_New()
        {
            List<StockRow> rows = StockAnalyzer.Analyze(
                store.Products, store.Operations,
                new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            string txtPath = Path.Combine(folder, "report.txt");
            string csvPath = Path.Combine(folder, "report.csv");

            ReportWriter.Save(txtPath, rows, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));
            ReportWriter.Save(csvPath, rows, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            Assert.IsTrue(File.Exists(txtPath));
            Assert.IsTrue(File.Exists(csvPath));
            StringAssert.Contains(File.ReadAllText(txtPath), "Магазин «Копеечка»");
            StringAssert.Contains(File.ReadAllText(csvPath), "Наименование;Остаток на начало");
        }

        [TestMethod]
        public void Open_NegativeIntermediateStockInCsv_ThrowsAndKeepsExistingData()
        {
            string tempFolder = Path.Combine(
                Path.GetTempPath(),
                "StockAccounting_Test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempFolder);

            try
            {
                DataStore store = new DataStore();
                store.Create(tempFolder);
                store.AddProduct(new Product
                {
                    Name = "Тестовый товар",
                    Price = 5.00m,
                    InitialStock = 10,
                    MinStock = 2
                });
                store.Save();

                File.WriteAllLines(
                    Path.Combine(tempFolder, "sales.csv"),
                    new[]
                    {
                        "Код;Дата;КодТовара;Количество;Цена;Чек",
                        "1;2026-11-01;1;15;5.00;Ч-001"
                    });

                File.WriteAllLines(
                    Path.Combine(tempFolder, "receipts.csv"),
                    new[]
                    {
                        "Код;Дата;КодТовара;Количество;Цена;Накладная",
                        "1;2026-11-02;1;10;4.00;ТН-001"
                    });

                Assert.ThrowsException<InvalidOperationException>(() => store.Open(tempFolder));
                Assert.AreEqual(1, store.Products.Count);
                Assert.AreEqual(0, store.Operations.Count);
            }
            finally
            {
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
        }

    }
}