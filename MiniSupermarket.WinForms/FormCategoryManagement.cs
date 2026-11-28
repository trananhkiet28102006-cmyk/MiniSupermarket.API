
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        // Khởi tạo HttpClient tĩnh kết nối trực tiếp đến Web API
        // Đảm bảo số Port 7011 khớp với API đang chạy
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7011/api/")
        };

        // Hàm khởi tạo Form
        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        // Sự kiện Click của Label đã được tạo trong Designer
        private void label1_Click(object sender, EventArgs e)
        {
        }

        // Sự kiện Form vừa bật lên:
        // Tự động tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách
        // và đổ dữ liệu lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                // Gửi request GET tới endpoint "categories"
                // Tự động chuyển đổi JSON thành List<CategoryDto>
                var categories = await _client
                    .GetFromJsonAsync<List<CategoryDto>>("categories");

                // Gán nguồn dữ liệu cho bảng hiển thị
                dgvCategories.DataSource = categories;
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

        // Nút TẢI LẠI DỮ LIỆU (Refresh)
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Sự kiện khi click vào một dòng trên DataGridView
        // Đưa dữ liệu lên các ô nhập liệu để chuẩn bị Sửa/Xóa
        private void dgvCategories_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra người dùng có chọn dòng dữ liệu hợp lệ không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

                // Hiển thị mã nhóm hàng
                txtId.Text = row.Cells["CategoryId"]
                    .Value?.ToString() ?? string.Empty;

                // Hiển thị tên nhóm hàng
                txtCategoryName.Text = row.Cells["CategoryName"]
                    .Value?.ToString() ?? string.Empty;

                // Hiển thị mô tả nhóm hàng
                txtDescription.Text = row.Cells["Description"]
                    .Value?.ToString() ?? string.Empty;
            }
        }

        // Nút THÊM MỚI (CREATE):
        // Gửi dữ liệu POST lên Web API
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            // Tạo đối tượng chứa thông tin nhóm hàng mới
            var newCat = new
            {
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text
            };

            // Gửi request POST kèm theo đối tượng dạng JSON
            var response = await _client
                .PostAsJsonAsync("categories", newCat);

            // Kiểm tra kết quả trả về từ API
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show(
                    "Thêm mới thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Tải lại danh sách mới
                await LoadDataAsync();

                // Xóa sạch các ô nhập liệu
                ClearInputs();
            }
            else
            {
                MessageBox.Show(
                    "Thêm mới thất bại!",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Nút CẬP NHẬT (UPDATE):
        // Gửi dữ liệu PUT lên Web API theo ID
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            // Kiểm tra người dùng đã chọn nhóm hàng cần sửa chưa
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần sửa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Chuyển mã nhóm hàng từ chuỗi sang số nguyên
            int id = int.Parse(txtId.Text);

            // Tạo đối tượng chứa thông tin cần cập nhật
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text
            };

            // Gửi request PUT kèm ID trên đường dẫn URI
            var response = await _client
                .PutAsJsonAsync($"categories/{id}", updateCat);

            // Kiểm tra kết quả cập nhật
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show(
                    "Cập nhật thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Tải lại danh sách sau khi cập nhật
                await LoadDataAsync();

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

        // Nút XÓA (DELETE):
        // Gửi request DELETE lên Web API theo ID
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra người dùng đã chọn nhóm hàng cần xóa chưa
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Lấy mã nhóm hàng cần xóa
            int id = int.Parse(txtId.Text);

            // Hiển thị hộp thoại xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhóm hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Chỉ thực hiện xóa khi người dùng chọn Yes
            if (confirm == DialogResult.Yes)
            {
                // Gửi request DELETE lên Web API
                var response = await _client
                    .DeleteAsync($"categories/{id}");

                // Kiểm tra kết quả xóa
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Tải lại danh sách sau khi xóa
                    await LoadDataAsync();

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
        }

        // Nút TÌM KIẾM (SEARCH):
        // Gọi API lọc danh mục theo từ khóa Query String
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            // Lấy từ khóa và loại bỏ khoảng trắng thừa
            string keyword = txtKeyword.Text.Trim();

            // Nếu ô tìm kiếm trống thì tải lại toàn bộ danh sách
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                // Mã hóa từ khóa để hỗ trợ tiếng Việt và ký tự đặc biệt
                string encodedKeyword = Uri.EscapeDataString(keyword);

                // Gọi API dạng:
                // GET /api/categories/search?keyword=abc
                var result = await _client
                    .GetFromJsonAsync<List<CategoryDto>>(
                        $"categories/search?keyword={encodedKeyword}");

                // Hiển thị kết quả tìm kiếm lên DataGridView
                dgvCategories.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // Hàm phụ trợ:
        // Xóa trắng các ô nhập liệu sau khi thao tác xong
        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }

        private void FormCategoryManagement_Load_1(object sender, EventArgs e)
        {

        }
    }

    // Lớp DTO trung gian tại Client
    // Dùng để nhận dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        // Mã định danh nhóm hàng
        public int CategoryId { get; set; }

        // Tên nhóm hàng
        public string CategoryName { get; set; } = string.Empty;

        // Mô tả chi tiết về nhóm hàng
        public string? Description { get; set; }
    }
}
