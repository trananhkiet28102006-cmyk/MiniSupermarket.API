using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormProductManagement : Form
{
    private bool _suppressFilterEvent;

    public ProductDto? SelectedProduct { get; private set; }

    public FormProductManagement() : this(false) { }

    public FormProductManagement(bool pickForCart)
    {
        InitializeComponent();
        SetupGridColumns();
        BackColor = UiTheme.PageBg;
        UiTheme.StyleGrid(dgvProducts);
        UiTheme.StyleButton(btnSearch, UiTheme.Primary, UiTheme.PrimaryHover);
        UiTheme.StyleButton(btnLoad, UiTheme.Secondary, UiTheme.SecondaryHover);
        UiTheme.StyleButton(btnAdd, UiTheme.Success, UiTheme.SuccessHover);
        UiTheme.StyleButton(btnUpdate, UiTheme.Primary, UiTheme.PrimaryHover);
        UiTheme.StyleButton(btnDelete, UiTheme.Danger, UiTheme.DangerHover);
        if (pickForCart || SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
        {
            Text = "Tra cứu sản phẩm";
            panelDetail.Enabled = false;
            panelDetail.Visible = false;
            tableBody.SetColumnSpan(dgvProducts, 2);
            dgvProducts.CellClick -= dgvProducts_CellClick;
            dgvProducts.AllowUserToDeleteRows = false;
            AcceptButton = btnSearch;
            panelTopFilter.AutoScroll = true;
        }
        if (pickForCart)
        {
            Text = "Tìm sản phẩm • Nhập tên hoặc mã vạch rồi nhấn Enter";
            var pick = new Button { Text = "Thêm vào giỏ", Dock = DockStyle.Bottom,
                Height = LogicalToDeviceUnits(42), Name = "btnPickProduct" };
            UiTheme.StyleButton(pick, UiTheme.Success, UiTheme.SuccessHover);
            Controls.Add(pick);
            pick.SendToBack();
            pick.Click += (_, _) => SelectProduct();
            dgvProducts.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) SelectProduct(); };
            dgvProducts.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                SelectProduct();
            };
            Shown += (_, _) => txtSearchBarcode.Focus();
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) DialogResult = DialogResult.Cancel; };
        }
    }

    private void SelectProduct()
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not ProductDto product) return;
        if (product.StockQuantity <= 0)
        {
            MessageBox.Show(this, "Sản phẩm đã hết hàng.", "Tồn kho");
            return;
        }
        SelectedProduct = product;
        DialogResult = DialogResult.OK;
    }

    private void SetupGridColumns()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.Columns.Clear();
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 12 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 22 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 34 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Price",
            DataPropertyName = "Price",
            HeaderText = "Đơn giá",
            FillWeight = 16,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "StockQuantity", DataPropertyName = "StockQuantity", HeaderText = "Tồn kho", FillWeight = 14 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", FillWeight = 24 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", Visible = false });
    }

    private async void FormProductManagement_Load(object? sender, EventArgs e)
    {
        if (SessionManager.CurrentRole is not ("Admin" or "Warehouse"))
        {
            BeginInvoke(new Action(Close));
            return;
        }
        panelTopFilter.Enabled = false;
        await LoadCategoriesToComboAsync();
        if (IsDisposed) return;
        await LoadProductsAsync();
        if (!IsDisposed)
        {
            panelTopFilter.Enabled = true;
            txtSearchBarcode.Focus();
        }
    }

    private async Task LoadCategoriesToComboAsync()
    {
        try
        {
            var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("products/categories") ?? new();
            cboCategory.DataSource = categories.ToList();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";

            _suppressFilterEvent = true;
            var filterList = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
            filterList.AddRange(categories);
            cboFilterCategory.DataSource = filterList;
            cboFilterCategory.DisplayMember = "CategoryName";
            cboFilterCategory.ValueMember = "CategoryId";
            cboFilterCategory.SelectedIndex = 0;
            _suppressFilterEvent = false;
        }
        catch (Exception ex)
        {
            _suppressFilterEvent = false;
            MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int _searchVersion;
    private async Task LoadProductsAsync(string? keyword = null, int? categoryId = null)
    {
        int version = ++_searchVersion;
        dgvProducts.DataSource = null;
        try
        {
            var queryParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(keyword))
                queryParts.Add($"barcode={Uri.EscapeDataString(keyword.Trim())}");
            if (categoryId.HasValue && categoryId.Value > 0)
                queryParts.Add($"categoryId={categoryId.Value}");

            var url = queryParts.Count == 0 ? "products" : $"products?{string.Join("&", queryParts)}";
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(url);
            if (!IsDisposed && version == _searchVersion) dgvProducts.DataSource = products;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        int? catId = cboFilterCategory.SelectedValue is int id && id > 0 ? id : null;
        await LoadProductsAsync(txtSearchBarcode.Text, catId);
    }

    private async void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressFilterEvent) return;
        int? catId = cboFilterCategory.SelectedValue is int id && id > 0 ? id : null;
        await LoadProductsAsync(txtSearchBarcode.Text, catId);
    }

    private async void btnLoad_Click(object? sender, EventArgs e)
    {
        txtSearchBarcode.Clear();
        _suppressFilterEvent = true;
        if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
        _suppressFilterEvent = false;
        await LoadProductsAsync();
        ClearInputs();
    }

    private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;
            nudPrice.Value = Math.Clamp(Convert.ToDecimal(row.Cells["Price"].Value ?? 0), nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(Convert.ToDecimal(row.Cells["StockQuantity"].Value ?? 0), nudStock.Minimum, nudStock.Maximum);

            if (row.Cells["CategoryId"].Value is int catId)
            {
                cboCategory.SelectedValue = catId;
            }
        }
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedValue is null)
        {
            MessageBox.Show("Vui lòng nhập đầy đủ mã vạch, tên sản phẩm và chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newProd = new
        {
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = (int)cboCategory.SelectedValue
        };

        try
        {
            using var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Thêm mới thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtId.Text) || cboCategory.SelectedValue is null)
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int id = int.Parse(txtId.Text);

        var updateProd = new
        {
            ProductId = id,
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = (int)cboCategory.SelectedValue
        };

        try
        {
            using var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Cập nhật thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtId.Text))
        {
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int id = int.Parse(txtId.Text);

        if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try
            {
                using var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    var err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show("Không thể xóa: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void ClearInputs()
    {
        txtId.Clear();
        txtBarcode.Clear();
        txtProductName.Clear();
        nudPrice.Value = 0;
        nudStock.Value = 0;
    }
}

public class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}
