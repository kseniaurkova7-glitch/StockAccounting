using StockAccounting.Logic;
using StockAccounting.Models;

namespace StockAccounting.Tests
{
    /// <summary>Модульные тесты классов обработки данных.</summary>
    [TestClass]
    public class LogicTests
    {
        private static Product MakeProduct(int id, string name, decimal price, int initialStock, int minStock)
        {
            Product product = new Product();
            product.Id = id;
            product.Name = name;
            product.Price = price;
            product.InitialStock = initialStock;
            product.MinStock = minStock;
            return product;
        }

        private static List<Product> MakeProducts()
        {
            List<Product> products = new List<Product>();
            products.Add(MakeProduct(1, "Молоко", 2.45m, 40, 20));
            products.Add(MakeProduct(2, "Хлеб", 1.39m, 30, 15));
            products.Add(MakeProduct(3, "Масло сливочное", 4.29m, 25, 10));
            return products;
        }

        private static Operation MakeOperation(Operation operation, int day, int quantity)
        {
            operation.Date = new DateTime(2026, 11, day);
            operation.ProductId = 1;
            operation.Quantity = quantity;
            operation.Price = 2.45m;
            operation.Document = "1";
            return operation;
        }

        [TestMethod]
        public void SearchByName_IgnoresLetterCase()
        {
            List<Product> found = ProductSearcher.ByName(MakeProducts(), "МАСЛО");
            Assert.AreEqual(1, found.Count);
            Assert.AreEqual("Масло сливочное", found[0].Name);
        }

        [TestMethod]
        public void SearchByMaxPrice_ReturnsCheaperProducts()
        {
            List<Product> found = ProductSearcher.ByMaxPrice(MakeProducts(), 2.45m);
            Assert.AreEqual(2, found.Count);
        }

        [TestMethod]
        public void SortByPriceDescending_MostExpensiveFirst()
        {
            List<Product> sorted = ProductSorter.Sort(MakeProducts(), SortMode.ByPriceDescending);
            Assert.AreEqual(4.29m, sorted[0].Price);
            Assert.AreEqual(1.39m, sorted[2].Price);
        }

        [TestMethod]
        public void Sort_DoesNotChangeOriginalList()
        {
            List<Product> products = MakeProducts();
            ProductSorter.Sort(products, SortMode.ByName);
            Assert.AreEqual("Молоко", products[0].Name);
        }

        [TestMethod]
        public void StockRow_CalculatesFormulas()
        {
            // Зн = 40 + 20 - 10 = 50 (операции до периода), П = 30, Р = 40
            List<Operation> operations = new List<Operation>();
            operations.Add(MakeOperation(new Receipt(), 1, 20));
            operations.Add(MakeOperation(new Sale(), 2, 10));
            operations.Add(MakeOperation(new Receipt(), 10, 30));
            operations.Add(MakeOperation(new Sale(), 12, 40));
            operations.Add(MakeOperation(new Sale(), 25, 5)); // после периода — не учитывается

            List<StockRow> rows = StockAnalyzer.Analyze(MakeProducts(), operations,
                new DateTime(2026, 11, 5), new DateTime(2026, 11, 20));
            StockRow milk = rows[0];

            Assert.AreEqual(50, milk.OpeningStock);
            Assert.AreEqual(30, milk.Received);
            Assert.AreEqual(40, milk.Sold);
            Assert.AreEqual(40, milk.ClosingStock);        // (1.1) 50 + 30 - 40
            Assert.AreEqual(45m, milk.AverageStock);       // (1.4) (50 + 40) / 2
            Assert.AreEqual(0.89m, milk.Turnover);         // (1.2) 40 / 45
            Assert.AreEqual(98.00m, milk.StockValue);      // 2,45 × 40
        }

        [TestMethod]
        public void StockRow_ZeroAverageStock_TurnoverIsZero()
        {
            List<Product> products = new List<Product>();
            products.Add(MakeProduct(1, "Мыло", 1.15m, 0, 5));
            List<StockRow> rows = StockAnalyzer.Analyze(products, new List<Operation>(),
                new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            Assert.AreEqual(0m, rows[0].Turnover);
            Assert.IsTrue(rows[0].IsDeficit);
        }
    }
}
