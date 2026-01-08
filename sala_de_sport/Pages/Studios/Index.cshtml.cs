using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;
using sala_de_sport.ViewModels;

namespace sala_de_sport.Pages.Studios
{
    public class IndexModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public IndexModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public IList<Studio> Studio { get;set; } = default!;
        public StudioIndexData StudioData { get; set; }
        public int StudioID { get; set; }
        public async Task OnGetAsync(int? id)
        {
            StudioData = new StudioIndexData();
            StudioData.Studios = await _context.Studio
                .Include(i => i.GymClasses)
                    .ThenInclude(c => c.Trainer)
                .OrderBy(i => i.NumeSala)
                .ToListAsync();

            if (id != null)
            {
                StudioID = id.Value;
                Studio studio = StudioData.Studios
                    .Where(i => i.ID == id.Value).Single();

                StudioData.GymClasses = studio.GymClasses;
            }
        }
    }
}
