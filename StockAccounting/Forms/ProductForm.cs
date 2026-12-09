using StockAccounting.Models;

namespace StockAccounting.Forms
{
    /// <summary>
    /// Окно ввода и изменения данных товара.
    /// </summary>
    public partial class ProductForm : Form
    {
        private Product result;

        /// <param name="source">Товар для изменения или null для нового товара.</param>
        public ProductForm(Product source)
        {
            InitializeComponent();
            if (source == null)
            {
                Text = "Новый товар";
            }
            else
            {
                Text = "Изменение товара";
                ShowProduct(source);
            }
        }

        /// <summary>Введенный товар (заполняется при нажатии «Сохранить»).</summary>
        public Product Result
        {
            get { return result; }
        }

        private void ShowProduct(Product product)
        {
            txtName.Text = product.Name;
            numPrice.Value = product.Price;
            numInitialStock.Value = product.InitialStock;
            numMinStock.Value = product.MinStock;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = new Product();
                product.Name = txtName.Text;
                product.Price = numPrice.Value;
                product.InitialStock = (int)numInitialStock.Value;
                product.MinStock = (int)numMinStock.Value;
                result = product;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                Messages.ShowWarning(ex.Message);
                txtName.Focus();
            }
        }
    }
}
