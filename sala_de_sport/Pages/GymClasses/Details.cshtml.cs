using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;

namespace sala_de_sport.Pages.GymClasses
{
    public class DetailsModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public DetailsModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public GymClass GymClass { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymclass = await _context.GymClass.FirstOrDefaultAsync(m => m.ID == id);
            if (gymclass == null)
            {
                return NotFound();
            }
            else
            {
                GymClass = gymclass;
            }
            return Page();
        }
    }
}
