
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using BaiTap1_Chuong5_RazorPageCodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BaiTap1_Chuong5_RazorPageCodeFirst.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Sử dụng Include để lấy thêm thông tin Category
            Product = await _context.Products.Include(p => p.Category)
                                             .FirstOrDefaultAsync(p => p.Id == id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
