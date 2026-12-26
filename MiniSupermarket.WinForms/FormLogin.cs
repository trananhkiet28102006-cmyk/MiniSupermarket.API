using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static HttpClient _client => SessionManager.Client;

        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            BackColor = UiTheme.PageBg;
            lblTitle.ForeColor = UiTheme.SidebarBg;
            lblUser.ForeColor = UiTheme.TextSecondary;
            lblPass.ForeColor = UiTheme.TextSecondary;
            UiTheme.StyleButton(btnLogin, UiTheme.Primary, UiTheme.PrimaryHover);
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var loginData = new { Username = username, Password = password };
                btnLogin.Enabled = false;
                using var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (IsDisposed) return;
                btnLogin.Enabled = true;

                var jsonString = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(jsonString);
                    var root = doc.RootElement;
                    var token = root.GetProperty("token").GetString() ?? string.Empty;
                    var role = root.GetProperty("role").GetString() ?? string.Empty;
                    var uname = root.TryGetProperty("username", out var uProp) ? (uProp.GetString() ?? username) : username;
                    var fullName = root.TryGetProperty("fullName", out var fProp) ? (fProp.GetString() ?? "") : "";

                    SessionManager.SignIn(token, role, uname, fullName);

                    using var shell = new FormMainShell();
                    Hide();
                    shell.ShowDialog();

                    if (shell.IsLoggingOut)
                    {
                        txtPass.Clear();
                        Show();
                        txtUser.Focus();
                        txtUser.SelectAll();
                    }
                    else
                    {
                        Close();
                    }
                }
                else
                {
                    string errorMsg = "Sai tài khoản hoặc mật khẩu!";
                    try
                    {
                        using var errDoc = JsonDocument.Parse(jsonString);
                        if (errDoc.RootElement.TryGetProperty("message", out var mProp))
                            errorMsg = mProp.GetString() ?? errorMsg;
                    }
                    catch { }

                    MessageBox.Show(errorMsg, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                btnLogin.Enabled = true;
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
