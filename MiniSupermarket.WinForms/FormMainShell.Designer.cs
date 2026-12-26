namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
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
            panelSidebar = new Panel();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            lblLogo = new Label();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 681);
            panelSidebar.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.BackColor = Color.FromArgb(18, 23, 38);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(230, 60);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "  🛒 MiniMart POS";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPOS
            // 
            ConfigureNavButton(btnPOS, "btnPOS", "  🛒  Bán hàng (POS)", 1, btnPOS_Click);
            // 
            // btnCategory
            // 
            ConfigureNavButton(btnCategory, "btnCategory", "  📂  Quản lý Danh mục", 2, btnCategory_Click);
            // 
            // btnProduct
            // 
            ConfigureNavButton(btnProduct, "btnProduct", "  📦  Quản lý Sản phẩm", 3, btnProduct_Click);
            // 
            // btnCustomer
            // 
            ConfigureNavButton(btnCustomer, "btnCustomer", "  👥  Quản lý Khách hàng", 4, btnCustomer_Click);
            // 
            // btnReports
            // 
            ConfigureNavButton(btnReports, "btnReports", "  📊  Báo cáo Doanh thu", 5, btnReports_Click);
            // 
            // btnUserManage
            // 
            ConfigureNavButton(btnUserManage, "btnUserManage", "  🛡  Quản trị Tài khoản", 6, btnUserManage_Click);
            // 
            // panelUserFooter
            // 
            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Location = new Point(0, 621);
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 10, 12, 10);
            panelUserFooter.Size = new Size(230, 60);
            panelUserFooter.TabIndex = 7;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(185, 45, 58);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(12, 10);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(206, 40);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "🚪  Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelTopHeader
            // 
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Location = new Point(230, 0);
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Padding = new Padding(20, 0, 20, 0);
            panelTopHeader.Size = new Size(1034, 60);
            panelTopHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.AutoEllipsis = true;
            lblTitle.UseMnemonic = false;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(580, 60);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = false;
            lblUserInfo.AutoEllipsis = true;
            lblUserInfo.UseMnemonic = false;
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(65, 75, 95);
            lblUserInfo.Location = new Point(604, 0);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(410, 60);
            lblUserInfo.TabIndex = 1;
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panelMainContent
            // 
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(230, 60);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(8);
            panelMainContent.Size = new Size(1034, 621);
            panelMainContent.TabIndex = 2;
            // 
            // FormMainShell
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(1100, 650);
            Name = "FormMainShell";
            Size = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Load += FormMainShell_Load;
            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureNavButton(Button btn, string name, string text, int tabIndex, EventHandler onClick)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 46, 74);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Height = 46;
            btn.Name = name;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
            btn.Click += onClick;
        }

        #endregion

        private Panel panelSidebar = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;
        private Label lblLogo = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Panel panelMainContent = null!;
    }
}
