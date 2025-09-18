

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using BaiTap1_Chuong5_RazorPageCodeFirst.Models;


namespace BaiTap1_Chuong5_RazorPageCodeFirst.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category Category { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Category = await _context.Categories.FindAsync(id);
            if (Category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Lấy đối tượng đã có trong database
            var categoryInDb = await _context.Categories.FindAsync(Category.Id);
            if (categoryInDb == null)
            {
                return NotFound();
            }

            // Cập nhật thông tin
            categoryInDb.Name = Category.Name;
            // Nếu có các thuộc tính khác, cập nhật ở đây

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}

