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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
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
            panelTop.Margin = new Padding(6, 6, 6, 6);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1798, 98);
            panelTop.TabIndex = 0;
            // 
            // lblProductFilter
            // 
            lblProductFilter.AutoSize = true;
            lblProductFilter.Location = new Point(15, 34);
            lblProductFilter.Margin = new Padding(6, 0, 6, 0);
            lblProductFilter.Name = "lblProductFilter";
            lblProductFilter.Size = new Size(85, 32);
            lblProductFilter.TabIndex = 0;
            lblProductFilter.Text = "Товар:";
            // 
            // cmbProductFilter
            // 
            cmbProductFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductFilter.FormattingEnabled = true;
            cmbProductFilter.Location = new Point(108, 26);
            cmbProductFilter.Margin = new Padding(6, 6, 6, 6);
            cmbProductFilter.Name = "cmbProductFilter";
            cmbProductFilter.Size = new Size(424, 40);
            cmbProductFilter.TabIndex = 1;
            cmbProductFilter.SelectedIndexChanged += Filter_Changed;
            // 
            // lblDocumentFilter
            // 
            lblDocumentFilter.AutoSize = true;
            lblDocumentFilter.Location = new Point(557, 34);
            lblDocumentFilter.Margin = new Padding(6, 0, 6, 0);
            lblDocumentFilter.Name = "lblDocumentFilter";
            lblDocumentFilter.Size = new Size(162, 32);
            lblDocumentFilter.TabIndex = 2;
            lblDocumentFilter.Text = "Документ №:";
            // 
            // txtDocumentFilter
            // 
            txtDocumentFilter.Location = new Point(734, 26);
            txtDocumentFilter.Margin = new Padding(6, 6, 6, 6);
            txtDocumentFilter.Name = "txtDocumentFilter";
            txtDocumentFilter.Size = new Size(219, 39);
            txtDocumentFilter.TabIndex = 3;
            txtDocumentFilter.TextChanged += Filter_Changed;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(994, 21);
            btnAdd.Margin = new Padding(6, 6, 6, 6);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(186, 58);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(1190, 21);
            btnEdit.Margin = new Padding(6, 6, 6, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(186, 58);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1387, 21);
            btnDelete.Margin = new Padding(6, 6, 6, 6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(186, 58);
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
            grid.Location = new Point(0, 98);
            grid.Margin = new Padding(6, 6, 6, 6);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 82;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1798, 905);
            grid.TabIndex = 1;
            grid.CellDoubleClick += grid_CellDoubleClick;
            // 
            // colId
            // 
            colId.HeaderText = "Код";
            colId.MinimumWidth = 10;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 50;
            // 
            // colDate
            // 
            dataGridViewCellStyle1.Format = "d";
            colDate.DefaultCellStyle = dataGridViewCellStyle1;
            colDate.HeaderText = "Дата";
            colDate.MinimumWidth = 10;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.Width = 90;
            // 
            // colProduct
            // 
            colProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProduct.HeaderText = "Товар";
            colProduct.MinimumWidth = 10;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colQuantity
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.DefaultCellStyle = dataGridViewCellStyle2;
            colQuantity.HeaderText = "Кол-во, шт.";
            colQuantity.MinimumWidth = 10;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 90;
            // 
            // colPrice
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            colPrice.DefaultCellStyle = dataGridViewCellStyle3;
            colPrice.HeaderText = "Цена, руб.";
            colPrice.MinimumWidth = 10;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 90;
            // 
            // colSum
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N2";
            colSum.DefaultCellStyle = dataGridViewCellStyle4;
            colSum.HeaderText = "Сумма, руб.";
            colSum.MinimumWidth = 10;
            colSum.Name = "colSum";
            colSum.ReadOnly = true;
            // 
            // colDocument
            // 
            colDocument.HeaderText = "Документ №";
            colDocument.MinimumWidth = 10;
            colDocument.Name = "colDocument";
            colDocument.ReadOnly = true;
            colDocument.Width = 110;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(lblTotal);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 1003);
            panelBottom.Margin = new Padding(6, 6, 6, 6);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1798, 64);
            panelBottom.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(15, 17);
            lblTotal.Margin = new Padding(6, 0, 6, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(130, 32);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Записей: 0";
            // 
            // OperationsView
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grid);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Margin = new Padding(6, 6, 6, 6);
            Name = "OperationsView";
            Size = new Size(1798, 1067);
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
