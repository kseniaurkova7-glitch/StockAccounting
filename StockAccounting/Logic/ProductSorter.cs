using StockAccounting.Models;

namespace StockAccounting.Logic
{
    /// <summary>Способ сортировки товаров (порядок совпадает со списком на форме).</summary>
    public enum SortMode
    {
        ById,
        ByName,
        ByPriceAscending,
        ByPriceDescending
    }

    /// <summary>
    /// Сортировка товаров методом «пузырька». Метод возвращает отсортированную
    /// копию списка, исходный список не изменяется.
    /// </summary>
    public static class ProductSorter
    {
        public static List<Product> Sort(List<Product> products, SortMode mode)
        {
            List<Product> sorted = new List<Product>(products);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - 1 - i; j++)
                {
                    if (MustSwap(sorted[j], sorted[j + 1], mode))
                    {
                        Product temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }

        /// <summary>Нужно ли поменять соседние товары местами (левый «больше» правого).</summary>
        private static bool MustSwap(Product left, Product right, SortMode mode)
        {
            switch (mode)
            {
                case SortMode.ByName:
                    return string.Compare(left.Name, right.Name, StringComparison.CurrentCultureIgnoreCase) > 0;
                case SortMode.ByPriceAscending:
                    return left.Price > right.Price;
                case SortMode.ByPriceDescending:
                    return left.Price < right.Price;
                default:
                    return left.Id > right.Id;
            }
        }
    }
}
