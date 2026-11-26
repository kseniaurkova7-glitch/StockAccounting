namespace StockAccounting.Forms
{
    partial class OperationsView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle quantityStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle sumStyle = new DataGridViewCellStyle();
            panelTop = new Panel();
            lblProductFilter = new Label();
            cmbProductFilter = new ComboBox();
            lblDocumentFilter = new Label();
            txtDocumentFilter = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            grid = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colSum = new DataGridViewTextBoxColumn();
            colDocument = new DataGridViewTextBoxColumn();
            panelBottom = new Panel();
            lblTotal = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            //
            // panelTop
            //
            panelTop.Controls.Add(lblProductFilter);
            panelTop.Controls.Add(cmbProductFilter);
            panelTop.Controls.Add(lblDocumentFilter);
            panelTop.Controls.Add(txtDocumentFilter);
            panelTop.Controls.Add(btnAdd);
            panelTop.Controls.Add(btnEdit);
            panelTop.Controls.Add(btnDelete);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 46);
            panelTop.TabIndex = 0;
            //
            // lblProductFilter
            //
            lblProductFilter.AutoSize = true;
            lblProductFilter.Location = new Point(8, 16);
            lblProductFilter.Name = "lblProductFilter";
            lblProductFilter.Size = new Size(41, 15);
            lblProductFilter.TabIndex = 0;
            lblProductFilter.Text = "Товар:";
            //
            // cmbProductFilter
            //
            cmbProductFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductFilter.FormattingEnabled = true;
            cmbProductFilter.Location = new Point(58, 12);
            cmbProductFilter.Name = "cmbProductFilter";
            cmbProductFilter.Size = new Size(230, 23);
            cmbProductFilter.TabIndex = 1;
            cmbProductFilter.SelectedIndexChanged += Filter_Changed;
            //
            // lblDocumentFilter
            //
            lblDocumentFilter.AutoSize = true;
            lblDocumentFilter.Location = new Point(300, 16);
            lblDocumentFilter.Name = "lblDocumentFilter";
            lblDocumentFilter.Size = new Size(83, 15);
            lblDocumentFilter.TabIndex = 2;
            lblDocumentFilter.Text = "Документ №:";
            //
            // txtDocumentFilter
            //
            txtDocumentFilter.Location = new Point(395, 12);
            txtDocumentFilter.Name = "txtDocumentFilter";
            txtDocumentFilter.Size = new Size(120, 23);
            txtDocumentFilter.TabIndex = 3;
            txtDocumentFilter.TextChanged += Filter_Changed;
            //
            // btnAdd
            //
            btnAdd.Location = new Point(535, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 27);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(641, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 27);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(747, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 27);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.BackgroundColor = SystemColors.Window;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { colId, colDate, colProduct, colQuantity, colPrice, colSum, colDocument });
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(0, 46);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(900, 424);
            grid.TabIndex = 1;
            grid.CellDoubleClick += grid_CellDoubleClick;
            //
            // colId
            //
            colId.HeaderText = "Код";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 50;
            //
            // colDate
            //
            dateStyle.Format = "d";
            colDate.DefaultCellStyle = dateStyle;
            colDate.HeaderText = "Дата";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.Width = 90;
            //
            // colProduct
            //
            colProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProduct.HeaderText = "Товар";
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            //
            // colQuantity
            //
            quantityStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.DefaultCellStyle = quantityStyle;
            colQuantity.HeaderText = "Кол-во, шт.";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 90;
            //
            // colPrice
            //
            priceStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            priceStyle.Format = "N2";
            colPrice.DefaultCellStyle = priceStyle;
            colPrice.HeaderText = "Цена, руб.";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 90;
            //
            // colSum
            //
            sumStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            sumStyle.Format = "N2";
            colSum.DefaultCellStyle = sumStyle;
            colSum.HeaderText = "Сумма, руб.";
            colSum.Name = "colSum";
            colSum.ReadOnly = true;
            colSum.Width = 100;
            //
            // colDocument
            //
            colDocument.HeaderText = "Документ №";
            colDocument.Name = "colDocument";
            colDocument.ReadOnly = true;
            colDocument.Width = 110;
            //
            // panelBottom
            //
            panelBottom.Controls.Add(lblTotal);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 470);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(900, 30);
            panelBottom.TabIndex = 2;
            //
            // lblTotal
            //
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(8, 8);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(56, 15);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Записей: 0";
            //
            // OperationsView
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grid);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Name = "OperationsView";
            Size = new Size(900, 500);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblProductFilter;
        private ComboBox cmbProductFilter;
        private Label lblDocumentFilter;
        private TextBox txtDocumentFilter;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colProduct;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colSum;
        private DataGridViewTextBoxColumn colDocument;
        private Panel panelBottom;
        private Label lblTotal;
    }
}
