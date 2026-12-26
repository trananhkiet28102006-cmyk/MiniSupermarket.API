namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            panelFilter = new Panel();
            lblPickDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            btnRunAllReport = new Button();
            lblScopeNote = new Label();
            tableCards = new TableLayoutPanel();
            cardOrders = new Panel();
            lblCardOrdersTitle = new Label();
            lblTotalOrders = new Label();
            cardRevenue = new Panel();
            lblCardRevenueTitle = new Label();
            lblTotalRevenue = new Label();
            cardBestSeller = new Panel();
            lblCardBestTitle = new Label();
            lblBestSeller = new Label();
            panelFilter.SuspendLayout();
            tableCards.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            SuspendLayout();
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.White;
            panelFilter.Controls.Add(lblScopeNote);
            panelFilter.Controls.Add(btnRunAllReport);
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(lblPickDate);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 68;
            panelFilter.Location = new Point(0, 0);
            panelFilter.Name = "panelFilter";
            panelFilter.TabIndex = 0;
            // 
            // lblPickDate
            // 
            lblPickDate.AutoSize = true;
            lblPickDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPickDate.Location = new Point(20, 24);
            lblPickDate.Name = "lblPickDate";
            lblPickDate.Text = "Chọn ngày xem báo cáo:";
            // 
            // dtpReportDate
            // 
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.Location = new Point(200, 20);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(145, 25);
            dtpReportDate.TabIndex = 0;
            // 
            // btnRunReport
            // 
            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(360, 17);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(135, 32);
            btnRunReport.TabIndex = 1;
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;
            // 
            // btnRunAllReport
            // 
            btnRunAllReport.BackColor = Color.FromArgb(22, 135, 84);
            btnRunAllReport.Cursor = Cursors.Hand;
            btnRunAllReport.FlatAppearance.BorderSize = 0;
            btnRunAllReport.FlatStyle = FlatStyle.Flat;
            btnRunAllReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunAllReport.ForeColor = Color.White;
            btnRunAllReport.Location = new Point(505, 17);
            btnRunAllReport.Name = "btnRunAllReport";
            btnRunAllReport.Size = new Size(165, 32);
            btnRunAllReport.TabIndex = 2;
            btnRunAllReport.Text = "Tổng hợp toàn thời gian";
            btnRunAllReport.UseVisualStyleBackColor = false;
            btnRunAllReport.Click += btnRunAllReport_Click;
            // 
            // lblScopeNote
            // 
            lblScopeNote.AutoSize = true;
            lblScopeNote.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblScopeNote.ForeColor = Color.FromArgb(85, 95, 115);
            lblScopeNote.Location = new Point(688, 24);
            lblScopeNote.Name = "lblScopeNote";
            lblScopeNote.Text = "Phạm vi: Toàn thời gian";
            // 
            // tableCards
            // 
            tableCards.ColumnCount = 3;
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tableCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tableCards.Controls.Add(cardOrders, 0, 0);
            tableCards.Controls.Add(cardRevenue, 1, 0);
            tableCards.Controls.Add(cardBestSeller, 2, 0);
            tableCards.Dock = DockStyle.Top;
            tableCards.Height = 220;
            tableCards.Location = new Point(0, 68);
            tableCards.Name = "tableCards";
            tableCards.Padding = new Padding(14, 18, 14, 14);
            tableCards.RowCount = 1;
            tableCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableCards.Size = new Size(1018, 220);
            tableCards.TabIndex = 1;
            // 
            // cardOrders
            // 
            cardOrders.BackColor = Color.FromArgb(37, 99, 235);
            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblCardOrdersTitle);
            cardOrders.Dock = DockStyle.Fill;
            cardOrders.Margin = new Padding(8);
            cardOrders.Name = "cardOrders";
            cardOrders.Padding = new Padding(18);
            // 
            // lblCardOrdersTitle
            // 
            lblCardOrdersTitle.Dock = DockStyle.Top;
            lblCardOrdersTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardOrdersTitle.ForeColor = Color.FromArgb(219, 234, 254);
            lblCardOrdersTitle.Height = 32;
            lblCardOrdersTitle.Name = "lblCardOrdersTitle";
            lblCardOrdersTitle.Text = "🧾  TỔNG SỐ HÓA ĐƠN";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Text = "0";
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.FromArgb(22, 135, 84);
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblCardRevenueTitle);
            cardRevenue.Dock = DockStyle.Fill;
            cardRevenue.Margin = new Padding(8);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Padding = new Padding(18);
            // 
            // lblCardRevenueTitle
            // 
            lblCardRevenueTitle.Dock = DockStyle.Top;
            lblCardRevenueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardRevenueTitle.ForeColor = Color.FromArgb(209, 250, 229);
            lblCardRevenueTitle.Height = 32;
            lblCardRevenueTitle.Name = "lblCardRevenueTitle";
            lblCardRevenueTitle.Text = "💰  TỔNG DOANH THU";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Text = "0 đ";
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cardBestSeller
            // 
            cardBestSeller.BackColor = Color.FromArgb(180, 83, 9);
            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblCardBestTitle);
            cardBestSeller.Dock = DockStyle.Fill;
            cardBestSeller.Margin = new Padding(8);
            cardBestSeller.Name = "cardBestSeller";
            cardBestSeller.Padding = new Padding(18);
            // 
            // lblCardBestTitle
            // 
            lblCardBestTitle.Dock = DockStyle.Top;
            lblCardBestTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCardBestTitle.ForeColor = Color.FromArgb(254, 243, 199);
            lblCardBestTitle.Height = 32;
            lblCardBestTitle.Name = "lblCardBestTitle";
            lblCardBestTitle.Text = "🏆  MẶT HÀNG BÁN CHẠY NHẤT";
            // 
            // lblBestSeller
            // 
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Text = "Chưa có dữ liệu";
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormQuickReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1018, 605);
            Controls.Add(tableCards);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tableCards.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            cardBestSeller.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFilter = null!;
        private Label lblPickDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Button btnRunAllReport = null!;
        private Label lblScopeNote = null!;
        private TableLayoutPanel tableCards = null!;
        private Panel cardOrders = null!;
        private Label lblCardOrdersTitle = null!;
        private Label lblTotalOrders = null!;
        private Panel cardRevenue = null!;
        private Label lblCardRevenueTitle = null!;
        private Label lblTotalRevenue = null!;
        private Panel cardBestSeller = null!;
        private Label lblCardBestTitle = null!;
        private Label lblBestSeller = null!;
    }
}
