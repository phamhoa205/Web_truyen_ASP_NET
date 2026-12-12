using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_quan_ly_ban_sach_truyen.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        [Required(ErrorMessage = "Tên sách không được để trống.")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "Tên sách không nhỏ hơn 5 ký tự và vượt quá 200 ký tự.")]
        [Display(Name = "Tên sách")]
        public string? Title { get; set; }
        [StringLength(100, ErrorMessage = "Tên tác giả không vượt quá 100 ký tự.")]
        [Required(ErrorMessage = "Tên tác giả không được để trống.")]
        [Display(Name = "Tác giả")]
        public string? Author { get; set; }
        [Required(ErrorMessage = "Giá sách không được để trống.")]
        [Range(0, 1000000, ErrorMessage = "Giá bán không hợp lệ")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }
        [Required]
        [Range(0, 10000, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int Stock { get; set; }
        [StringLength(1000, ErrorMessage = "Mô tả sách không vượt quá 1000 ký tự.")]
        [Display(Name = "Mô tả sách")]
        [Required(ErrorMessage = "Mô tả sách không được để trống.")]
        public string? Description { get; set; }
        [Display(Name = "Ảnh bìa")]
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int CategoryId { get; set; }
        // Quan hệ N-1: N Sách thuộc 1 Thể loại
        [ForeignKey ("CategoryId")]
        public Category? Category { get; set; }
    }
}
