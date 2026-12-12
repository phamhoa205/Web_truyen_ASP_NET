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
    public class CategorieController : Controller
    {
        private readonly web_quan_ly_ban_sach_truyenContext _context;

        public CategorieController(web_quan_ly_ban_sach_truyenContext context)
        {
            _context = context;
        }

        // GET: Categories
        public async Task<IActionResult> Index(string searchString, string sapxep, int pageNumber = 1)
        {
            // 1. Lấy truy vấn từ bảng Category
            var categories = _context.Category.AsQueryable();

            // 2. Tìm kiếm theo tên thể loại hoặc mô tả
            if (!string.IsNullOrEmpty(searchString))
            {
                categories = categories.Where(c => c.CategoryName.Contains(searchString) || c.CategoryDescription.Contains(searchString));
            }
            ViewBag.SearchString = searchString;

            // 3. Sắp xếp (giữ nguyên cấu trúc switch case bài cũ)
            switch (sapxep)
            {
                case "id_asc":
                    categories = categories.OrderBy(c => c.CategoryId);
                    break;
                case "id_desc":
                    categories = categories.OrderByDescending(c => c.CategoryId);
                    break;
                case "name_asc":
                    categories = categories.OrderBy(c => c.CategoryName);
                    break;
                case "name_desc":
                    categories = categories.OrderByDescending(c => c.CategoryName);
                    break;
                default:
                    categories = categories.OrderBy(c => c.CategoryId);
                    break;
            }
            ViewBag.SortOrder = sapxep;

            // 4. Phân trang (chia 6 thể loại mỗi trang)
            int pageSize = 6; // Số thể loại mỗi trang
            int tong_sp = await categories.CountAsync(); // Tổng số thể loại sau khi lọc
            int tong_so_trang = (int)Math.Ceiling((double)tong_sp / pageSize);
            int start = (pageNumber - 1) * pageSize; // Vị trí bắt đầu

            var categoryList = await categories.Skip(start).Take(pageSize).ToListAsync(); // Lấy danh sách của trang hiện tại

            ViewBag.CurrentPage = pageNumber; // Lưu trang hiện tại
            ViewBag.TotalPages = tong_so_trang; // Lưu tổng số trang
            ViewBag.StartIndex = start; // Lưu vị trí bắt đầu để đánh STT liên tục qua các trang

            return View(categoryList);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,CategoryName,CategoryDescription")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Categories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,CategoryName,CategoryDescription")] Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.CategoryId))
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
            return View(category);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (category == null)
            {
                return NotFound();
            }

            // Kiểm tra xem có Book nào đang dùng Category này không
            bool hasBooks = await _context.Book.AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
            {
                ViewBag.ErrorMessage = "Không thể xóa thể loại này vì đang có sách thuộc thể loại này!";
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Category.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // 1. Kiểm tra trước xem có Book nào đang liên kết không
            bool hasBooks = await _context.Book.AnyAsync(b => b.CategoryId == id);
            if (hasBooks)
            {
                ViewBag.ErrorMessage = "Không thể xóa thể loại này vì đang có sách thuộc thể loại này!";
                return View("Delete", category); // Dừng lại và báo lỗi, không gọi Remove
            }

            // 2. Không có sách nào liên kết thì mới tiến hành xóa
            _context.Category.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Category.Any(e => e.CategoryId == id);
        }
    }
}
