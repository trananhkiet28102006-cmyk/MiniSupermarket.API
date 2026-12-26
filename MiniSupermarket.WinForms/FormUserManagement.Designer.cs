namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            tableBody = new TableLayoutPanel();
            dgvUsers = new DataGridView();
            panelForm = new Panel();
            lblHeader = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnRefresh = new Button();
            tableBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // tableBody
            // 
            tableBody.ColumnCount = 2;
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            tableBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tableBody.Controls.Add(dgvUsers, 0, 0);
            tableBody.Controls.Add(panelForm, 1, 0);
            tableBody.Dock = DockStyle.Fill;
            tableBody.Location = new Point(0, 0);
            tableBody.Name = "tableBody";
            tableBody.Padding = new Padding(8);
            tableBody.RowCount = 1;
            tableBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableBody.Size = new Size(1018, 605);
            tableBody.TabIndex = 0;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.ColumnHeadersHeight = 34;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Margin = new Padding(4, 4, 8, 4);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.TabIndex = 0;
            dgvUsers.CellClick += dgvUsers_CellClick;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(btnRefresh);
            panelForm.Controls.Add(btnToggleLock);
            panelForm.Controls.Add(btnResetPassword);
            panelForm.Controls.Add(btnAddUser);
            panelForm.Controls.Add(txtAddress);
            panelForm.Controls.Add(lblAddress);
            panelForm.Controls.Add(cboRole);
            panelForm.Controls.Add(lblRole);
            panelForm.Controls.Add(txtPassword);
            panelForm.Controls.Add(lblPassword);
            panelForm.Controls.Add(txtFullName);
            panelForm.Controls.Add(lblFullName);
            panelForm.Controls.Add(txtUsername);
            panelForm.Controls.Add(lblUsername);
            panelForm.Controls.Add(lblHeader);
            panelForm.Size = new Size(322, 581);
            panelForm.Dock = DockStyle.Fill;
            panelForm.Margin = new Padding(4);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(16);
            panelForm.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblHeader.Location = new Point(16, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "THÔNG TIN TÀI KHOẢN";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(16, 54);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập (Username):";
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(16, 74);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "VD: cashier07, ware06...";
            txtUsername.Size = new Size(290, 23);
            txtUsername.TabIndex = 0;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(16, 108);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Họ và tên nhân viên:";
            // 
            // txtFullName
            // 
            txtFullName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFullName.Location = new Point(16, 128);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Nhập họ tên nhân viên...";
            txtFullName.Size = new Size(290, 23);
            txtFullName.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 162);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu (tạo mới / đặt lại):";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(16, 182);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Mặc định reset: 123456";
            txtPassword.Size = new Size(290, 23);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(16, 216);
            lblRole.Name = "lblRole";
            lblRole.Text = "Vai trò phân quyền (Role):";
            // 
            // cboRole
            // 
            cboRole.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(16, 236);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(290, 23);
            cboRole.TabIndex = 3;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(16, 270);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Địa chỉ (Phường, TP. Hồ Chí Minh):";
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(16, 290);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "VD: 20 Tăng Nhơn Phú, Phường Phước Long, TP.HCM";
            txtAddress.Size = new Size(290, 23);
            txtAddress.TabIndex = 4;
            // 
            // btnAddUser
            // 
            btnAddUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnAddUser.BackColor = Color.FromArgb(22, 135, 84);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(16, 336);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(290, 36);
            btnAddUser.TabIndex = 5;
            btnAddUser.Text = "+ Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnResetPassword.BackColor = Color.FromArgb(41, 100, 180);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(16, 382);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(290, 36);
            btnResetPassword.TabIndex = 6;
            btnResetPassword.Text = "Đặt lại mật khẩu (Reset Password)";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // btnToggleLock
            // 
            btnToggleLock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnToggleLock.BackColor = Color.FromArgb(200, 45, 58);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(16, 428);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(290, 36);
            btnToggleLock.TabIndex = 7;
            btnToggleLock.Text = "Khóa / Mở khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRefresh.Location = new Point(16, 474);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(290, 34);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Tải lại danh sách";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // FormUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1018, 605);
            Controls.Add(tableBody);
            Name = "FormUserManagement";
            Text = "Quản lý Tài khoản & Phân quyền";
            Load += FormUserManagement_Load;
            tableBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableBody = null!;
        private DataGridView dgvUsers = null!;
        private Panel panelForm = null!;
        private Label lblHeader = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnRefresh = null!;
    }
}
