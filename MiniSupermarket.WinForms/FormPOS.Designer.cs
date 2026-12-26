namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            tableRoot = new TableLayoutPanel();
            panelLeft = new Panel();
            dgvCart = new DataGridView();
            panelBarcodeBar = new Panel();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            btnFindProduct = new Button();
            lblBarcode = new Label();
            panelRight = new Panel();
            tablePayment = new TableLayoutPanel();
            lblPaymentHeader = new Label();
            lblPhoneTitle = new Label();
            tableCustomerPhone = new TableLayoutPanel();
            txtCustomerPhone = new TextBox();
            btnCheckCustomer = new Button();
            lblCustomerName = new Label();
            lblTotalTitle = new Label();
            lblTotalAmount = new Label();
            lblCashTitle = new Label();
            txtCashReceived = new TextBox();
            lblChangeTitle = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            tableRoot.SuspendLayout();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelBarcodeBar.SuspendLayout();
            panelRight.SuspendLayout();
            tablePayment.SuspendLayout();
            tableCustomerPhone.SuspendLayout();
            SuspendLayout();
            // 
            // tableRoot
            // 
            tableRoot.ColumnCount = 2;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableRoot.Controls.Add(panelLeft, 0, 0);
            tableRoot.Controls.Add(panelRight, 1, 0);
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Margin = new Padding(3, 4, 3, 4);
            tableRoot.Name = "tableRoot";
            tableRoot.Padding = new Padding(9, 11, 9, 11);
            tableRoot.RowCount = 1;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRoot.Size = new Size(1163, 807);
            tableRoot.TabIndex = 0;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelBarcodeBar);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(14, 16);
            panelLeft.Margin = new Padding(5, 5, 9, 5);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(16, 19, 16, 19);
            panelLeft.Size = new Size(730, 775);
            panelLeft.TabIndex = 0;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeight = 36;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(16, 80);
            dgvCart.Margin = new Padding(3, 4, 3, 4);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(698, 676);
            dgvCart.TabIndex = 1;
            // 
            // panelBarcodeBar
            // 
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(btnAddBarcode);
            panelBarcodeBar.Controls.Add(btnFindProduct);
            panelBarcodeBar.Controls.Add(lblBarcode);
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Location = new Point(16, 19);
            panelBarcodeBar.Margin = new Padding(3, 4, 3, 4);
            panelBarcodeBar.Name = "panelBarcodeBar";
            panelBarcodeBar.Padding = new Padding(0, 8, 0, 13);
            panelBarcodeBar.Size = new Size(698, 61);
            panelBarcodeBar.TabIndex = 0;
            // 
            // txtBarcode
            // 
            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Location = new Point(90, 8);
            txtBarcode.Margin = new Padding(3, 4, 3, 4);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Quét hoặc nhập mã vạch";
            txtBarcode.Size = new Size(373, 32);
            txtBarcode.TabIndex = 1;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            // 
            // btnAddBarcode
            // 
            btnAddBarcode.AutoSize = true;
            btnAddBarcode.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnAddBarcode.BackColor = Color.FromArgb(41, 100, 180);
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.Dock = DockStyle.Right;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.Location = new Point(463, 8);
            btnAddBarcode.Margin = new Padding(9, 0, 0, 0);
            btnAddBarcode.Name = "btnAddBarcode";
            btnAddBarcode.Padding = new Padding(8, 0, 8, 0);
            btnAddBarcode.Size = new Size(94, 40);
            btnAddBarcode.TabIndex = 2;
            btnAddBarcode.Text = "+ Thêm";
            btnAddBarcode.UseVisualStyleBackColor = false;
            btnAddBarcode.Click += btnAddBarcode_Click;
            // 
            // btnFindProduct
            // 
            btnFindProduct.AutoSize = true;
            btnFindProduct.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnFindProduct.Dock = DockStyle.Right;
            btnFindProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFindProduct.Location = new Point(557, 8);
            btnFindProduct.Name = "btnFindProduct";
            btnFindProduct.Padding = new Padding(8, 0, 8, 0);
            btnFindProduct.Size = new Size(141, 40);
            btnFindProduct.TabIndex = 3;
            btnFindProduct.Text = "Tìm hàng (F2)";
            // 
            // lblBarcode
            // 
            lblBarcode.Dock = DockStyle.Left;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Location = new Point(0, 8);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(90, 40);
            lblBarcode.TabIndex = 0;
            lblBarcode.Text = "Mã vạch:";
            lblBarcode.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            panelRight.AutoScroll = true;
            panelRight.AutoScrollMargin = new Size(0, 24);
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(tablePayment);
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(758, 16);
            panelRight.Margin = new Padding(5);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(21, 24, 21, 24);
            panelRight.Size = new Size(391, 775);
            panelRight.TabIndex = 1;
            // 
            // tablePayment
            // 
            tablePayment.AutoSize = true;
            tablePayment.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tablePayment.ColumnCount = 1;
            tablePayment.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tablePayment.Controls.Add(lblPaymentHeader, 0, 0);
            tablePayment.Controls.Add(lblPhoneTitle, 0, 1);
            tablePayment.Controls.Add(tableCustomerPhone, 0, 2);
            tablePayment.Controls.Add(lblCustomerName, 0, 3);
            tablePayment.Controls.Add(lblTotalTitle, 0, 4);
            tablePayment.Controls.Add(lblTotalAmount, 0, 5);
            tablePayment.Controls.Add(lblCashTitle, 0, 6);
            tablePayment.Controls.Add(txtCashReceived, 0, 7);
            tablePayment.Controls.Add(lblChangeTitle, 0, 8);
            tablePayment.Controls.Add(lblChange, 0, 9);
            tablePayment.Controls.Add(btnCheckout, 0, 10);
            tablePayment.Controls.Add(btnClearCart, 0, 11);
            tablePayment.Dock = DockStyle.Top;
            tablePayment.Location = new Point(21, 24);
            tablePayment.Margin = new Padding(0);
            tablePayment.Name = "tablePayment";
            tablePayment.RowCount = 12;
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.RowStyles.Add(new RowStyle());
            tablePayment.Size = new Size(349, 573);
            tablePayment.TabIndex = 0;
            // 
            // lblPaymentHeader
            // 
            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Dock = DockStyle.Fill;
            lblPaymentHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblPaymentHeader.Location = new Point(0, 0);
            lblPaymentHeader.Margin = new Padding(0, 0, 0, 16);
            lblPaymentHeader.Name = "lblPaymentHeader";
            lblPaymentHeader.Size = new Size(349, 28);
            lblPaymentHeader.TabIndex = 12;
            lblPaymentHeader.Text = "THÔNG TIN THANH TOÁN";
            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoSize = true;
            lblPhoneTitle.Dock = DockStyle.Fill;
            lblPhoneTitle.Font = new Font("Segoe UI", 9.5F);
            lblPhoneTitle.Location = new Point(0, 44);
            lblPhoneTitle.Margin = new Padding(0, 0, 0, 6);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(349, 21);
            lblPhoneTitle.TabIndex = 11;
            lblPhoneTitle.Text = "SĐT khách hàng thân thiết (tích điểm):";
            // 
            // tableCustomerPhone
            // 
            tableCustomerPhone.AutoSize = true;
            tableCustomerPhone.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableCustomerPhone.ColumnCount = 2;
            tableCustomerPhone.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableCustomerPhone.ColumnStyles.Add(new ColumnStyle());
            tableCustomerPhone.Controls.Add(txtCustomerPhone, 0, 0);
            tableCustomerPhone.Controls.Add(btnCheckCustomer, 1, 0);
            tableCustomerPhone.Dock = DockStyle.Top;
            tableCustomerPhone.Location = new Point(0, 71);
            tableCustomerPhone.Margin = new Padding(0, 0, 0, 8);
            tableCustomerPhone.Name = "tableCustomerPhone";
            tableCustomerPhone.RowCount = 1;
            tableCustomerPhone.RowStyles.Add(new RowStyle());
            tableCustomerPhone.Size = new Size(349, 37);
            tableCustomerPhone.TabIndex = 0;
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(0, 2);
            txtCustomerPhone.Margin = new Padding(0, 2, 0, 0);
            txtCustomerPhone.MaxLength = 10;
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            txtCustomerPhone.Size = new Size(250, 31);
            txtCustomerPhone.TabIndex = 0;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            // 
            // btnCheckCustomer
            // 
            btnCheckCustomer.AutoSize = true;
            btnCheckCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCheckCustomer.Dock = DockStyle.Fill;
            btnCheckCustomer.Location = new Point(258, 0);
            btnCheckCustomer.Margin = new Padding(8, 0, 0, 0);
            btnCheckCustomer.MinimumSize = new Size(91, 37);
            btnCheckCustomer.Name = "btnCheckCustomer";
            btnCheckCustomer.Size = new Size(91, 37);
            btnCheckCustomer.TabIndex = 1;
            btnCheckCustomer.Text = "Tra cứu";
            btnCheckCustomer.UseVisualStyleBackColor = true;
            btnCheckCustomer.Click += btnCheckCustomer_Click;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
            lblCustomerName.Location = new Point(0, 116);
            lblCustomerName.Margin = new Padding(0, 0, 0, 20);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(349, 21);
            lblCustomerName.TabIndex = 10;
            lblCustomerName.Text = "Khách hàng: Khách vãng lai";
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Dock = DockStyle.Fill;
            lblTotalTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(0, 157);
            lblTotalTitle.Margin = new Padding(0, 0, 0, 8);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(349, 23);
            lblTotalTitle.TabIndex = 9;
            lblTotalTitle.Text = "TỔNG TIỀN CẦN THANH TOÁN:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.BackColor = Color.FromArgb(240, 247, 255);
            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(200, 35, 51);
            lblTotalAmount.Location = new Point(0, 188);
            lblTotalAmount.Margin = new Padding(0, 0, 0, 20);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Padding = new Padding(8, 0, 8, 0);
            lblTotalAmount.Size = new Size(349, 72);
            lblTotalAmount.TabIndex = 8;
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCashTitle
            // 
            lblCashTitle.AutoSize = true;
            lblCashTitle.Dock = DockStyle.Fill;
            lblCashTitle.Font = new Font("Segoe UI", 9.5F);
            lblCashTitle.Location = new Point(0, 280);
            lblCashTitle.Margin = new Padding(0, 0, 0, 6);
            lblCashTitle.Name = "lblCashTitle";
            lblCashTitle.Size = new Size(349, 21);
            lblCashTitle.TabIndex = 7;
            lblCashTitle.Text = "Tiền khách đưa (VNĐ):";
            // 
            // txtCashReceived
            // 
            txtCashReceived.Dock = DockStyle.Fill;
            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Location = new Point(0, 307);
            txtCashReceived.Margin = new Padding(0, 0, 0, 20);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            txtCashReceived.Size = new Size(349, 34);
            txtCashReceived.TabIndex = 2;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            // 
            // lblChangeTitle
            // 
            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Dock = DockStyle.Fill;
            lblChangeTitle.Font = new Font("Segoe UI", 9.5F);
            lblChangeTitle.Location = new Point(0, 361);
            lblChangeTitle.Margin = new Padding(0, 0, 0, 6);
            lblChangeTitle.Name = "lblChangeTitle";
            lblChangeTitle.Size = new Size(349, 21);
            lblChangeTitle.TabIndex = 6;
            lblChangeTitle.Text = "Tiền thừa trả lại khách:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Dock = DockStyle.Fill;
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(22, 135, 84);
            lblChange.Location = new Point(0, 388);
            lblChange.Margin = new Padding(0, 0, 0, 24);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(349, 32);
            lblChange.TabIndex = 5;
            lblChange.Text = "0 đ";
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(22, 135, 84);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(0, 444);
            btnCheckout.Margin = new Padding(0, 0, 0, 12);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(349, 64);
            btnCheckout.TabIndex = 3;
            btnCheckout.Text = "✔  THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.FromArgb(200, 45, 58);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.Dock = DockStyle.Fill;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(0, 520);
            btnClearCart.Margin = new Padding(0);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(349, 53);
            btnClearCart.TabIndex = 4;
            btnClearCart.Text = "✖  HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;
            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1163, 807);
            Controls.Add(tableRoot);
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormPOS";
            Text = "Quầy bán hàng POS";
            KeyDown += FormPOS_KeyDown;
            tableRoot.ResumeLayout(false);
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            tablePayment.ResumeLayout(false);
            tablePayment.PerformLayout();
            tableCustomerPhone.ResumeLayout(false);
            tableCustomerPhone.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot = null!;
        private Panel panelLeft = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private Button btnFindProduct = null!;
        private DataGridView dgvCart = null!;
        private Panel panelRight = null!;
        private TableLayoutPanel tablePayment = null!;
        private TableLayoutPanel tableCustomerPhone = null!;
        private Label lblPaymentHeader = null!;
        private Label lblPhoneTitle = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnCheckCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashTitle = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeTitle = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}
