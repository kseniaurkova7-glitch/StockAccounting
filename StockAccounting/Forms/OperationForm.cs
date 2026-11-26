using StockAccounting.Models;

namespace StockAccounting.Forms
{
    /// <summary>
    /// Окно ввода и изменения операции (прихода или продажи).
    /// Вид операции определяется переданным объектом: Receipt или Sale.
    /// </summary>
    public partial class OperationForm : Form
    {
        private readonly Operation result;
        private readonly bool isNew;

        /// <param name="target">Пустая операция нужного вида, которую заполнит окно.</param>
        /// <param name="source">Операция для изменения или null для новой операции.</param>
        /// <param name="products">Список товаров для выбора.</param>
        public OperationForm(Operation target, Operation source, List<Product> products)
        {
            InitializeComponent();
            result = target;
            isNew = source == null;
            if (isNew)
            {
                Text = target.OperationTitle + ": новая запись";
            }
            else
            {
                Text = target.OperationTitle + ": изменение записи";
            }
            lblDocument.Text = target.DocumentTitle + " №:";
            cmbProduct.DisplayMember = "Name";
            cmbProduct.ValueMember = "Id";
            cmbProduct.DataSource = new List<Product>(products);
            if (isNew)
            {
                dtpDate.Value = DateTime.Today;
                FillPriceFromProduct();
            }
            else
            {
                ShowOperation(source);
            }
        }

        /// <summary>Заполненная операция (действительна, если окно закрыто кнопкой «Сохранить»).</summary>
        public Operation Result
        {
            get { return result; }
        }

        private void ShowOperation(Operation operation)
        {
            dtpDate.Value = operation.Date;
            cmbProduct.SelectedValue = operation.ProductId;
            numQuantity.Value = operation.Quantity;
            numPrice.Value = operation.Price;
            txtDocument.Text = operation.Document;
        }

        /// <summary>Для новой операции подставляет цену выбранного товара.</summary>
        private void FillPriceFromProduct()
        {
            Product product = cmbProduct.SelectedItem as Product;
            if (isNew && product != null)
            {
                numPrice.Value = product.Price;
            }
        }

        private void ShowSum()
        {
            lblSum.Text = (numQuantity.Value * numPrice.Value).ToString("N2");
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillPriceFromProduct();
        }

        private void numValue_ValueChanged(object sender, EventArgs e)
        {
            ShowSum();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (dtpDate.Value.Date > DateTime.Today)
            {
                Messages.ShowWarning("Дата операции не может быть позже сегодняшней.");
                return;
            }
            if (cmbProduct.SelectedItem == null)
            {
                Messages.ShowWarning("Выберите товар.");
                return;
            }
            try
            {
                result.Date = dtpDate.Value;
                result.ProductId = (int)cmbProduct.SelectedValue;
                result.Quantity = (int)numQuantity.Value;
                result.Price = numPrice.Value;
                result.Document = txtDocument.Text;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                Messages.ShowWarning(ex.Message);
            }
        }
    }
}
