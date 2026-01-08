using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;

namespace sala_de_sport.Pages.GymClasses
{
    public class EditModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public EditModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        [BindProperty]
        public GymClass GymClass { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymclass =  await _context.GymClass
                .Include(g => g.Studio)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (gymclass == null)
            {
                return NotFound();
            }
            GymClass = gymclass;
            ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala");

                return Page();
            }

            _context.Attach(GymClass).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GymClassExists(GymClass.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool GymClassExists(int id)
        {
            return _context.GymClass.Any(e => e.ID == id);
        }
    }
}
