namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTopFilter = new Panel();
            lblSearchBarcode = new Label();
            txtSearchBarcode = new TextBox();
            lblFilterCat = new Label();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            tableBody = new TableLayoutPanel();
            dgvProducts = new DataGridView();
            panelDetail = new Panel();
            lblDetailHeader = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            panelTopFilter.SuspendLayout();
            tableBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();
            // 
            // panelTopFilter
            // 
            panelTopFilter.BackColor = Color.White;
            panelTopFilter.Controls.Add(btnLoad);
            panelTopFilter.Controls.Add(btnSearch);
            panelTopFilter.Controls.Add(cboFilterCategory);
            panelTopFilter.Controls.Add(lblFilterCat);
            panelTopFilter.Controls.Add(txtSearchBarcode);
            panelTopFilter.Controls.Add(lblSearchBarcode);
            panelTopFilter.Dock = DockStyle.Top;
            panelTopFilter.Height = 54;
            panelTopFilter.Location = new Point(0, 0);
            panelTopFilter.Name = "panelTopFilter";
            panelTopFilter.TabIndex = 0;
            // 
            // lblSearchBarcode
            // 
            lblSearchBarcode.AutoSize = true;
            lblSearchBarcode.Location = new Point(16, 18);
            lblSearchBarcode.Name = "lblSearchBarcode";
            lblSearchBarcode.Text = "Mã vạch / Tên SP:";
            // 
            // txtSearchBarcode
            // 
            txtSearchBarcode.Location = new Point(128, 14);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.PlaceholderText = "Nhập mã vạch hoặc tên sản phẩm...";
            txtSearchBarcode.Size = new Size(230, 23);
            txtSearchBarcode.TabIndex = 0;
            // 
            // lblFilterCat
            // 
            lblFilterCat.AutoSize = true;
            lblFilterCat.Location = new Point(374, 18);
            lblFilterCat.Name = "lblFilterCat";
            lblFilterCat.Text = "Nhóm hàng:";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(455, 14);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(210, 23);
            cboFilterCategory.TabIndex = 1;
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(678, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 28);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(776, 12);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 28);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // tableBody
            // 
            tableBody.ColumnCount = 2;
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tableBody.Controls.Add(dgvProducts, 0, 0);
            tableBody.Controls.Add(panelDetail, 1, 0);
            tableBody.Dock = DockStyle.Fill;
            tableBody.Location = new Point(0, 54);
            tableBody.Name = "tableBody";
            tableBody.Padding = new Padding(8);
            tableBody.RowCount = 1;
            tableBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableBody.Size = new Size(1018, 551);
            tableBody.TabIndex = 1;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeight = 34;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Margin = new Padding(4, 4, 8, 4);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.TabIndex = 0;
            dgvProducts.CellClick += dgvProducts_CellClick;
            // 
            // panelDetail
            // 
            panelDetail.BackColor = Color.White;
            panelDetail.Controls.Add(btnDelete);
            panelDetail.Controls.Add(btnUpdate);
            panelDetail.Controls.Add(btnAdd);
            panelDetail.Controls.Add(nudStock);
            panelDetail.Controls.Add(lblStock);
            panelDetail.Controls.Add(nudPrice);
            panelDetail.Controls.Add(lblPrice);
            panelDetail.Controls.Add(cboCategory);
            panelDetail.Controls.Add(lblCategory);
            panelDetail.Controls.Add(txtProductName);
            panelDetail.Controls.Add(lblProductName);
            panelDetail.Controls.Add(txtBarcode);
            panelDetail.Controls.Add(lblBarcode);
            panelDetail.Controls.Add(txtId);
            panelDetail.Controls.Add(lblId);
            panelDetail.Controls.Add(lblDetailHeader);
            panelDetail.Size = new Size(312, 527);
            panelDetail.Dock = DockStyle.Fill;
            panelDetail.Margin = new Padding(4);
            panelDetail.Name = "panelDetail";
            panelDetail.Padding = new Padding(16);
            panelDetail.TabIndex = 1;
            // 
            // lblDetailHeader
            // 
            lblDetailHeader.AutoSize = true;
            lblDetailHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblDetailHeader.Location = new Point(16, 14);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Text = "CHI TIẾT SẢN PHẨM";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(16, 48);
            lblId.Name = "lblId";
            lblId.Text = "Mã sản phẩm:";
            // 
            // txtId
            // 
            txtId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtId.Location = new Point(16, 68);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(280, 23);
            txtId.TabIndex = 0;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(16, 100);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Text = "Mã vạch (Barcode):";
            // 
            // txtBarcode
            // 
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.Location = new Point(16, 120);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(280, 23);
            txtBarcode.TabIndex = 1;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(16, 152);
            lblProductName.Name = "lblProductName";
            lblProductName.Text = "Tên sản phẩm:";
            // 
            // txtProductName
            // 
            txtProductName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.Location = new Point(16, 172);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(280, 23);
            txtProductName.TabIndex = 2;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(16, 204);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Nhóm hàng:";
            // 
            // cboCategory
            // 
            cboCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(16, 224);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(280, 23);
            cboCategory.TabIndex = 3;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(16, 256);
            lblPrice.Name = "lblPrice";
            lblPrice.Text = "Đơn giá bán (VNĐ):";
            // 
            // nudPrice
            // 
            nudPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudPrice.Increment = 1000M;
            nudPrice.Location = new Point(16, 276);
            nudPrice.Maximum = 100000000M;
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(280, 23);
            nudPrice.TabIndex = 4;
            nudPrice.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(16, 308);
            lblStock.Name = "lblStock";
            lblStock.Text = "Số lượng tồn kho:";
            // 
            // nudStock
            // 
            nudStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nudStock.Location = new Point(16, 328);
            nudStock.Maximum = 1000000M;
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(280, 23);
            nudStock.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(22, 135, 84);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(16, 375);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(88, 34);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(41, 100, 180);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(112, 375);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(88, 34);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(200, 45, 58);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(208, 375);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(88, 34);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // FormProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1018, 605);
            Controls.Add(tableBody);
            Controls.Add(panelTopFilter);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            Load += FormProductManagement_Load;
            panelTopFilter.ResumeLayout(false);
            panelTopFilter.PerformLayout();
            tableBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelDetail.ResumeLayout(false);
            panelDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopFilter = null!;
        private Label lblSearchBarcode = null!;
        private TextBox txtSearchBarcode = null!;
        private Label lblFilterCat = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private TableLayoutPanel tableBody = null!;
        private DataGridView dgvProducts = null!;
        private Panel panelDetail = null!;
        private Label lblDetailHeader = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
    }
}
