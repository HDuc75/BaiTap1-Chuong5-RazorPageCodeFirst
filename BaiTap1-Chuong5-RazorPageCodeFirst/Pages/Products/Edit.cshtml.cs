

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using BaiTap1_Chuong5_RazorPageCodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BaiTap1_Chuong5_RazorPageCodeFirst.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }

        // Để hiển thị Dropdown danh mục
        public SelectList CategorySelectList { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Product = await _context.Products.FindAsync(id);
            if (Product == null)
            {
                return NotFound();
            }

            var categories = await _context.Categories.ToListAsync();
            CategorySelectList = new SelectList(categories, "Id", "Name", Product.CategoryId);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Cập nhật lại danh sách danh mục nếu có lỗi nhập dữ liệu
                var categories = await _context.Categories.ToListAsync();
                CategorySelectList = new SelectList(categories, "Id", "Name", Product.CategoryId);
                return Page();
            }

            // Kiểm tra xem product có tồn tại không
            var productInDb = await _context.Products.FindAsync(Product.Id);
            if (productInDb == null)
            {
                return NotFound();
            }

            // Cập nhật các trường thông tin của product
            productInDb.Name = Product.Name;
            productInDb.Price = Product.Price;
            productInDb.CategoryId = Product.CategoryId;

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
