using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;

namespace sala_de_sport.Pages.Trainers
{
    public class IndexModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public IndexModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public IList<Trainer> Trainer { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Trainer = await _context.Trainer
                .Include(i => i.GymClasses)
                .OrderBy(i => i.Nume)
                .ToListAsync();
        }
    }
}
