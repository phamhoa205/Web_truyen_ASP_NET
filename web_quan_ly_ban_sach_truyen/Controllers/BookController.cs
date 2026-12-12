using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using web_quan_ly_ban_sach_truyen.Data;
using web_quan_ly_ban_sach_truyen.Models;

namespace web_quan_ly_ban_sach_truyen.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được vào quản lý thể loại
    public class BookController : Controller
    {
        private readonly web_quan_ly_ban_sach_truyenContext _context;

        public BookController(web_quan_ly_ban_sach_truyenContext context)
        {
            _context = context;
        }

        // GET: Book
        public async Task<IActionResult> Index(string searchString, int? categoryId, string sapxep, int pageNumber = 1)
        {
            // 1. Lấy truy vấn kèm bảng Category (giống join ở bài Product)
            var books = _context.Book.Include(b => b.Category).AsQueryable();

            // 2. Tìm kiếm theo tên sách hoặc tên tác giả
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || b.Author.Contains(searchString));
            }
            ViewBag.SearchString = searchString;

            // 3. Lọc theo thể loại (nếu có chọn)
            if (categoryId.HasValue && categoryId > 0)
            {
                books = books.Where(b => b.CategoryId == categoryId);
            }
            ViewBag.CategoryId = new SelectList(_context.Category, "CategoryId", "CategoryName", categoryId);
            ViewBag.SelectedCategory = categoryId;

            // 4. Sắp xếp (giữ nguyên cấu trúc switch case bài cũ của bạn)
            switch (sapxep)
            {
                case "id_asc":
                    books = books.OrderBy(b => b.BookId);
                    break;
                case "id_desc":
                    books = books.OrderByDescending(b => b.BookId);
                    break;
                case "name_asc":
                    books = books.OrderBy(b => b.Title);
                    break;
                case "name_desc":
                    books = books.OrderByDescending(b => b.Title);
                    break;
                case "price_asc":
                    books = books.OrderBy(b => b.Price);
                    break;
                case "price_desc":
                    books = books.OrderByDescending(b => b.Price);
                    break;
                default:
                    books = books.OrderBy(b => b.BookId);
                    break;
            }
            ViewBag.SortOrder = sapxep;

            // 5. Phân trang (giữ nguyên công thức tính trang bài cũ, tăng pageSize lên 6 cuốn/trang cho đẹp)
            int pageSize = 6; // Số sách mỗi trang
            int tong_sp = await books.CountAsync(); // Tổng số sách sau khi lọc
            int tong_so_trang = (int)Math.Ceiling((double)tong_sp / pageSize);
            int start = (pageNumber - 1) * pageSize; // Vị trí bắt đầu

            var bookList = await books.Skip(start).Take(pageSize).ToListAsync(); // Lấy sách của trang hiện tại

            ViewBag.CurrentPage = pageNumber; // Lưu trang hiện tại
            ViewBag.TotalPages = tong_so_trang; // Lưu tổng số trang

            return View(bookList);
        }

        [AllowAnonymous] // Mở riêng trang Chi tiết để khách ở Home vẫn xem được sách
        // GET: Book/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Book/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Book/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Title,Author,Price,Stock,Description,ImageUrl,CategoryId")] Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // GET: Book/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // POST: Book/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookId,Title,Author,Price,Stock,Description,ImageUrl,CategoryId")] Book book)
        {
            if (id != book.BookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.BookId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Category, "CategoryId", "CategoryName", book.CategoryId);
            return View(book);
        }

        // GET: Book/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Category)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Book.FindAsync(id);
            if (book != null)
            {
                _context.Book.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.BookId == id);
        }
    }
}
