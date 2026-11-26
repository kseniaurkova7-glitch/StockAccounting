namespace StockAccounting.Forms
{
    partial class OperationForm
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
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            lblDocument = new Label();
            txtDocument = new TextBox();
            lblSumCaption = new Label();
            lblSum = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Location = new Point(15, 21);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(35, 15);
            lblDate.TabIndex = 0;
            lblDate.Text = "Дата:";
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(140, 18);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(130, 23);
            dtpDate.TabIndex = 1;
            //
            // lblProduct
            //
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(15, 56);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(41, 15);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "Товар:";
            //
            // cmbProduct
            //
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(140, 53);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(270, 23);
            cmbProduct.TabIndex = 3;
            cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(15, 91);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(95, 15);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Количество, шт.:";
            //
            // numQuantity
            //
            numQuantity.Location = new Point(140, 88);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(130, 23);
            numQuantity.TabIndex = 5;
            numQuantity.TextAlign = HorizontalAlignment.Right;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.ValueChanged += numValue_ValueChanged;
            //
            // lblPrice
            //
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 126);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(64, 15);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Цена, руб.:";
            //
            // numPrice
            //
            numPrice.DecimalPlaces = 2;
            numPrice.Increment = new decimal(new int[] { 10, 0, 0, 131072 });
            numPrice.Location = new Point(140, 123);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(130, 23);
            numPrice.TabIndex = 7;
            numPrice.TextAlign = HorizontalAlignment.Right;
            numPrice.ThousandsSeparator = true;
            numPrice.ValueChanged += numValue_ValueChanged;
            //
            // lblDocument
            //
            lblDocument.AutoSize = true;
            lblDocument.Location = new Point(15, 161);
            lblDocument.Name = "lblDocument";
            lblDocument.Size = new Size(83, 15);
            lblDocument.TabIndex = 8;
            lblDocument.Text = "Документ №:";
            //
            // txtDocument
            //
            txtDocument.Location = new Point(140, 158);
            txtDocument.MaxLength = 30;
            txtDocument.Name = "txtDocument";
            txtDocument.Size = new Size(130, 23);
            txtDocument.TabIndex = 9;
            //
            // lblSumCaption
            //
            lblSumCaption.AutoSize = true;
            lblSumCaption.Location = new Point(15, 196);
            lblSumCaption.Name = "lblSumCaption";
            lblSumCaption.Size = new Size(74, 15);
            lblSumCaption.TabIndex = 10;
            lblSumCaption.Text = "Сумма, руб.:";
            //
            // lblSum
            //
            lblSum.AutoSize = true;
            lblSum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSum.Location = new Point(140, 196);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(32, 15);
            lblSum.TabIndex = 11;
            lblSum.Text = "0,00";
            //
            // btnOk
            //
            btnOk.Location = new Point(210, 235);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(95, 28);
            btnOk.TabIndex = 12;
            btnOk.Text = "Сохранить";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(315, 235);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 28);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // OperationForm
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(430, 280);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(lblSum);
            Controls.Add(lblSumCaption);
            Controls.Add(txtDocument);
            Controls.Add(lblDocument);
            Controls.Add(numPrice);
            Controls.Add(lblPrice);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(lblProduct);
            Controls.Add(dtpDate);
            Controls.Add(lblDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OperationForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Операция";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Label lblDocument;
        private TextBox txtDocument;
        private Label lblSumCaption;
        private Label lblSum;
        private Button btnOk;
        private Button btnCancel;
    }
}
