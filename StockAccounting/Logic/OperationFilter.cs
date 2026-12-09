using StockAccounting.Models;

namespace StockAccounting.Logic
{
    /// <summary>
    /// Отбор и упорядочивание операций для вкладок «Приход» и «Продажи».
    /// Методы возвращают новый список, исходный список не изменяется.
    /// </summary>
    public static class OperationFilter
    {
        /// <summary>Только продажи (sales = true) или только приход (sales = false).</summary>
        public static List<Operation> ByKind(List<Operation> operations, bool sales)
        {
            List<Operation> found = new List<Operation>();
            foreach (Operation operation in operations)
            {
                bool isSale = operation is Sale;
                if (isSale == sales)
                {
                    found.Add(operation);
                }
            }
            return found;
        }

        /// <summary>Операции по одному товару; при productId = 0 — по всем товарам.</summary>
        public static List<Operation> ByProduct(List<Operation> operations, int productId)
        {
            List<Operation> found = new List<Operation>();
            foreach (Operation operation in operations)
            {
                if (productId == 0 || operation.ProductId == productId)
                {
                    found.Add(operation);
                }
            }
            return found;
        }

        /// <summary>Операции, в номере документа которых встречается текст.</summary>
        public static List<Operation> ByDocument(List<Operation> operations, string text)
        {
            List<Operation> found = new List<Operation>();
            string lowerText = text.Trim().ToLower();
            foreach (Operation operation in operations)
            {
                if (operation.Document.ToLower().Contains(lowerText))
                {
                    found.Add(operation);
                }
            }
            return found;
        }

        /// <summary>Копия списка, упорядоченная по дате (при равных датах — по коду), методом «пузырька».</summary>
        public static List<Operation> SortByDate(List<Operation> operations)
        {
            List<Operation> sorted = new List<Operation>(operations);
            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - 1 - i; j++)
                {
                    if (IsLater(sorted[j], sorted[j + 1]))
                    {
                        Operation temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }

        private static bool IsLater(Operation left, Operation right)
        {
            if (left.Date != right.Date)
            {
                return left.Date > right.Date;
            }
            return left.Id > right.Id;
        }
    }
}
