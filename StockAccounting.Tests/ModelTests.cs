using StockAccounting.Models;

namespace StockAccounting.Tests
{
    /// <summary>Модульные тесты классов модели данных.</summary>
    [TestClass]
    public class ModelTests
    {
        [TestMethod]
        public void Product_EmptyName_ThrowsException()
        {
            Product product = new Product();
            Assert.ThrowsException<ArgumentException>(() => product.Name = "  ");
        }

        [TestMethod]
        public void Product_NegativePrice_ThrowsException()
        {
            Product product = new Product();
            Assert.ThrowsException<ArgumentException>(() => product.Price = -1);
        }

        [TestMethod]
        public void Product_ToCsvAndReadCsv_GiveSameProduct()
        {
            Product product = new Product();
            product.Id = 1;
            product.Name = "Молоко 2,5% 1 л";
            product.Price = 2.45m;
            product.InitialStock = 40;
            product.MinStock = 20;

            Product copy = new Product();
            copy.ReadCsv(product.ToCsv().Split(';'));

            Assert.AreEqual("1;Молоко 2,5% 1 л;2.45;40;20", product.ToCsv());
            Assert.AreEqual(product.Name, copy.Name);
            Assert.AreEqual(product.Price, copy.Price);
        }

        [TestMethod]
        public void Receipt_IncreasesStock_Sale_DecreasesStock()
        {
            Operation receipt = new Receipt();
            receipt.Quantity = 10;
            Operation sale = new Sale();
            sale.Quantity = 3;

            Assert.AreEqual(10, receipt.GetStockChange());
            Assert.AreEqual(-3, sale.GetStockChange());
        }

        [TestMethod]
        public void Operation_Sum_IsQuantityTimesPrice()
        {
            Operation sale = new Sale();
            sale.Quantity = 3;
            sale.Price = 2.45m;

            Assert.AreEqual(7.35m, sale.Sum);
        }

        [TestMethod]
        public void Operation_ZeroQuantity_ThrowsException()
        {
            Operation sale = new Sale();
            Assert.ThrowsException<ArgumentException>(() => sale.Quantity = 0);
        }
    }
}
