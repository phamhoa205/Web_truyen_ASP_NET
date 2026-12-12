using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using web_quan_ly_ban_sach_truyen.Data;
using web_quan_ly_ban_sach_truyen.Models;

namespace web_quan_ly_ban_sach_truyen.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly web_quan_ly_ban_sach_truyenContext _context;

        public HomeController(ILogger<HomeController> logger, web_quan_ly_ban_sach_truyenContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET: Home/Index (Trang chủ cửa hàng cho khách xem sách)
        public async Task<IActionResult> Index(string searchString, int? categoryId, string sapxep, int pageNumber = 1)
        {
            var books = _context.Book.Include(b => b.Category).AsQueryable();

            // 1. Tìm kiếm theo tên sách hoặc tác giả
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }
            ViewBag.SearchString = searchString;

            // 2. Lọc theo thể loại
            if (categoryId.HasValue && categoryId > 0)
            {
                books = books.Where(b => b.CategoryId == categoryId);
            }
            ViewBag.CategoryId = new SelectList(_context.Category, "CategoryId", "CategoryName", categoryId);
            ViewBag.SelectedCategory = categoryId;

            // 3. Sắp xếp
            switch (sapxep)
            {
                case "id_asc":
                    books = books.OrderBy(b => b.BookId);
                    break;
                case "id_desc":
                    books = books.OrderByDescending(b => b.BookId);
                    break;
                case "price_asc":
                    books = books.OrderBy(b => b.Price);
                    break;
                case "price_desc":
                    books = books.OrderByDescending(b => b.Price);
                    break;
                case "name_asc":
                    books = books.OrderBy(b => b.Title);
                    break;
                case "name_desc":
                    books = books.OrderByDescending(b => b.Title);
                    break;
                default:
                    books = books.OrderByDescending(b => b.BookId); // Mặc định hiện sách mới thêm lên đầu
                    break;
            }
            ViewBag.SortOrder = sapxep;

            // 4. Phân trang
            int pageSize = 8;
            int tong_sp = await books.CountAsync();
            int tong_so_trang = (int)Math.Ceiling((double)tong_sp / pageSize);
            int start = (pageNumber - 1) * pageSize;

            var bookList = await books.Skip(start).Take(pageSize).ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = tong_so_trang;

            return View(bookList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}