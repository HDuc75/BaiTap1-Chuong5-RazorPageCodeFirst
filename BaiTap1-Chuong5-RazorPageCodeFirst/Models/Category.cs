

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BaiTap1_Chuong5_RazorPageCodeFirst.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Name { get; set; }

        // Liên kết một danh mục có nhiều sản phẩm
        public ICollection<Product> Products { get; set; }
    }
}
