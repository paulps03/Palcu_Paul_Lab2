using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Palcu_Paul_Lab2.Data;
using Palcu_Paul_Lab2.Models;
using Palcu_Paul_Lab2.Models.ViewModels;

namespace Palcu_Paul_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Palcu_Paul_Lab2.Data.Palcu_Paul_Lab2Context _context;

        public IndexModel(Palcu_Paul_Lab2.Data.Palcu_Paul_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;
        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book) 
                        .ThenInclude(b => b.Author) 
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                // Aici extragem cărțile din legătura BookCategories
                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
