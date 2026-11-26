using StockAccounting.Logic;
using StockAccounting.Models;
using StockAccounting.Storage;

namespace StockAccounting.Forms
{
    /// <summary>
    /// Главное окно программы: меню «Файл», вкладки «Товары», «Приход»,
    /// «Продажи», «Остатки и анализ» и строка состояния.
    /// </summary>
    public partial class MainForm : Form
    {
        private const string AppTitle = "Учет товародвижения — магазин «Копеечка»";
        private const string DefaultFolderName = "Data";

        private readonly DataStore store = new DataStore();
        private List<StockRow> analysisRows = new List<StockRow>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbSearchField.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
            receiptsView.Setup(store, false);
            salesView.Setup(store, true);
            OpenDefaultFolder();
            RefreshAll();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                e.Cancel = true;
            }
        }

        /// <summary>При запуске открывает демонстрационную базу из папки Data рядом с программой.</summary>
        private void OpenDefaultFolder()
        {
            string folder = Path.Combine(Application.StartupPath, DefaultFolderName);
            if (store.Exists(folder))
            {
                OpenFolder(folder);
            }
        }

        // ================= Меню «Файл» =================

        private void mnuCreate_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                return;
            }
            string folder = ChooseFolder("Выберите папку для новой базы учета");
            if (folder == null)
            {
                return;
            }
            if (store.Exists(folder) && !Messages.Confirm("В папке уже есть файлы базы. Заменить их пустыми?"))
            {
                return;
            }
            try
            {
                store.Create(folder);
                Messages.ShowInfo("База учета создана в папке " + folder);
            }
            catch (Exception ex)
            {
                Messages.ShowError("Ошибка создания файлов: " + ex.Message);
            }
            RefreshAll();
        }

        private void mnuOpen_Click(object sender, EventArgs e)
        {
            if (!ConfirmSaveChanges())
            {
                return;
            }
            string folder = ChooseFolder("Выберите папку с файлами базы учета");
            if (folder != null)
            {
                OpenFolder(folder);
                RefreshAll();
            }
        }

        private void mnuSave_Click(object sender, EventArgs e)
        {
            if (SaveStore())
            {
                Messages.ShowInfo("Данные сохранены в папку " + store.FolderPath);
            }
        }

        private void mnuDelete_Click(object sender, EventArgs e)
        {
            string question = "Вы действительно хотите удалить файлы базы из папки\n"
                + store.FolderPath + "?\nЭто действие нельзя отменить.";
            if (!Messages.Confirm(question))
            {
                return;
            }
            try
            {
                store.Delete();
                Messages.ShowInfo("Файлы базы удалены.");
            }
            catch (Exception ex)
            {
                Messages.ShowError("Ошибка удаления файлов: " + ex.Message);
            }
            RefreshAll();
        }

        private void SaveReport_Click(object sender, EventArgs e)
        {
            if (!CalculateAnalysis())
            {
                return;
            }
            string path = ChooseReportFile();
            if (path == null)
            {
                return;
            }
            try
            {
                ReportWriter.Save(path, analysisRows, dtpFrom.Value, dtpTo.Value);
                Messages.ShowInfo("Отчет сохранен в файл " + path);
            }
            catch (Exception ex)
            {
                Messages.ShowError("Ошибка записи отчета: " + ex.Message);
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            Messages.ShowInfo("Объектное программное средство бухгалтерского учета товародвижения "
                + "и анализа товарных запасов магазина «Копеечка».\n\n"
                + "Данные хранятся в папке базы учета в файлах products.csv, receipts.csv и sales.csv.");
        }

        // ================= Вкладка «Товары» =================

        private void ShowProducts()
        {
            List<Product> list = SearchProducts(store.Products);
            list = ProductSorter.Sort(list, (SortMode)cmbSort.SelectedIndex);
            gridProducts.Rows.Clear();
            foreach (Product product in list)
            {
                int index = gridProducts.Rows.Add(product.Id, product.Name, product.Price,
                    product.InitialStock, product.MinStock, store.GetStock(product.Id));
                gridProducts.Rows[index].Tag = product;
            }
        }

        /// <summary>Применяет поиск по выбранному параметру: наименование, код или цена.</summary>
        private List<Product> SearchProducts(List<Product> products)
        {
            errorProvider.SetError(txtSearch, "");
            string text = txtSearch.Text.Trim();
            if (text == "")
            {
                return products;
            }
            if (cmbSearchField.SelectedIndex == 0)
            {
                return ProductSearcher.ByName(products, text);
            }
            if (cmbSearchField.SelectedIndex == 1 && int.TryParse(text, out int id))
            {
                return ProductSearcher.ById(products, id);
            }
            if (cmbSearchField.SelectedIndex == 2 && decimal.TryParse(text, out decimal price))
            {
                return ProductSearcher.ByMaxPrice(products, price);
            }
            errorProvider.SetError(txtSearch, "Введите число");
            return products;
        }

        private Product GetSelectedProduct()
        {
            if (gridProducts.CurrentRow == null)
            {
                Messages.ShowWarning("Выберите товар в таблице.");
                return null;
            }
            return (Product)gridProducts.CurrentRow.Tag;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            ProductForm form = new ProductForm(null);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    store.AddProduct(form.Result);
                }
                catch (InvalidOperationException ex)
                {
                    Messages.ShowWarning(ex.Message);
                }
                RefreshAll();
            }
            form.Dispose();
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product == null)
            {
                return;
            }
            ProductForm form = new ProductForm(product);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    store.ReplaceProduct(product, form.Result);
                }
                catch (InvalidOperationException ex)
                {
                    Messages.ShowWarning(ex.Message);
                }
                RefreshAll();
            }
            form.Dispose();
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product == null || !Messages.Confirm("Удалить товар «" + product.Name + "»?"))
            {
                return;
            }
            try
            {
                store.RemoveProduct(product);
            }
            catch (InvalidOperationException ex)
            {
                Messages.ShowWarning(ex.Message);
            }
            RefreshAll();
        }

        private void gridProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEditProduct_Click(sender, e);
            }
        }

        private void ProductFilter_Changed(object sender, EventArgs e)
        {
            ShowProducts();
        }

        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbSort.SelectedIndex = 0;
        }

        // ================= Вкладка «Остатки и анализ» =================

        /// <summary>Выполняет анализ запасов за выбранный период и показывает результат.</summary>
        private bool CalculateAnalysis()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                Messages.ShowWarning("Дата начала периода не может быть позже даты окончания.");
                return false;
            }
            analysisRows = StockAnalyzer.Analyze(store.Products, store.Operations, dtpFrom.Value, dtpTo.Value);
            if (chkDeficitOnly.Checked)
            {
                analysisRows = StockAnalyzer.OnlyDeficit(analysisRows);
            }
            FillAnalysisGrid();
            ShowTotals();
            return true;
        }

        private void FillAnalysisGrid()
        {
            gridAnalysis.Rows.Clear();
            foreach (StockRow row in analysisRows)
            {
                int index = gridAnalysis.Rows.Add(row.Product.Name, row.OpeningStock, row.Received, row.Sold,
                    row.ClosingStock, row.AverageStock, row.Turnover, row.StockValue);
                if (row.IsDeficit)
                {
                    gridAnalysis.Rows[index].DefaultCellStyle.BackColor = Color.MistyRose;
                }
            }
        }

        private void ShowTotals()
        {
            lblTotals.Text =
                "Стоимость запасов на конец периода: " + StockAnalyzer.TotalValue(analysisRows).ToString("N2") + " руб.     "
                + "Сумма поступлений: " + StockAnalyzer.TotalReceived(analysisRows).ToString("N2") + " руб.     "
                + "Выручка от продаж: " + StockAnalyzer.TotalRevenue(analysisRows).ToString("N2") + " руб.\n"
                + "Дефицитных товаров: " + StockAnalyzer.CountDeficit(analysisRows) + "     "
                + "Средняя цена товара: " + StockAnalyzer.AveragePrice(store.Products).ToString("N2") + " руб.";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAnalysis();
        }

        private void chkDeficitOnly_CheckedChanged(object sender, EventArgs e)
        {
            CalculateAnalysis();
        }

        // ================= Общие методы =================

        private void OperationsView_DataChanged(object sender, EventArgs e)
        {
            RefreshAll();
        }

        /// <summary>Обновляет все вкладки и строку состояния.</summary>
        private void RefreshAll()
        {
            ShowProducts();
            receiptsView.RefreshData();
            salesView.RefreshData();
            CalculateAnalysis();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            bool isOpen = store.IsOpen;
            tabControl.Enabled = isOpen;
            mnuSave.Enabled = isOpen;
            mnuDelete.Enabled = isOpen;
            mnuSaveReport.Enabled = isOpen;
            if (isOpen)
            {
                lblStatusPath.Text = "База: " + store.FolderPath;
            }
            else
            {
                lblStatusPath.Text = "База не открыта: Файл → Создать базу или Открыть базу";
            }
            lblStatusCount.Text = "Товаров: " + store.Products.Count + "   Операций: " + store.Operations.Count;
            if (store.IsModified)
            {
                lblStatusModified.Text = "Есть несохраненные изменения";
                Text = AppTitle + " *";
            }
            else
            {
                lblStatusModified.Text = "";
                Text = AppTitle;
            }
        }

        private void OpenFolder(string folder)
        {
            try
            {
                store.Open(folder);
            }
            catch (Exception ex)
            {
                Messages.ShowError("Ошибка чтения файлов: " + ex.Message);
            }
        }

        private bool SaveStore()
        {
            try
            {
                store.Save();
                UpdateStatus();
                return true;
            }
            catch (Exception ex)
            {
                Messages.ShowError("Ошибка записи в файл: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Если есть несохраненные изменения, предлагает их сохранить.
        /// Возвращает false, если пользователь отменил действие.
        /// </summary>
        private bool ConfirmSaveChanges()
        {
            if (!store.IsModified)
            {
                return true;
            }
            DialogResult answer = MessageBox.Show("Есть несохраненные изменения. Сохранить их?",
                AppTitle, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                return SaveStore();
            }
            return answer == DialogResult.No;
        }

        /// <summary>Окно выбора папки; null, если пользователь нажал «Отмена».</summary>
        private string ChooseFolder(string description)
        {
            string folder = null;
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = description;
            dialog.UseDescriptionForTitle = true;
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                folder = dialog.SelectedPath;
            }
            dialog.Dispose();
            return folder;
        }

        /// <summary>Окно выбора файла отчета; null, если пользователь нажал «Отмена».</summary>
        private string ChooseReportFile()
        {
            string path = null;
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Текстовый файл (*.txt)|*.txt|Файл для Microsoft Excel (*.csv)|*.csv";
            dialog.FileName = "Отчет " + dtpFrom.Value.ToString("dd.MM.yyyy") + "-" + dtpTo.Value.ToString("dd.MM.yyyy");
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                path = dialog.FileName;
            }
            dialog.Dispose();
            return path;
        }
    }
}
