using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public partial class FormPOS : Form
{
    private readonly List<CartItemDto> _cart = new();

    public FormPOS()
    {
        InitializeComponent();
        btnFindProduct.Visible = SessionManager.CurrentRole == "Admin";
        if (SessionManager.CurrentRole == "Admin") btnFindProduct.Click += btnFindProduct_Click;
        SetupCartGrid();
        UiTheme.StyleButton(btnFindProduct, UiTheme.Secondary, UiTheme.SecondaryHover);
        CalculateChange();
        BackColor = UiTheme.PageBg;
        UiTheme.StyleGrid(dgvCart);
        UiTheme.StyleButton(btnAddBarcode, UiTheme.Primary, UiTheme.PrimaryHover);
        UiTheme.StyleButton(btnCheckCustomer, UiTheme.Secondary, UiTheme.SecondaryHover);
        UiTheme.StyleButton(btnCheckout, UiTheme.Success, UiTheme.SuccessHover);
        UiTheme.StyleButton(btnClearCart, UiTheme.Danger, UiTheme.DangerHover);
        lblTotalAmount.BackColor = Color.FromArgb(239, 246, 255);
        lblTotalAmount.ForeColor = UiTheme.Primary;
    }

    private void SetupCartGrid()
    {
        dgvCart.AutoGenerateColumns = false;
        dgvCart.Columns.Clear();
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã", Width = 54 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Sản phẩm", MinimumWidth = 100, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "UnitPrice",
            HeaderText = "Đơn Giá",
            Width = 94,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        AddCartButton("Minus", "−", 36);
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 46,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        AddCartButton("Plus", "+", 36);
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "TotalPrice",
            HeaderText = "Thành Tiền",
            Width = 113,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
        });
        AddCartButton("Remove", "Xóa", 62);
        dgvCart.AllowUserToDeleteRows = false;
        dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCart.RowTemplate.Height = LogicalToDeviceUnits(34);
        dgvCart.CellContentClick += CartAction;
    }

    private void AddCartButton(string name, string text, int width)
    {
        dgvCart.Columns.Add(new DataGridViewButtonColumn
        {
            Name = name, HeaderText = "", Text = text, UseColumnTextForButtonValue = true,
            Width = width, FlatStyle = FlatStyle.Flat,
            DefaultCellStyle = new DataGridViewCellStyle { Padding = new Padding(2),
                ForeColor = name == "Remove" ? UiTheme.Danger : UiTheme.Primary }
        });
    }

    private void CartAction(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
            dgvCart.Rows[e.RowIndex].DataBoundItem is not CartItemDto item) return;
        switch (dgvCart.Columns[e.ColumnIndex].Name)
        {
            case "Plus":
                if (item.Quantity >= item.StockQuantity)
                {
                    MessageBox.Show(this, $"Kho chỉ còn {item.StockQuantity} sản phẩm.", "Tồn kho");
                    return;
                }
                item.Quantity++;
                break;
            case "Minus" when item.Quantity > 1:
                item.Quantity--;
                break;
            case "Remove":
                _cart.Remove(item);
                break;
            default: return;
        }
        UpdateCartDisplay();
    }

    private void btnFindProduct_Click(object? sender, EventArgs e)
    {
        using var picker = new FormProductManagement(true) { StartPosition = FormStartPosition.CenterParent };
        if (picker.ShowDialog(this) == DialogResult.OK && picker.SelectedProduct is ProductDto product)
        {
            txtBarcode.Clear();
            AddToCart(product);
        }
        txtBarcode.Focus();
    }

    private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F2 && SessionManager.CurrentRole == "Admin")
        {
            e.SuppressKeyPress = true;
            btnFindProduct.PerformClick();
        }
        else if (e.KeyCode == Keys.F9)
        {
            e.SuppressKeyPress = true;
            btnCheckout.PerformClick();
        }
    }

    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
        {
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }
    }

    private async void btnAddBarcode_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBarcode.Text))
        {
            txtBarcode.Focus();
            return;
        }
        string barcode = txtBarcode.Text.Trim();
        txtBarcode.Clear();
        await AddProductToCartByBarcodeAsync(barcode);
        txtBarcode.Focus();
    }

    private async Task AddProductToCartByBarcodeAsync(string barcode)
    {
        _pendingScans++;
        btnClearCart.Enabled = false;
        CalculateChange();
        try
        {
            using var res = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
            if (res.StatusCode == HttpStatusCode.NotFound)
            {
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            res.EnsureSuccessStatusCode();

            var product = await res.Content.ReadFromJsonAsync<ProductDto>();
            if (product is null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddToCart(product);

        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _pendingScans--;
            btnClearCart.Enabled = _pendingScans == 0;
            CalculateChange();
        }
    }

    private void AddToCart(ProductDto product)
    {
        if (product.StockQuantity <= 0)
        {
            MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng trong kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
        if (existingItem != null)
        {
            if (existingItem.Quantity + 1 > product.StockQuantity)
            {
                MessageBox.Show($"Kho chỉ còn {product.StockQuantity} sản phẩm '{product.ProductName}'.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            existingItem.StockQuantity = product.StockQuantity;
            existingItem.Quantity++;
        }
        else
        {
            _cart.Add(new CartItemDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                UnitPrice = product.Price,
                StockQuantity = product.StockQuantity,
                Quantity = 1
            });
        }

        UpdateCartDisplay();
    }

    private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await LookupCustomerAsync();
        }
    }

    private async void btnCheckCustomer_Click(object? sender, EventArgs e)
    {
        await LookupCustomerAsync();
    }

    private async Task LookupCustomerAsync()
    {
        var phone = txtCustomerPhone.Text.Trim();
        if (string.IsNullOrEmpty(phone))
        {
            lblCustomerName.Text = "Khách hàng: Khách vãng lai";
            return;
        }

        try
        {
            using var res = await ApiClientService.Client.GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
            if (res.IsSuccessStatusCode)
            {
                var customer = await res.Content.ReadFromJsonAsync<CustomerDto>();
                if (customer != null)
                {
                    lblCustomerName.Text = $"Khách: {customer.CustomerName} ({customer.MembershipRank} - {customer.RewardPoints} điểm)";
                    return;
                }
            }
            lblCustomerName.Text = "Không tìm thấy SĐT (tính khách vãng lai)";
        }
        catch
        {
            lblCustomerName.Text = "Lỗi tra cứu khách hàng";
        }
    }

    private void UpdateCartDisplay()
    {
        int first = dgvCart.FirstDisplayedScrollingRowIndex;
        dgvCart.DataSource = null;
        dgvCart.DataSource = _cart.ToList();
        if (first > 0 && _cart.Count > 0)
            dgvCart.FirstDisplayedScrollingRowIndex = Math.Min(first, _cart.Count - 1);
        decimal total = _cart.Sum(x => x.TotalPrice);
        lblTotalAmount.Text = $"{total:N0} đ";
        CalculateChange();
    }

    private void txtCashReceived_TextChanged(object? sender, EventArgs e)
    {
        CalculateChange();
    }

    private bool TryReadCash(out decimal cash)
    {
        cash = 0;
        var value = txtCashReceived.Text.Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(value, @"^(?:[0-9]+|[0-9]{1,3}([.,])[0-9]{3}(?:\1[0-9]{3})*)$"))
            return false;
        return decimal.TryParse(value.Replace(",", "").Replace(".", ""), out cash);
    }

    private int _pendingScans;
    private bool _checkingOut;

    private void CalculateChange()
    {
        decimal total = _cart.Sum(x => x.TotalPrice);
        bool valid = TryReadCash(out decimal cash);
        btnCheckout.Enabled = !_checkingOut && _pendingScans == 0 && _cart.Count > 0 && valid && cash >= total;
        lblChange.Text = !valid ? (string.IsNullOrWhiteSpace(txtCashReceived.Text) ? "0 đ" : "Số tiền không hợp lệ")
            : cash < total ? $"Thiếu {total - cash:N0} đ" : $"{cash - total:N0} đ";
        lblChange.ForeColor = valid && cash >= total ? UiTheme.Success : UiTheme.Danger;
    }

    private async void btnCheckout_Click(object? sender, EventArgs e)
    {
        if (_checkingOut || _pendingScans > 0 || _cart.Count == 0 ||
            !TryReadCash(out decimal cash) || cash < _cart.Sum(x => x.TotalPrice)) return;

        var orderRequest = new
        {
            CashReceived = cash,
            CashierUsername = SessionManager.CurrentUsername,
            CustomerPhone = txtCustomerPhone.Text.Trim(),
            Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
        };

        _checkingOut = true;
        tableRoot.Enabled = false;
        try
        {
            using var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thanh toán thành công và đã lưu hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearCartState();
            }
            else
            {
                var err = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Thanh toán thất bại: " + err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _checkingOut = false;
            tableRoot.Enabled = true;
            CalculateChange();
            txtBarcode.Focus();
        }
    }

    private void btnClearCart_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0) return;
        if (MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            ClearCartState();
        }
    }

    private void ClearCartState()
    {
        _cart.Clear();
        UpdateCartDisplay();
        txtCashReceived.Clear();
        txtCustomerPhone.Clear();
        lblCustomerName.Text = "Khách hàng: Khách vãng lai";
        txtBarcode.Focus();
    }
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
}
