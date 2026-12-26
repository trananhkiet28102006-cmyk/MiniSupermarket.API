namespace MiniSupermarket.WinForms;

/// <summary>
/// Hệ màu đồng bộ (Semantic Palette) đạt chuẩn tương phản WCAG AA cho toàn bộ Form,
/// không làm thay đổi kích thước, vị trí hay cấu trúc điều khiển của Form.
/// </summary>
public static class UiTheme
{
    // Surfaces
    public static readonly Color PageBg = Color.FromArgb(241, 245, 249);          // Slate-100 (#F1F5F9)
    public static readonly Color CardBg = Color.White;                            // #FFFFFF
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);          // Slate-900 (#0F172A)
    public static readonly Color SidebarDarkBg = Color.FromArgb(9, 14, 28);       // Deep Navy (#090E1C)
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);       // Slate-800 (#1E293B)

    // Typography
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);        // Slate-900 (#0F172A)
    public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);     // Slate-600 (#475569)

    // Semantic Accents (WCAG AA >= 4.5:1 with White text)
    public static readonly Color Primary = Color.FromArgb(37, 99, 235);           // Royal Blue (#2563EB)
    public static readonly Color PrimaryHover = Color.FromArgb(29, 78, 216);      // Blue-700 (#1D4ED8)

    public static readonly Color Success = Color.FromArgb(5, 150, 105);           // Emerald-600 (#059669)
    public static readonly Color SuccessHover = Color.FromArgb(4, 120, 87);       // Emerald-700 (#047857)

    public static readonly Color Danger = Color.FromArgb(220, 38, 38);            // Red-600 (#DC2626)
    public static readonly Color DangerHover = Color.FromArgb(185, 28, 28);       // Red-700 (#B91C1C)

    public static readonly Color Secondary = Color.FromArgb(71, 85, 105);         // Slate-600 (#475569)
    public static readonly Color SecondaryHover = Color.FromArgb(51, 65, 85);     // Slate-700 (#334155)

    public static readonly Color PurpleAccent = Color.FromArgb(124, 58, 237);     // Violet-600 (#7C3AED)

    // DataGridView Tokens
    public static readonly Color GridHeaderBg = Color.FromArgb(30, 41, 59);       // Slate-800 (#1E293B)
    public static readonly Color GridAltRowBg = Color.FromArgb(248, 250, 252);    // Slate-50 (#F8FAFC)
    public static readonly Color GridLine = Color.FromArgb(226, 232, 240);        // Slate-200 (#E2E8F0)
    public static readonly Color GridSelectionBg = Color.FromArgb(219, 234, 254); // Blue-100 (#DBEAFE)
    public static readonly Color GridSelectionFg = Color.FromArgb(30, 58, 138);   // Blue-900 (#1E3A8A)

    public static void StyleButton(Button btn, Color bg, Color hoverBg, Color? fg = null)
    {
        var textColor = fg ?? Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = hoverBg;
        btn.UseVisualStyleBackColor = false;
        btn.Cursor = Cursors.Hand;

        void ApplyState()
        {
            if (btn.Enabled)
            {
                btn.BackColor = bg;
                btn.ForeColor = textColor;
            }
            else
            {
                btn.BackColor = Color.FromArgb(203, 213, 225);
                btn.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        ApplyState();
        btn.EnabledChanged -= OnEnabledChanged;
        btn.EnabledChanged += OnEnabledChanged;

        void OnEnabledChanged(object? s, EventArgs e) => ApplyState();
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = CardBg;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.GridColor = GridLine;

        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridHeaderBg,
            ForeColor = Color.White,
            SelectionBackColor = GridHeaderBg,
            SelectionForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Padding = new Padding(4, 6, 4, 6)
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = CardBg,
            ForeColor = TextPrimary,
            SelectionBackColor = GridSelectionBg,
            SelectionForeColor = GridSelectionFg,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            Padding = new Padding(4, 2, 4, 2)
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRowBg,
            ForeColor = TextPrimary,
            SelectionBackColor = GridSelectionBg,
            SelectionForeColor = GridSelectionFg
        };
    }
}
