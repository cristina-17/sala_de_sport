using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using sala_de_sport.Data;
using sala_de_sport.Models;

namespace sala_de_sport.Pages.GymClasses
{
    public class CreateModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public CreateModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["StudioID"] = new SelectList(_context.Set<Studio>(), "ID", "NumeSala");
            return Page();
        }

        [BindProperty]
        public GymClass GymClass { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.GymClass.Add(GymClass);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
