using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorAdvancedApp.Models;

namespace RazorAdvancedApp.Pages.Products
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; }

        public static List<Product> Products = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            Products.Add(Product);

            return RedirectToPage();
        }
    }
}