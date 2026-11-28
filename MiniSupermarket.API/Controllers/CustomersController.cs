
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    // Định tuyến cơ sở: /api/customers
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ RAM (In-Memory)
        // Phục vụ kiểm thử khi chưa có Database
        private static readonly List<Customer> _customers = new()
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0900000001",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0900000002",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0900000003",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0900000004",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0900000005",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };

        // 1. READ: Lấy toàn bộ danh sách khách hàng
        // GET /api/customers
        [HttpGet]
        public IActionResult GetAll()
        {
            // Trả về mã 200 OK kèm danh sách JSON
            return Ok(_customers);
        }

        // 2. READ: Lấy chi tiết khách hàng theo ID
        // GET /api/customers/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers
                .FirstOrDefault(c => c.CustomerId == id);

            // Kiểm tra khách hàng có tồn tại không
            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm theo tên hoặc số điện thoại
        // GET /api/customers/search?keyword=...
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            // Kiểm tra từ khóa tìm kiếm
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            // Lọc theo tên hoặc số điện thoại
            // Không phân biệt chữ hoa và chữ thường
            var result = _customers
                .Where(c =>
                    c.CustomerName.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)

                    || c.PhoneNumber.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng
        // POST /api/customers
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            // Kiểm tra tên và số điện thoại không được trống
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName)
                || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra số điện thoại đã tồn tại hay chưa
            if (_customers.Any(c =>
                c.PhoneNumber == newCustomer.PhoneNumber))
            {
                // Trả về mã 409 Conflict nếu bị trùng
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng ID cho khách hàng mới
            newCustomer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            // Thêm khách hàng vào danh sách
            _customers.Add(newCustomer);

            // Trả về mã 201 Created
            return CreatedAtAction(
                nameof(GetById),
                new { id = newCustomer.CustomerId },
                newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng
        // PUT /api/customers/{id}
        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] Customer updateCustomer)
        {
            // Tìm khách hàng theo mã ID
            var customer = _customers
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            // Cập nhật thông tin khách hàng
            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            // Trả về mã 204 No Content
            return NoContent();
        }

        // 6. DELETE: Xóa khách hàng theo ID
        // DELETE /api/customers/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Tìm khách hàng cần xóa
            var customer = _customers
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            // Xóa khách hàng khỏi danh sách
            _customers.Remove(customer);

            // Trả về mã 204 No Content
            return NoContent();
        }
    }
}
