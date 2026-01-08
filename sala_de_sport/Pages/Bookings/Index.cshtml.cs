using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sala_de_sport.Pages.Bookings
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly sala_de_sport.Data.sala_de_sportContext _context;

        public IndexModel(sala_de_sport.Data.sala_de_sportContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get;set; } = default!;

        public async Task OnGetAsync()
        {
            var bookingsQuery = _context.Booking
                .Include(b => b.Member)
                .Include(b => b.Trainer)
                .Include(b => b.Studio)
                .Include(b => b.GymClass)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                Booking = await bookingsQuery.ToListAsync();
            }
            else
            {
                string userEmail = User.Identity.Name;

                Booking = await bookingsQuery
                    .Where(b => b.Member.Email == userEmail)
                    .ToListAsync();
            }
        }
    }
}
