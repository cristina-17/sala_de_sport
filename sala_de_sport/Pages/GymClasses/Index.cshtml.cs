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
    public class IndexModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public IndexModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public IList<GymClass> GymClass { get;set; } = default!;
        public string CurrentFilter { get; set; }
        public async Task OnGetAsync(string searchString)
        {
            CurrentFilter = searchString;

            IQueryable<GymClass> gymClassesIQ = from s in _context.GymClass
                                                select s;

            gymClassesIQ = gymClassesIQ
                .Include(g => g.Studio)
                .Include(g => g.Trainer);

            if (!String.IsNullOrEmpty(searchString))
            {
                gymClassesIQ = gymClassesIQ.Where(s => s.Nume.ToUpper().Contains(searchString.ToUpper())
                                               || s.Trainer.Nume.ToUpper().Contains(searchString.ToUpper())
                                               || s.Trainer.Prenume.ToUpper().Contains(searchString.ToUpper()));
            }
            GymClass = await gymClassesIQ.AsNoTracking().ToListAsync();
        }
    }
}
