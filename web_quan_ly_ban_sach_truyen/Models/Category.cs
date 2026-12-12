using System.ComponentModel.DataAnnotations;

namespace web_quan_ly_ban_sach_truyen.Models
{
    public class Category
    {
        [Key]
        [Display (Name = "STT")]
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Tên thể loại không được để trống.")]
        [StringLength(100,MinimumLength = 5, ErrorMessage = "Tên thể loại không nhỏ hơn 5 ký tự và vượt quá 100 ký tự.")]
        [Display(Name = "Thể loại")]
        public string? CategoryName { get; set; }
        [StringLength(500, ErrorMessage = "Mô tả thể loại không vượt quá 500 ký tự.")]
        [Required(ErrorMessage = "Mô tả thể loại không được để trống.")]
        [Display(Name = "Mô tả")]
        public string? CategoryDescription { get; set; }

        // Quan hệ 1-Nhiều: 1 Thể loại có nhiều Sách
        public List<Book>? Books { get; set; }
    }
}
