
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using BaiTap1_Chuong5_RazorPageCodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BaiTap1_Chuong5_RazorPageCodeFirst.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product>? Products { get; set; }
        public IList<Category>? Categories { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        // Dạng string để tiện chuyển sang view, có thể parse sang int nếu cần
        [BindProperty(SupportsGet = true)]
        public string CategoryId { get; set; }

        public async Task OnGetAsync()
        {
            // Lấy danh sách danh mục để hiển thị dropdown và menu bên trái
            Categories = await _context.Categories.ToListAsync();

            var productsIQ = _context.Products.Include(p => p.Category).AsQueryable();
            if (!String.IsNullOrEmpty(SearchString))
            {
                productsIQ = productsIQ.Where(p => p.Name.Contains(SearchString));
            }
            if (!String.IsNullOrEmpty(CategoryId))
            {
                if (int.TryParse(CategoryId, out int catId))
                {
                    productsIQ = productsIQ.Where(p => p.CategoryId == catId);
                }
            }
            Products = await productsIQ.ToListAsync();
        }
    }
}

