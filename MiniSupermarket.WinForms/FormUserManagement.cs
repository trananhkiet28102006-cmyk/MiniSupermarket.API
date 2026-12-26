using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormUserManagement : Form
{
    private int? _selectedUserId;

    public FormUserManagement()
    {
        InitializeComponent();
        cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
        cboRole.SelectedIndex = 1;
        SetupGridColumns();
        BackColor = UiTheme.PageBg;
        UiTheme.StyleGrid(dgvUsers);
        UiTheme.StyleButton(btnAddUser, UiTheme.Success, UiTheme.SuccessHover);
        UiTheme.StyleButton(btnResetPassword, UiTheme.Primary, UiTheme.PrimaryHover);
        UiTheme.StyleButton(btnToggleLock, UiTheme.Danger, UiTheme.DangerHover);
        UiTheme.StyleButton(btnRefresh, UiTheme.Secondary, UiTheme.SecondaryHover);
    }

    private void SetupGridColumns()
    {
        dgvUsers.AutoGenerateColumns = false;
        dgvUsers.Columns.Clear();
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", FillWeight = 10 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", DataPropertyName = "Username", HeaderText = "Username", FillWeight = 20 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "FullName", DataPropertyName = "FullName", HeaderText = "Họ và tên", FillWeight = 26 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "Role", HeaderText = "Vai trò", FillWeight = 16 });
        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", DataPropertyName = "Address", HeaderText = "Địa chỉ", FillWeight = 34 });
        dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn { Name = "IsActive", DataPropertyName = "IsActive", HeaderText = "Hoạt động", FillWeight = 14 });
    }

    private async void FormUserManagement_Load(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            Close();
            return;
        }
        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
            dgvUsers.DataSource = users;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            var row = dgvUsers.Rows[e.RowIndex];
            _selectedUserId = Convert.ToInt32(row.Cells["Id"].Value);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
            var role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
            if (cboRole.Items.Contains(role)) cboRole.SelectedItem = role;
        }
    }

    private async void btnAddUser_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newUser = new
        {
            Username = txtUsername.Text.Trim(),
            Password = txtPassword.Text.Trim(),
            FullName = txtFullName.Text.Trim(),
            Role = cboRole.SelectedItem?.ToString() ?? "Cashier",
            Address = txtAddress.Text.Trim()
        };

        try
        {
            using var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                ClearInputs();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Tạo tài khoản thất bại: " + err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnResetPassword_Click(object? sender, EventArgs e)
    {
        if (_selectedUserId is null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản trong bảng trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newPass = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
        if (MessageBox.Show($"Đặt lại mật khẩu cho tài khoản '{txtUsername.Text}' thành '{newPass}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            using var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId}/reset-password", new { NewPassword = newPass });
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show($"Đã đặt lại mật khẩu thành '{newPass}'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Clear();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnToggleLock_Click(object? sender, EventArgs e)
    {
        if (_selectedUserId is null)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản cần Khóa/Mở khóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var res = await ApiClientService.Client.PutAsync($"users/{_selectedUserId}/toggle-lock", null);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã cập nhật trạng thái hoạt động của tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Không thể thực hiện: " + err, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        ClearInputs();
        await LoadUsersAsync();
    }

    private void ClearInputs()
    {
        _selectedUserId = null;
        txtUsername.Clear();
        txtPassword.Clear();
        txtFullName.Clear();
        txtAddress.Clear();
        cboRole.SelectedIndex = 1;
    }
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}
