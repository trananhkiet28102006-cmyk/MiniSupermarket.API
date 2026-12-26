using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormQuickReport : Form
{
    public FormQuickReport()
    {
        InitializeComponent();
        BackColor = UiTheme.PageBg;
        UiTheme.StyleButton(btnRunReport, UiTheme.Primary, UiTheme.PrimaryHover);
        UiTheme.StyleButton(btnRunAllReport, UiTheme.Success, UiTheme.SuccessHover);
        cardOrders.BackColor = UiTheme.Primary;
        cardRevenue.BackColor = UiTheme.Success;
        cardBestSeller.BackColor = UiTheme.PurpleAccent;
        lblCardBestTitle.ForeColor = Color.FromArgb(237, 233, 254);
    }

    private async void FormQuickReport_Load(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            Close();
            return;
        }

        await LoadReportAsync(null);
    }

    private async void btnRunReport_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync(dtpReportDate.Value.Date);
    }

    private async void btnRunAllReport_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync(null);
    }

    private async Task LoadReportAsync(DateTime? date)
    {
        try
        {
            string url = date.HasValue
                ? $"orders/quick-report?date={date.Value:yyyy-MM-dd}"
                : "orders/quick-report";

            var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(url);
            if (report is null) return;

            lblScopeNote.Text = date.HasValue
                ? $"Phạm vi: Ngày {date.Value:dd/MM/yyyy}"
                : "Phạm vi: Toàn thời gian";

            lblTotalOrders.Text = $"{report.TotalOrders:N0} đơn";
            lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
            lblBestSeller.Text = report.BestSellerQuantity > 0
                ? $"{report.BestSellerProduct}\n({report.BestSellerQuantity} sản phẩm)"
                : "Chưa có dữ liệu";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public class QuickReportDto
{
    public string Date { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public string BestSellerProduct { get; set; } = string.Empty;
    public int BestSellerQuantity { get; set; }
}
