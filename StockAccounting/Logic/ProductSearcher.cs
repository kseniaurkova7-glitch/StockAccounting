using StockAccounting.Models;

namespace StockAccounting.Logic
{
    /// <summary>
    /// Поиск товаров. Список товаров передается в методы параметром,
    /// исходный список не изменяется — возвращается новый список найденных товаров.
    /// </summary>
    public static class ProductSearcher
    {
        /// <summary>Товары, в наименовании которых встречается текст (без учета регистра).</summary>
        public static List<Product> ByName(List<Product> products, string text)
        {
            List<Product> found = new List<Product>();
            string lowerText = text.ToLower();
            foreach (Product product in products)
            {
                if (product.Name.ToLower().Contains(lowerText))
                {
                    found.Add(product);
                }
            }
            return found;
        }

        /// <summary>Товар с указанным кодом.</summary>
        public static List<Product> ById(List<Product> products, int id)
        {
            List<Product> found = new List<Product>();
            foreach (Product product in products)
            {
                if (product.Id == id)
                {
                    found.Add(product);
                }
            }
            return found;
        }

        /// <summary>Товары с ценой не выше указанной.</summary>
        public static List<Product> ByMaxPrice(List<Product> products, decimal maxPrice)
        {
            List<Product> found = new List<Product>();
            foreach (Product product in products)
            {
                if (product.Price <= maxPrice)
                {
                    found.Add(product);
                }
            }
            return found;
        }
    }
}
