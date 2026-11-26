using StockAccounting.Logic;
using StockAccounting.Models;
using StockAccounting.Storage;

namespace StockAccounting.Forms
{
    /// <summary>
    /// Элемент управления «журнал операций». Один и тот же элемент используется
    /// на вкладке «Приход» (операции Receipt) и на вкладке «Продажи» (операции Sale).
    /// </summary>
    public partial class OperationsView : UserControl
    {
        private const string AllProductsText = "Все товары";

        private DataStore store;
        private bool isSale;

        public OperationsView()
        {
            InitializeComponent();
        }

        /// <summary>Возникает после добавления, изменения или удаления операции.</summary>
        public event EventHandler DataChanged;

        /// <summary>
        /// Настраивает журнал: какую базу показывать и какие операции — продажи или приход.
        /// </summary>
        public void Setup(DataStore store, bool isSale)
        {
            this.store = store;
            this.isSale = isSale;
            Operation sample = CreateOperation();
            colDocument.HeaderText = sample.DocumentTitle + " №";
            lblDocumentFilter.Text = sample.DocumentTitle + " №:";
        }

        /// <summary>Перечитывает данные из базы и обновляет таблицу.</summary>
        public void RefreshData()
        {
            FillProductFilter();
            ShowOperations();
        }

        /// <summary>Сообщает подписчикам (главной форме), что данные изменились.</summary>
        private void OnDataChanged()
        {
            if (DataChanged != null)
            {
                DataChanged(this, EventArgs.Empty);
            }
        }

        /// <summary>Создает пустую операцию нужного вида.</summary>
        private Operation CreateOperation()
        {
            if (isSale)
            {
                return new Sale();
            }
            return new Receipt();
        }

        /// <summary>Код товара, выбранного в фильтре; 0 — «Все товары».</summary>
        private int GetFilterProductId()
        {
            Product product = cmbProductFilter.SelectedItem as Product;
            if (product == null)
            {
                return 0;
            }
            return product.Id;
        }

        private void FillProductFilter()
        {
            int selectedId = GetFilterProductId();
            cmbProductFilter.Items.Clear();
            cmbProductFilter.Items.Add(AllProductsText);
            foreach (Product product in store.Products)
            {
                cmbProductFilter.Items.Add(product);
            }
            // после обновления списка оставляем выбранным тот же товар (по коду)
            Product same = store.FindProduct(selectedId);
            if (same != null)
            {
                cmbProductFilter.SelectedItem = same;
            }
            else
            {
                cmbProductFilter.SelectedIndex = 0;
            }
        }

        private void ShowOperations()
        {
            if (store == null)
            {
                return;
            }
            List<Operation> list = OperationFilter.ByKind(store.Operations, isSale);
            list = OperationFilter.ByProduct(list, GetFilterProductId());
            list = OperationFilter.ByDocument(list, txtDocumentFilter.Text);
            list = OperationFilter.SortByDate(list);
            FillGrid(list);
        }

        private void FillGrid(List<Operation> operations)
        {
            grid.Rows.Clear();
            decimal total = 0;
            foreach (Operation operation in operations)
            {
                string productName = "(нет товара)";
                Product product = store.FindProduct(operation.ProductId);
                if (product != null)
                {
                    productName = product.Name;
                }
                int index = grid.Rows.Add(operation.Id, operation.Date, productName, operation.Quantity,
                    operation.Price, operation.Sum, operation.Document);
                grid.Rows[index].Tag = operation;
                total += operation.Sum;
            }
            lblTotal.Text = "Записей: " + operations.Count + "     Итого на сумму: " + total.ToString("N2") + " руб.";
        }

        private Operation GetSelectedOperation()
        {
            if (grid.CurrentRow == null)
            {
                Messages.ShowWarning("Выберите запись в таблице.");
                return null;
            }
            return (Operation)grid.CurrentRow.Tag;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (store.Products.Count == 0)
            {
                Messages.ShowWarning("Сначала следует добавить товары на вкладке «Товары».");
                return;
            }
            OperationForm form = new OperationForm(CreateOperation(), null, store.Products);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    store.AddOperation(form.Result);
                    OnDataChanged();
                }
                catch (InvalidOperationException ex)
                {
                    Messages.ShowWarning(ex.Message);
                }
            }
            form.Dispose();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Operation operation = GetSelectedOperation();
            if (operation == null)
            {
                return;
            }
            OperationForm form = new OperationForm(CreateOperation(), operation, store.Products);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    store.ReplaceOperation(operation, form.Result);
                    OnDataChanged();
                }
                catch (InvalidOperationException ex)
                {
                    Messages.ShowWarning(ex.Message);
                }
            }
            form.Dispose();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Operation operation = GetSelectedOperation();
            if (operation == null || !Messages.Confirm("Удалить запись «" + operation + "»?"))
            {
                return;
            }
            try
            {
                store.RemoveOperation(operation);
                OnDataChanged();
            }
            catch (InvalidOperationException ex)
            {
                Messages.ShowWarning(ex.Message);
            }
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit_Click(sender, e);
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ShowOperations();
        }
    }
}
