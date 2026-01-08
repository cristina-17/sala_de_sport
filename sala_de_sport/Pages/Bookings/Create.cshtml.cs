using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sala_de_sport.Pages.Bookings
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
            var gymClasses = _context.GymClass
                .Include(g => g.Trainer)
                .Include(g => g.Studio)
                .Select(g => new
                {
                    ID = g.ID,
                    Info = g.Nume + " - " + g.Trainer.FullName + " (" + g.Studio.NumeSala + ")"
                });

            ViewData["GymClassID"] = new SelectList(gymClasses, "ID", "Info");

            if (User.IsInRole("Admin"))
            {
                ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
            }
            return Page();
        }

        [BindProperty]
        public Booking Booking { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (!User.IsInRole("Admin"))
            {
                var member = await _context.Member
                    .FirstOrDefaultAsync(m => m.Email == User.Identity.Name);

                if (member != null)
                {
                    Booking.MemberID = member.ID;
                }
                else
                {
                    ModelState.AddModelError("", "Contul de membru nu a fost găsit. Contactați administratorul.");
                    return Page();
                }
            }

            var selectedClass = await _context.GymClass
                .Include(g => g.Trainer)
                .Include(g => g.Studio)
                .FirstOrDefaultAsync(g => g.ID == Booking.GymClassID);

            if (selectedClass != null)
            {
                Booking.TrainerID = selectedClass.TrainerID;
                Booking.StudioID = selectedClass.StudioID;
            }

            _context.Booking.Add(Booking);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
