namespace MiniSupermarket.WinForms;

public partial class FormMainShell : Form
{
    private Form? _activeForm = null;
    public bool IsLoggingOut { get; private set; }

    public FormMainShell()
    {
        InitializeComponent();
        ApplyShellColors();
    }

    private void ApplyShellColors()
    {
        panelSidebar.BackColor = UiTheme.SidebarBg;
        lblLogo.BackColor = UiTheme.SidebarDarkBg;
        panelUserFooter.BackColor = UiTheme.SidebarDarkBg;
        panelMainContent.BackColor = UiTheme.PageBg;
        lblTitle.ForeColor = UiTheme.TextPrimary;
        lblUserInfo.ForeColor = UiTheme.TextSecondary;
        UiTheme.StyleButton(btnLogout, UiTheme.Danger, UiTheme.DangerHover);

        foreach (Control ctrl in panelSidebar.Controls)
        {
            if (ctrl is Button btn && btn != btnLogout)
            {
                btn.BackColor = UiTheme.SidebarBg;
                btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
            }
        }
    }

    private void FormMainShell_Load(object sender, EventArgs e)
    {
        var displayName = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
            ? SessionManager.CurrentUsername
            : $"{SessionManager.CurrentFullName} ({SessionManager.CurrentUsername})";

        lblUserInfo.Text = $"Nhân viên: {displayName}  |  Vai trò: [{SessionManager.CurrentRole}]";

        ApplyRolePermissions(SessionManager.CurrentRole);
        OpenDefaultScreenByRole(SessionManager.CurrentRole);
    }

    private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
    {
        if (_activeForm != null)
        {
            _activeForm.Close();
            _activeForm.Dispose();
        }

        HighlightActiveButton(senderButton);
        _activeForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        panelMainContent.Controls.Clear();
        panelMainContent.Controls.Add(childForm);
        panelMainContent.Tag = childForm;

        lblTitle.Text = screenTitle;
        childForm.BringToFront();
        childForm.Show();
    }

    private void HighlightActiveButton(Button activeButton)
    {
        foreach (Control ctrl in panelSidebar.Controls)
        {
            if (ctrl is Button btn && btn != btnLogout)
            {
                btn.BackColor = UiTheme.SidebarBg;
                btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }
        }
        activeButton.BackColor = UiTheme.Primary;
        activeButton.FlatAppearance.MouseOverBackColor = UiTheme.PrimaryHover;
        activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }

    private void ApplyRolePermissions(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                btnPOS.Visible = true;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                btnCustomer.Visible = true;
                btnReports.Visible = true;
                btnUserManage.Visible = true;
                break;

            case "CASHIER":
                btnPOS.Visible = true;
                btnCustomer.Visible = true;
                btnCategory.Visible = false;
                btnProduct.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                break;

            case "WAREHOUSE":
                btnPOS.Visible = false;
                btnCustomer.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                break;

            default:
                MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                break;
        }
    }

    private void OpenDefaultScreenByRole(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                break;
            case "WAREHOUSE":
                OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                break;
            case "CASHIER":
                OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                break;
        }
    }

    // 1. Quản lý Danh mục (Admin & Warehouse)
    private void btnCategory_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
        {
            MessageBox.Show("Bạn không có quyền truy cập quản lý danh mục!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
    }

    // 2. Bán hàng POS (Admin & Cashier)
    private void btnPOS_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole is not ("Admin" or "Cashier"))
        {
            MessageBox.Show("Bạn không có quyền truy cập quầy bán hàng POS!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
    }

    // 3. Quản lý sản phẩm (Admin và Warehouse).
    private void btnProduct_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
        {
            MessageBox.Show("Bạn không có quyền truy cập kho sản phẩm!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
    }

    // 4. Quản lý Khách hàng (Admin & Cashier)
    private void btnCustomer_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole is not ("Admin" or "Cashier"))
        {
            MessageBox.Show("Bạn không có quyền truy cập quản lý khách hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
    }

    // 5. Báo cáo Doanh thu (Chỉ Admin - Phân quyền hai lớp Defense-in-Depth)
    private void btnReports_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
    }

    // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
    private void btnUserManage_Click(object sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            MessageBox.Show("Bạn không có quyền quản trị tài khoản hệ thống!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }
            SessionManager.SignOut();
            IsLoggingOut = true;
            Close();
        }
    }
}
