using BaiTap1_Chuong5_RazorPageCodeFirst.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaiTap1_Chuong5_RazorPageCodeFirst.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Khóa ngoại tham chiếu đến Category
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
