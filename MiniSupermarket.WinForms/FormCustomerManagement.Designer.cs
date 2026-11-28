namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.MidnightBlue;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 65);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\tQUẢN LÝ KHÁCH HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(25, 85);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(137, 25);
            lblCustomerId.TabIndex = 1;
            lblCustomerId.Text = "Mã khách hàng:";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(505, 85);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(93, 25);
            lblCustomerName.TabIndex = 2;
            lblCustomerName.Text = "Họ và tên:";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(180, 80);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(290, 31);
            txtCustomerId.TabIndex = 3;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(665, 80);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(310, 31);
            txtCustomerName.TabIndex = 4;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(25, 130);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(121, 25);
            lblPhoneNumber.TabIndex = 5;
            lblPhoneNumber.Text = "Số điện thoại:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(505, 130);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(69, 25);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Địa chỉ:";
            // 
            // lblRewardPoints
            // 
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(25, 175);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(119, 25);
            lblRewardPoints.TabIndex = 7;
            lblRewardPoints.Text = "Điểm tích lũy:";
            // 
            // lblMembershipRank
            // 
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(505, 175);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(146, 25);
            lblMembershipRank.TabIndex = 8;
            lblMembershipRank.Text = "Hạng thành viên:";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(180, 125);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(290, 31);
            txtPhoneNumber.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(665, 125);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(310, 31);
            txtAddress.TabIndex = 10;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(180, 170);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(290, 31);
            txtRewardPoints.TabIndex = 11;
            txtRewardPoints.Text = "0";
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "", "Bạc", "", "Vàng", "", "Bạch Kim" });
            cboMembershipRank.Location = new Point(665, 170);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(310, 33);
            cboMembershipRank.TabIndex = 12;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.RoyalBlue;
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(25, 230);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(215, 40);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Tải dữ liệu";
            btnLoad.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SeaGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(272, 230);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(215, 40);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DarkOrange;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(515, 230);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(215, 40);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(760, 230);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(215, 40);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // lblKeyword
            // 
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(25, 295);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(80, 25);
            lblKeyword.TabIndex = 17;
            lblKeyword.Text = "Từ khóa:";
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(125, 287);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "\tNhập tên hoặc số điện thoại...";
            txtKeyword.Size = new Size(670, 31);
            txtKeyword.TabIndex = 18;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(810, 287);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(165, 34);
            btnSearch.TabIndex = 19;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToOrderColumns = true;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(25, 345);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(950, 250);
            dgvCustomers.TabIndex = 20;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1228, 716);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblMembershipRank);
            Controls.Add(lblRewardPoints);
            Controls.Add(lblAddress);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerName);
            Controls.Add(lblCustomerId);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Margin = new Padding(4);
            MinimizeBox = false;
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCustomerId;
        private Label lblCustomerName;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private Label lblPhoneNumber;
        private Label lblAddress;
        private Label lblRewardPoints;
        private Label lblMembershipRank;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label lblKeyword;
        private TextBox txtKeyword;
        private Button btnSearch;
        private DataGridView dgvCustomers;
    }
}