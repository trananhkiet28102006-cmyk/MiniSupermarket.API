
using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        // Hàm khởi tạo giao diện menu chính
        public Form1()
        {
            InitializeComponent();
        }

        // Nút QUẢN LÝ NHÓM HÀNG
        // Mở giao diện FormCategoryManagement
        private void btnCategory_Click(object sender, EventArgs e)
        {
            using var form = new FormCategoryManagement();

            // Hiển thị giao diện quản lý nhóm hàng
            form.ShowDialog(this);
        }

        // Nút QUẢN LÝ KHÁCH HÀNG
        // Mở giao diện FormCustomerManagement
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();

            // Hiển thị giao diện quản lý khách hàng
            form.ShowDialog(this);
        }

        // Nút THOÁT CHƯƠNG TRÌNH
        private void btnExit_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận trước khi thoát
            var confirm = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // Nếu người dùng chọn Yes thì đóng ứng dụng
            if (confirm == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
