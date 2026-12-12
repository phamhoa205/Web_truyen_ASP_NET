using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_quan_ly_ban_sach_truyen.Data;
using web_quan_ly_ban_sach_truyen.Models;

namespace web_quan_ly_ban_sach_truyen.Controllers
{
    public class CartController : Controller
    {
        private readonly web_quan_ly_ban_sach_truyenContext _context;
        private const string CART_KEY = "Cart";

        public CartController(web_quan_ly_ban_sach_truyenContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_KEY);
            if (string.IsNullOrEmpty(json))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        // GET: /Cart (Xem giỏ hàng)
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.TotalAmount = cart.Sum(x => x.Total);
            return View(cart);
        }

        // POST: /Cart/AddToCart (Thêm sách từ trang chủ vào giỏ)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int bookId)
        {
            var book = await _context.Book.FindAsync(bookId);
            if (book == null || book.Stock <= 0)
            {
                TempData["ErrorMessage"] = "Sách này hiện đã hết hàng!";
                return RedirectToAction("Index", "Home");
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.BookId == bookId);

            if (item != null)
            {
                if (item.Quantity + 1 > book.Stock)
                {
                    TempData["ErrorMessage"] = $"Kho chỉ còn tối đa {book.Stock} cuốn \"{book.Title}\"!";
                    return RedirectToAction("Index", "Home");
                }
                item.Quantity += 1;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BookId = book.BookId,
                    Title = book.Title ?? "",
                    Author = book.Author ?? "",
                    ImageUrl = book.ImageUrl,
                    Price = book.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);
            TempData["SuccessMessage"] = $"Đã thêm \"{book.Title}\" vào giỏ hàng!";
            return RedirectToAction("Index", "Home");
        }

        // POST: /Cart/UpdateQuantity (Tăng/giảm số lượng trong giỏ)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int bookId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.BookId == bookId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    var book = await _context.Book.FindAsync(bookId);
                    if (book != null && quantity > book.Stock)
                    {
                        TempData["ErrorMessage"] = $"Kho chỉ còn {book.Stock} cuốn \"{book.Title}\"!";
                        item.Quantity = book.Stock;
                    }
                    else
                    {
                        item.Quantity = quantity;
                    }
                }
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Cart/Remove (Xóa 1 sách khỏi giỏ)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int bookId)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.BookId == bookId);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cart/Checkout (Mở form nhập thông tin giao hàng - bắt buộc đăng nhập)
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Cart = cart;
            ViewBag.TotalAmount = cart.Sum(x => x.Total);
            return View(new Order { UserEmail = User.Identity?.Name ?? "" });
        }

        // POST: /Cart/Checkout (Lưu đơn hàng vào SQL Server & trừ tồn kho)
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra tồn kho trước khi lưu
                foreach (var item in cart)
                {
                    var book = await _context.Book.FindAsync(item.BookId);
                    if (book == null || book.Stock < item.Quantity)
                    {
                        ModelState.AddModelError(string.Empty, $"Sách \"{item.Title}\" không đủ số lượng trong kho.");
                        ViewBag.Cart = cart;
                        ViewBag.TotalAmount = cart.Sum(x => x.Total);
                        return View(order);
                    }
                }

                // Gán thông tin đơn hàng
                order.UserEmail = User.Identity?.Name ?? "";
                order.OrderDate = DateTime.Now;
                order.TotalAmount = cart.Sum(x => x.Total);
                order.Status = "Chờ xác nhận";
                order.OrderDetails = new List<OrderDetail>();

                foreach (var item in cart)
                {
                    order.OrderDetails.Add(new OrderDetail
                    {
                        BookId = item.BookId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price
                    });

                    // Trừ số lượng tồn kho
                    var book = await _context.Book.FindAsync(item.BookId);
                    if (book != null)
                    {
                        book.Stock -= item.Quantity;
                    }
                }

                _context.Order.Add(order);
                await _context.SaveChangesAsync();

                // Xóa giỏ hàng tạm trong Session sau khi đã lưu vào DB
                HttpContext.Session.Remove(CART_KEY);

                TempData["SuccessMessage"] = "Đặt hàng thành công! Đơn hàng của bạn đã được lưu.";
                return RedirectToAction(nameof(MyOrders));
            }

            ViewBag.Cart = cart;
            ViewBag.TotalAmount = cart.Sum(x => x.Total);
            return View(order);
        }

        // GET: /Cart/MyOrders (Xem các đơn hàng đã đặt trong SQL Server)
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            var email = User.Identity?.Name;
            var orders = await _context.Order
                .Include(o => o.OrderDetails!)
                .ThenInclude(od => od.Book)
                .Where(o => o.UserEmail == email)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}