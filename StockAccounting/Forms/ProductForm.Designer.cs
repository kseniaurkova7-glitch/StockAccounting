namespace StockAccounting.Forms
{
    partial class ProductForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            txtName = new TextBox();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblInitialStock = new Label();
            numInitialStock = new NumericUpDown();
            lblMinStock = new Label();
            numMinStock = new NumericUpDown();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInitialStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinStock).BeginInit();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 21);
            lblName.Name = "lblName";
            lblName.Size = new Size(98, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Наименование:";
            //
            // txtName
            //
            txtName.Location = new Point(190, 18);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(230, 23);
            txtName.TabIndex = 1;
            //
            // lblPrice
            //
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 56);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(119, 15);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "Розничная цена, руб.:";
            //
            // numPrice
            //
            numPrice.DecimalPlaces = 2;
            numPrice.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            numPrice.Location = new Point(190, 53);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(120, 23);
            numPrice.TabIndex = 3;
            numPrice.TextAlign = HorizontalAlignment.Right;
            numPrice.ThousandsSeparator = true;
            //
            // lblInitialStock
            //
            lblInitialStock.AutoSize = true;
            lblInitialStock.Location = new Point(15, 91);
            lblInitialStock.Name = "lblInitialStock";
            lblInitialStock.Size = new Size(138, 15);
            lblInitialStock.TabIndex = 4;
            lblInitialStock.Text = "Начальный остаток, шт.:";
            //
            // numInitialStock
            //
            numInitialStock.Location = new Point(190, 88);
            numInitialStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numInitialStock.Name = "numInitialStock";
            numInitialStock.Size = new Size(120, 23);
            numInitialStock.TabIndex = 5;
            numInitialStock.TextAlign = HorizontalAlignment.Right;
            //
            // lblMinStock
            //
            lblMinStock.AutoSize = true;
            lblMinStock.Location = new Point(15, 126);
            lblMinStock.Name = "lblMinStock";
            lblMinStock.Size = new Size(152, 15);
            lblMinStock.TabIndex = 6;
            lblMinStock.Text = "Минимальный остаток, шт.:";
            //
            // numMinStock
            //
            numMinStock.Location = new Point(190, 123);
            numMinStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numMinStock.Name = "numMinStock";
            numMinStock.Size = new Size(120, 23);
            numMinStock.TabIndex = 7;
            numMinStock.TextAlign = HorizontalAlignment.Right;
            numMinStock.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // btnOk
            //
            btnOk.Location = new Point(220, 170);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(95, 28);
            btnOk.TabIndex = 8;
            btnOk.Text = "Сохранить";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(325, 170);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 28);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // ProductForm
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 215);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(numMinStock);
            Controls.Add(lblMinStock);
            Controls.Add(numInitialStock);
            Controls.Add(lblInitialStock);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtName);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Товар";
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInitialStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblInitialStock;
        private NumericUpDown numInitialStock;
        private Label lblMinStock;
        private NumericUpDown numMinStock;
        private Button btnOk;
        private Button btnCancel;
    }
}
