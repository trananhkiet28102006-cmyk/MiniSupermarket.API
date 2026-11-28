namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Khởi tạo cấu hình ứng dụng WinForms
            ApplicationConfiguration.Initialize();

            // Khởi chạy giao diện menu chính
            Application.Run(new Form1());
        }
    }
}