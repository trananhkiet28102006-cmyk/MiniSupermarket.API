
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        // Khởi tạo HttpClient tĩnh kết nối trực tiếp đến Web API
        // Đảm bảo số Port 7011 khớp với API đang chạy
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7011/api/")
        };

        public FormCustomerManagement()
        {
            InitializeComponent();

            // Chọn hạng thành viên mặc định là Chuẩn
            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        // Sự kiện Click của Label
        private void label1_Click(object sender, EventArgs e)
        {
        }

        // Sự kiện Form vừa bật lên:
        // Tự động tải danh sách khách hàng từ API
        private async void FormCustomerManagement_Load(
            object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách
        // khách hàng và đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                // Gửi request GET tới endpoint "customers"
                // Chuyển dữ liệu JSON thành List<CustomerDto>
                var customers = await _client
                    .GetFromJsonAsync<List<CustomerDto>>("customers");

                // Gán nguồn dữ liệu cho bảng hiển thị
                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối Server: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút TẢI LẠI DANH SÁCH (Refresh)
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Sự kiện khi click vào một dòng trên DataGridView
        // Đưa dữ liệu lên các ô nhập liệu để chuẩn bị Sửa/Xóa
        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvCustomers.Rows[e.RowIndex];

                txtCustomerId.Text = row.Cells["CustomerId"]
                    .Value?.ToString() ?? string.Empty;

                txtCustomerName.Text = row.Cells["CustomerName"]
                    .Value?.ToString() ?? string.Empty;

                txtPhoneNumber.Text = row.Cells["PhoneNumber"]
                    .Value?.ToString() ?? string.Empty;

                txtAddress.Text = row.Cells["Address"]
                    .Value?.ToString() ?? string.Empty;

                txtRewardPoints.Text = row.Cells["RewardPoints"]
                    .Value?.ToString() ?? "0";

                cboMembershipRank.Text = row.Cells["MembershipRank"]
                    .Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE):
        // Gửi dữ liệu POST lên Web API
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            // Chuyển điểm tích lũy từ chuỗi sang số nguyên
            int.TryParse(txtRewardPoints.Text, out int points);

            // Tạo đối tượng chứa thông tin khách hàng mới
            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),

                PhoneNumber = txtPhoneNumber.Text.Trim(),

                Address = txtAddress.Text.Trim(),

                RewardPoints = points,

                MembershipRank =
                    string.IsNullOrWhiteSpace(cboMembershipRank.Text)
                    ? "Chuẩn"
                    : cboMembershipRank.Text
            };

            try
            {
                // Gửi request POST kèm đối tượng dạng JSON
                var response = await _client
                    .PostAsJsonAsync("customers", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Thêm khách hàng mới thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Tải lại danh sách khách hàng mới
                    await LoadCustomersAsync();

                    // Xóa sạch các ô nhập liệu
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm mới thất bại! Kiểm tra lại thông tin hoặc số điện thoại bị trùng.",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // Nút CẬP NHẬT (UPDATE):
        // Gửi dữ liệu PUT lên Web API theo ID
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn khách hàng cần sửa chưa
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần sửa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Lấy mã khách hàng cần cập nhật
            int id = int.Parse(txtCustomerId.Text);

            // Chuyển điểm tích lũy sang số nguyên
            int.TryParse(txtRewardPoints.Text, out int points);

            // Tạo đối tượng chứa thông tin cần cập nhật
            var updateCustomer = new
            {
                CustomerId = id,

                CustomerName = txtCustomerName.Text.Trim(),

                PhoneNumber = txtPhoneNumber.Text.Trim(),

                Address = txtAddress.Text.Trim(),

                RewardPoints = points,

                MembershipRank =
                    string.IsNullOrWhiteSpace(cboMembershipRank.Text)
                    ? "Chuẩn"
                    : cboMembershipRank.Text
            };

            try
            {
                // Gửi request PUT kèm ID trên đường dẫn URI
                var response = await _client
                    .PutAsJsonAsync($"customers/{id}", updateCustomer);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Tải lại danh sách sau khi cập nhật
                    await LoadCustomersAsync();

                    // Xóa trắng các ô nhập liệu
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Cập nhật thất bại!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // Nút XÓA (DELETE):
        // Gửi request DELETE lên Web API theo ID
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn khách hàng cần xóa chưa
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int id = int.Parse(txtCustomerId.Text);

            // Hiển thị hộp thoại xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa khách hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Chỉ thực hiện xóa khi người dùng chọn Yes
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Gửi request DELETE lên Web API
                    var response = await _client
                        .DeleteAsync($"customers/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Xóa khách hàng thành công!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Tải lại danh sách sau khi xóa
                        await LoadCustomersAsync();

                        // Xóa trắng các ô nhập liệu
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Xóa thất bại!",
                            "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH):
        // Tìm kiếm khách hàng theo Tên hoặc Số điện thoại
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            // Nếu ô tìm kiếm trống thì tải lại toàn bộ
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                // Mã hóa từ khóa để hỗ trợ tiếng Việt
                // Gọi API tìm kiếm theo Query String
                var result = await _client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={Uri.EscapeDataString(keyword)}");

                // Hiển thị kết quả tìm kiếm lên bảng
                dgvCustomers.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        // sau khi thao tác xong
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";

            // Đưa hạng thành viên về mặc định
            if (cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }
    }

    // Lớp DTO trung gian tại Client
    // Nhận dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        // Mã định danh khách hàng
        public int CustomerId { get; set; }

        // Họ và tên khách hàng
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại khách hàng
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng
        public string? Address { get; set; }

        // Điểm tích lũy thành viên
        public int RewardPoints { get; set; }

        // Hạng thẻ thành viên
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
