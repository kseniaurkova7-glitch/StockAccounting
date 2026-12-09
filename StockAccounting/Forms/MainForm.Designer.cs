namespace StockAccounting.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            menuStrip = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuCreate = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            mnuDelete = new ToolStripMenuItem();
            mnuSeparator1 = new ToolStripSeparator();
            mnuSaveReport = new ToolStripMenuItem();
            mnuSeparator2 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblStatusPath = new ToolStripStatusLabel();
            lblStatusCount = new ToolStripStatusLabel();
            lblStatusModified = new ToolStripStatusLabel();
            tabControl = new TabControl();
            tabProducts = new TabPage();
            gridProducts = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colProductPrice = new DataGridViewTextBoxColumn();
            colProductInitial = new DataGridViewTextBoxColumn();
            colProductMin = new DataGridViewTextBoxColumn();
            colProductStock = new DataGridViewTextBoxColumn();
            panelProductsTop = new Panel();
            lblSearchField = new Label();
            cmbSearchField = new ComboBox();
            txtSearch = new TextBox();
            btnResetSearch = new Button();
            lblSort = new Label();
            cmbSort = new ComboBox();
            btnAddProduct = new Button();
            btnEditProduct = new Button();
            btnDeleteProduct = new Button();
            tabReceipts = new TabPage();
            receiptsView = new OperationsView();
            tabSales = new TabPage();
            salesView = new OperationsView();
            tabAnalysis = new TabPage();
            gridAnalysis = new DataGridView();
            colAnName = new DataGridViewTextBoxColumn();
            colAnOpening = new DataGridViewTextBoxColumn();
            colAnReceived = new DataGridViewTextBoxColumn();
            colAnSold = new DataGridViewTextBoxColumn();
            colAnClosing = new DataGridViewTextBoxColumn();
            colAnAverage = new DataGridViewTextBoxColumn();
            colAnTurnover = new DataGridViewTextBoxColumn();
            colAnValue = new DataGridViewTextBoxColumn();
            panelAnalysisBottom = new Panel();
            lblTotals = new Label();
            panelAnalysisTop = new Panel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnCalculate = new Button();
            chkDeficitOnly = new CheckBox();
            btnSaveReport = new Button();
            errorProvider = new ErrorProvider(components);
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            tabControl.SuspendLayout();
            tabProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridProducts).BeginInit();
            panelProductsTop.SuspendLayout();
            tabReceipts.SuspendLayout();
            tabSales.SuspendLayout();
            tabAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridAnalysis).BeginInit();
            panelAnalysisBottom.SuspendLayout();
            panelAnalysisTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(11, 4, 0, 4);
            menuStrip.Size = new Size(2553, 44);
            menuStrip.TabIndex = 0;
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuCreate, mnuOpen, mnuSave, mnuDelete, mnuSeparator1, mnuSaveReport, mnuSeparator2, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(90, 36);
            mnuFile.Text = "&Файл";
            // 
            // mnuCreate
            // 
            mnuCreate.Name = "mnuCreate";
            mnuCreate.ShortcutKeys = Keys.Control | Keys.N;
            mnuCreate.Size = new Size(396, 44);
            mnuCreate.Text = "Создать базу...";
            mnuCreate.Click += mnuCreate_Click;
            // 
            // mnuOpen
            // 
            mnuOpen.Name = "mnuOpen";
            mnuOpen.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpen.Size = new Size(396, 44);
            mnuOpen.Text = "Открыть базу...";
            mnuOpen.Click += mnuOpen_Click;
            // 
            // mnuSave
            // 
            mnuSave.Name = "mnuSave";
            mnuSave.ShortcutKeys = Keys.Control | Keys.S;
            mnuSave.Size = new Size(396, 44);
            mnuSave.Text = "Сохранить";
            mnuSave.Click += mnuSave_Click;
            // 
            // mnuDelete
            // 
            mnuDelete.Name = "mnuDelete";
            mnuDelete.Size = new Size(396, 44);
            mnuDelete.Text = "Удалить базу...";
            mnuDelete.Click += mnuDelete_Click;
            // 
            // mnuSeparator1
            // 
            mnuSeparator1.Name = "mnuSeparator1";
            mnuSeparator1.Size = new Size(393, 6);
            // 
            // mnuSaveReport
            // 
            mnuSaveReport.Name = "mnuSaveReport";
            mnuSaveReport.Size = new Size(396, 44);
            mnuSaveReport.Text = "Сохранить отчет...";
            mnuSaveReport.Click += SaveReport_Click;
            // 
            // mnuSeparator2
            // 
            mnuSeparator2.Name = "mnuSeparator2";
            mnuSeparator2.Size = new Size(393, 6);
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(396, 44);
            mnuExit.Text = "Выход";
            mnuExit.Click += mnuExit_Click;
            // 
            // mnuHelp
            // 
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuAbout });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(126, 36);
            mnuHelp.Text = "&Справка";
            // 
            // mnuAbout
            // 
            mnuAbout.Name = "mnuAbout";
            mnuAbout.Size = new Size(296, 44);
            mnuAbout.Text = "О программе";
            mnuAbout.Click += mnuAbout_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(32, 32);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusPath, lblStatusCount, lblStatusModified });
            statusStrip.Location = new Point(0, 1345);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(2, 0, 26, 0);
            statusStrip.Size = new Size(2553, 42);
            statusStrip.TabIndex = 2;
            // 
            // lblStatusPath
            // 
            lblStatusPath.Name = "lblStatusPath";
            lblStatusPath.Size = new Size(2234, 32);
            lblStatusPath.Spring = true;
            lblStatusPath.Text = "База не открыта";
            lblStatusPath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatusCount
            // 
            lblStatusCount.Name = "lblStatusCount";
            lblStatusCount.Size = new Size(291, 32);
            lblStatusCount.Text = "Товаров: 0   Операций: 0";
            // 
            // lblStatusModified
            // 
            lblStatusModified.ForeColor = Color.Firebrick;
            lblStatusModified.Name = "lblStatusModified";
            lblStatusModified.Size = new Size(0, 32);
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabProducts);
            tabControl.Controls.Add(tabReceipts);
            tabControl.Controls.Add(tabSales);
            tabControl.Controls.Add(tabAnalysis);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 44);
            tabControl.Margin = new Padding(6);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(2553, 1301);
            tabControl.TabIndex = 1;
            // 
            // tabProducts
            // 
            tabProducts.Controls.Add(gridProducts);
            tabProducts.Controls.Add(panelProductsTop);
            tabProducts.Location = new Point(8, 46);
            tabProducts.Margin = new Padding(6);
            tabProducts.Name = "tabProducts";
            tabProducts.Padding = new Padding(6);
            tabProducts.Size = new Size(2537, 1247);
            tabProducts.TabIndex = 0;
            tabProducts.Text = "Товары";
            tabProducts.UseVisualStyleBackColor = true;
            // 
            // gridProducts
            // 
            gridProducts.AllowUserToAddRows = false;
            gridProducts.AllowUserToDeleteRows = false;
            gridProducts.AllowUserToResizeRows = false;
            gridProducts.BackgroundColor = SystemColors.Window;
            gridProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridProducts.Columns.AddRange(new DataGridViewColumn[] { colProductId, colProductName, colProductPrice, colProductInitial, colProductMin, colProductStock });
            gridProducts.Dock = DockStyle.Fill;
            gridProducts.Location = new Point(6, 172);
            gridProducts.Margin = new Padding(6);
            gridProducts.MultiSelect = false;
            gridProducts.Name = "gridProducts";
            gridProducts.ReadOnly = true;
            gridProducts.RowHeadersVisible = false;
            gridProducts.RowHeadersWidth = 82;
            gridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProducts.Size = new Size(2525, 1069);
            gridProducts.TabIndex = 1;
            gridProducts.CellDoubleClick += gridProducts_CellDoubleClick;
            // 
            // colProductId
            // 
            colProductId.HeaderText = "Код";
            colProductId.MinimumWidth = 10;
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;
            colProductId.Width = 50;
            // 
            // colProductName
            // 
            colProductName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProductName.HeaderText = "Наименование";
            colProductName.MinimumWidth = 10;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            // 
            // colProductPrice
            // 
            dataGridViewCellStyle19.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle19.Format = "N2";
            colProductPrice.DefaultCellStyle = dataGridViewCellStyle19;
            colProductPrice.HeaderText = "Цена, руб.";
            colProductPrice.MinimumWidth = 10;
            colProductPrice.Name = "colProductPrice";
            colProductPrice.ReadOnly = true;
            colProductPrice.Width = 200;
            // 
            // colProductInitial
            // 
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleRight;
            colProductInitial.DefaultCellStyle = dataGridViewCellStyle20;
            colProductInitial.HeaderText = "Начальный остаток, шт.";
            colProductInitial.MinimumWidth = 10;
            colProductInitial.Name = "colProductInitial";
            colProductInitial.ReadOnly = true;
            colProductInitial.Width = 130;
            // 
            // colProductMin
            // 
            dataGridViewCellStyle21.Alignment = DataGridViewContentAlignment.MiddleRight;
            colProductMin.DefaultCellStyle = dataGridViewCellStyle21;
            colProductMin.HeaderText = "Минимальный остаток, шт.";
            colProductMin.MinimumWidth = 10;
            colProductMin.Name = "colProductMin";
            colProductMin.ReadOnly = true;
            colProductMin.Width = 130;
            // 
            // colProductStock
            // 
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle22.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            colProductStock.DefaultCellStyle = dataGridViewCellStyle22;
            colProductStock.HeaderText = "Текущий остаток, шт.";
            colProductStock.MinimumWidth = 10;
            colProductStock.Name = "colProductStock";
            colProductStock.ReadOnly = true;
            colProductStock.Width = 130;
            // 
            // panelProductsTop
            // 
            panelProductsTop.Controls.Add(lblSearchField);
            panelProductsTop.Controls.Add(cmbSearchField);
            panelProductsTop.Controls.Add(txtSearch);
            panelProductsTop.Controls.Add(btnResetSearch);
            panelProductsTop.Controls.Add(lblSort);
            panelProductsTop.Controls.Add(cmbSort);
            panelProductsTop.Controls.Add(btnAddProduct);
            panelProductsTop.Controls.Add(btnEditProduct);
            panelProductsTop.Controls.Add(btnDeleteProduct);
            panelProductsTop.Dock = DockStyle.Top;
            panelProductsTop.Location = new Point(6, 6);
            panelProductsTop.Margin = new Padding(6);
            panelProductsTop.Name = "panelProductsTop";
            panelProductsTop.Size = new Size(2525, 166);
            panelProductsTop.TabIndex = 0;
            // 
            // lblSearchField
            // 
            lblSearchField.AutoSize = true;
            lblSearchField.Location = new Point(15, 32);
            lblSearchField.Margin = new Padding(6, 0, 6, 0);
            lblSearchField.Name = "lblSearchField";
            lblSearchField.Size = new Size(129, 32);
            lblSearchField.TabIndex = 0;
            lblSearchField.Text = "Искать по:";
            // 
            // cmbSearchField
            // 
            cmbSearchField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchField.FormattingEnabled = true;
            cmbSearchField.Items.AddRange(new object[] { "Наименованию", "Коду", "Цене (не выше)" });
            cmbSearchField.Location = new Point(167, 23);
            cmbSearchField.Margin = new Padding(6);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new Size(275, 40);
            cmbSearchField.TabIndex = 1;
            cmbSearchField.SelectedIndexChanged += ProductFilter_Changed;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(464, 23);
            txtSearch.Margin = new Padding(6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Текст для поиска";
            txtSearch.Size = new Size(424, 39);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += ProductFilter_Changed;
            // 
            // btnResetSearch
            // 
            btnResetSearch.Location = new Point(929, 19);
            btnResetSearch.Margin = new Padding(6);
            btnResetSearch.Name = "btnResetSearch";
            btnResetSearch.Size = new Size(186, 58);
            btnResetSearch.TabIndex = 3;
            btnResetSearch.Text = "Сбросить";
            btnResetSearch.UseVisualStyleBackColor = true;
            btnResetSearch.Click += btnResetSearch_Click;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(15, 102);
            lblSort.Margin = new Padding(6, 0, 6, 0);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(151, 32);
            lblSort.TabIndex = 4;
            lblSort.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "По коду", "По наименованию", "По цене (возрастание)", "По цене (убывание)" });
            cmbSort.Location = new Point(167, 94);
            cmbSort.Margin = new Padding(6);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(275, 40);
            cmbSort.TabIndex = 5;
            cmbSort.SelectedIndexChanged += ProductFilter_Changed;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Location = new Point(464, 90);
            btnAddProduct.Margin = new Padding(6);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(204, 58);
            btnAddProduct.TabIndex = 6;
            btnAddProduct.Text = "Добавить";
            btnAddProduct.UseVisualStyleBackColor = true;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnEditProduct
            // 
            btnEditProduct.Location = new Point(687, 90);
            btnEditProduct.Margin = new Padding(6);
            btnEditProduct.Name = "btnEditProduct";
            btnEditProduct.Size = new Size(204, 58);
            btnEditProduct.TabIndex = 7;
            btnEditProduct.Text = "Изменить";
            btnEditProduct.UseVisualStyleBackColor = true;
            btnEditProduct.Click += btnEditProduct_Click;
            // 
            // btnDeleteProduct
            // 
            btnDeleteProduct.Location = new Point(910, 90);
            btnDeleteProduct.Margin = new Padding(6);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(204, 58);
            btnDeleteProduct.TabIndex = 8;
            btnDeleteProduct.Text = "Удалить";
            btnDeleteProduct.UseVisualStyleBackColor = true;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            // 
            // tabReceipts
            // 
            tabReceipts.Controls.Add(receiptsView);
            tabReceipts.Location = new Point(8, 46);
            tabReceipts.Margin = new Padding(6);
            tabReceipts.Name = "tabReceipts";
            tabReceipts.Padding = new Padding(6);
            tabReceipts.Size = new Size(2027, 1247);
            tabReceipts.TabIndex = 1;
            tabReceipts.Text = "Приход";
            tabReceipts.UseVisualStyleBackColor = true;
            // 
            // receiptsView
            // 
            receiptsView.Dock = DockStyle.Fill;
            receiptsView.Location = new Point(6, 6);
            receiptsView.Margin = new Padding(11, 13, 11, 13);
            receiptsView.Name = "receiptsView";
            receiptsView.Size = new Size(2015, 1235);
            receiptsView.TabIndex = 0;
            receiptsView.DataChanged += OperationsView_DataChanged;
            // 
            // tabSales
            // 
            tabSales.Controls.Add(salesView);
            tabSales.Location = new Point(8, 46);
            tabSales.Margin = new Padding(6);
            tabSales.Name = "tabSales";
            tabSales.Padding = new Padding(6);
            tabSales.Size = new Size(2027, 1247);
            tabSales.TabIndex = 2;
            tabSales.Text = "Продажи";
            tabSales.UseVisualStyleBackColor = true;
            // 
            // salesView
            // 
            salesView.Dock = DockStyle.Fill;
            salesView.Location = new Point(6, 6);
            salesView.Margin = new Padding(11, 13, 11, 13);
            salesView.Name = "salesView";
            salesView.Size = new Size(2015, 1235);
            salesView.TabIndex = 0;
            salesView.DataChanged += OperationsView_DataChanged;
            // 
            // tabAnalysis
            // 
            tabAnalysis.Controls.Add(gridAnalysis);
            tabAnalysis.Controls.Add(panelAnalysisBottom);
            tabAnalysis.Controls.Add(panelAnalysisTop);
            tabAnalysis.Location = new Point(8, 46);
            tabAnalysis.Margin = new Padding(6);
            tabAnalysis.Name = "tabAnalysis";
            tabAnalysis.Padding = new Padding(6);
            tabAnalysis.Size = new Size(2537, 1247);
            tabAnalysis.TabIndex = 3;
            tabAnalysis.Text = "Остатки и анализ";
            tabAnalysis.UseVisualStyleBackColor = true;
            // 
            // gridAnalysis
            // 
            gridAnalysis.AllowUserToAddRows = false;
            gridAnalysis.AllowUserToDeleteRows = false;
            gridAnalysis.AllowUserToResizeRows = false;
            gridAnalysis.BackgroundColor = SystemColors.Window;
            gridAnalysis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridAnalysis.Columns.AddRange(new DataGridViewColumn[] { colAnName, colAnOpening, colAnReceived, colAnSold, colAnClosing, colAnAverage, colAnTurnover, colAnValue });
            gridAnalysis.Dock = DockStyle.Fill;
            gridAnalysis.Location = new Point(6, 104);
            gridAnalysis.Margin = new Padding(6);
            gridAnalysis.MultiSelect = false;
            gridAnalysis.Name = "gridAnalysis";
            gridAnalysis.ReadOnly = true;
            gridAnalysis.RowHeadersVisible = false;
            gridAnalysis.RowHeadersWidth = 82;
            gridAnalysis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAnalysis.Size = new Size(2525, 1009);
            gridAnalysis.TabIndex = 1;
            // 
            // colAnName
            // 
            colAnName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAnName.HeaderText = "Наименование";
            colAnName.MinimumWidth = 10;
            colAnName.Name = "colAnName";
            colAnName.ReadOnly = true;
            // 
            // colAnOpening
            // 
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAnOpening.DefaultCellStyle = dataGridViewCellStyle12;
            colAnOpening.HeaderText = "Остаток на начало (Зн)";
            colAnOpening.MinimumWidth = 10;
            colAnOpening.Name = "colAnOpening";
            colAnOpening.ReadOnly = true;
            colAnOpening.Width = 105;
            // 
            // colAnReceived
            // 
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAnReceived.DefaultCellStyle = dataGridViewCellStyle13;
            colAnReceived.HeaderText = "Поступило (П)";
            colAnReceived.MinimumWidth = 10;
            colAnReceived.Name = "colAnReceived";
            colAnReceived.ReadOnly = true;
            colAnReceived.Width = 90;
            // 
            // colAnSold
            // 
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAnSold.DefaultCellStyle = dataGridViewCellStyle14;
            colAnSold.HeaderText = "Продано (Р)";
            colAnSold.MinimumWidth = 10;
            colAnSold.Name = "colAnSold";
            colAnSold.ReadOnly = true;
            colAnSold.Width = 90;
            // 
            // colAnClosing
            // 
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            colAnClosing.DefaultCellStyle = dataGridViewCellStyle15;
            colAnClosing.HeaderText = "Остаток на конец (Зк)";
            colAnClosing.MinimumWidth = 10;
            colAnClosing.Name = "colAnClosing";
            colAnClosing.ReadOnly = true;
            colAnClosing.Width = 105;
            // 
            // colAnAverage
            // 
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle16.Format = "N1";
            colAnAverage.DefaultCellStyle = dataGridViewCellStyle16;
            colAnAverage.HeaderText = "Средний запас (Зср)";
            colAnAverage.MinimumWidth = 10;
            colAnAverage.Name = "colAnAverage";
            colAnAverage.ReadOnly = true;
            colAnAverage.Width = 95;
            // 
            // colAnTurnover
            // 
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle17.Format = "N2";
            colAnTurnover.DefaultCellStyle = dataGridViewCellStyle17;
            colAnTurnover.HeaderText = "Оборачи-ваемость (Коб)";
            colAnTurnover.MinimumWidth = 10;
            colAnTurnover.Name = "colAnTurnover";
            colAnTurnover.ReadOnly = true;
            colAnTurnover.Width = 200;
            // 
            // colAnValue
            // 
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle18.Format = "N2";
            colAnValue.DefaultCellStyle = dataGridViewCellStyle18;
            colAnValue.HeaderText = "Стоимость остатка, руб.";
            colAnValue.MinimumWidth = 10;
            colAnValue.Name = "colAnValue";
            colAnValue.ReadOnly = true;
            colAnValue.Width = 115;
            // 
            // panelAnalysisBottom
            // 
            panelAnalysisBottom.Controls.Add(lblTotals);
            panelAnalysisBottom.Dock = DockStyle.Bottom;
            panelAnalysisBottom.Location = new Point(6, 1113);
            panelAnalysisBottom.Margin = new Padding(6);
            panelAnalysisBottom.Name = "panelAnalysisBottom";
            panelAnalysisBottom.Size = new Size(2525, 128);
            panelAnalysisBottom.TabIndex = 2;
            // 
            // lblTotals
            // 
            lblTotals.AutoSize = true;
            lblTotals.Location = new Point(15, 21);
            lblTotals.Margin = new Padding(6, 0, 6, 0);
            lblTotals.Name = "lblTotals";
            lblTotals.Size = new Size(79, 32);
            lblTotals.TabIndex = 0;
            lblTotals.Text = "Итоги";
            // 
            // panelAnalysisTop
            // 
            panelAnalysisTop.Controls.Add(lblFrom);
            panelAnalysisTop.Controls.Add(dtpFrom);
            panelAnalysisTop.Controls.Add(lblTo);
            panelAnalysisTop.Controls.Add(dtpTo);
            panelAnalysisTop.Controls.Add(btnCalculate);
            panelAnalysisTop.Controls.Add(chkDeficitOnly);
            panelAnalysisTop.Controls.Add(btnSaveReport);
            panelAnalysisTop.Dock = DockStyle.Top;
            panelAnalysisTop.Location = new Point(6, 6);
            panelAnalysisTop.Margin = new Padding(6);
            panelAnalysisTop.Name = "panelAnalysisTop";
            panelAnalysisTop.Size = new Size(2525, 98);
            panelAnalysisTop.TabIndex = 0;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(15, 34);
            lblFrom.Margin = new Padding(6, 0, 6, 0);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(117, 32);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Период с";
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(134, 26);
            dtpFrom.Margin = new Padding(6);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(219, 39);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(375, 34);
            lblTo.Margin = new Padding(6, 0, 6, 0);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(42, 32);
            lblTo.TabIndex = 2;
            lblTo.Text = "по";
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(427, 26);
            dtpTo.Margin = new Padding(6);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(219, 39);
            dtpTo.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(678, 21);
            btnCalculate.Margin = new Padding(6);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(204, 58);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // chkDeficitOnly
            // 
            chkDeficitOnly.AutoSize = true;
            chkDeficitOnly.Location = new Point(910, 32);
            chkDeficitOnly.Margin = new Padding(6);
            chkDeficitOnly.Name = "chkDeficitOnly";
            chkDeficitOnly.Size = new Size(225, 36);
            chkDeficitOnly.TabIndex = 5;
            chkDeficitOnly.Text = "Только дефицит";
            chkDeficitOnly.UseVisualStyleBackColor = true;
            chkDeficitOnly.CheckedChanged += chkDeficitOnly_CheckedChanged;
            // 
            // btnSaveReport
            // 
            btnSaveReport.Location = new Point(1170, 21);
            btnSaveReport.Margin = new Padding(6);
            btnSaveReport.Name = "btnSaveReport";
            btnSaveReport.Size = new Size(279, 58);
            btnSaveReport.TabIndex = 6;
            btnSaveReport.Text = "Сохранить отчет...";
            btnSaveReport.UseVisualStyleBackColor = true;
            btnSaveReport.Click += SaveReport_Click;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2553, 1387);
            Controls.Add(tabControl);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(6);
            MinimumSize = new Size(1649, 986);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет товародвижения — магазин «Копеечка»";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            tabControl.ResumeLayout(false);
            tabProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridProducts).EndInit();
            panelProductsTop.ResumeLayout(false);
            panelProductsTop.PerformLayout();
            tabReceipts.ResumeLayout(false);
            tabSales.ResumeLayout(false);
            tabAnalysis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridAnalysis).EndInit();
            panelAnalysisBottom.ResumeLayout(false);
            panelAnalysisBottom.PerformLayout();
            panelAnalysisTop.ResumeLayout(false);
            panelAnalysisTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuCreate;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuDelete;
        private ToolStripSeparator mnuSeparator1;
        private ToolStripMenuItem mnuSaveReport;
        private ToolStripSeparator mnuSeparator2;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatusPath;
        private ToolStripStatusLabel lblStatusCount;
        private ToolStripStatusLabel lblStatusModified;
        private TabControl tabControl;
        private TabPage tabProducts;
        private DataGridView gridProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colProductPrice;
        private DataGridViewTextBoxColumn colProductInitial;
        private DataGridViewTextBoxColumn colProductMin;
        private DataGridViewTextBoxColumn colProductStock;
        private Panel panelProductsTop;
        private Label lblSearchField;
        private ComboBox cmbSearchField;
        private TextBox txtSearch;
        private Button btnResetSearch;
        private Label lblSort;
        private ComboBox cmbSort;
        private Button btnAddProduct;
        private Button btnEditProduct;
        private Button btnDeleteProduct;
        private TabPage tabReceipts;
        private OperationsView receiptsView;
        private TabPage tabSales;
        private OperationsView salesView;
        private TabPage tabAnalysis;
        private DataGridView gridAnalysis;
        private DataGridViewTextBoxColumn colAnName;
        private DataGridViewTextBoxColumn colAnOpening;
        private DataGridViewTextBoxColumn colAnReceived;
        private DataGridViewTextBoxColumn colAnSold;
        private DataGridViewTextBoxColumn colAnClosing;
        private DataGridViewTextBoxColumn colAnAverage;
        private DataGridViewTextBoxColumn colAnTurnover;
        private DataGridViewTextBoxColumn colAnValue;
        private Panel panelAnalysisTop;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnCalculate;
        private CheckBox chkDeficitOnly;
        private Button btnSaveReport;
        private Panel panelAnalysisBottom;
        private Label lblTotals;
        private ErrorProvider errorProvider;
    }
}
