using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using sala_de_sport.Data;
using sala_de_sport.Models;

namespace sala_de_sport.Controllers
{
    public class GymClassesController : Controller
    {
        private readonly sala_de_sportContext _context;

        public GymClassesController(sala_de_sportContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        [Route("api/GymClasses")]
        public async Task<ActionResult<IEnumerable<GymClass>>> GetGymClasses()
        {
            return await _context.GymClass.ToListAsync();
        }
        
        public async Task<IActionResult> Index()
        {
            var sala_de_sportContext = _context.GymClass.Include(g => g.Studio).Include(g => g.Trainer);
            return View(await sala_de_sportContext.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymClass = await _context.GymClass
                .Include(g => g.Studio)
                .Include(g => g.Trainer)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (gymClass == null)
            {
                return NotFound();
            }

            return View(gymClass);
        }

        // GET: GymClasses/Create
        public IActionResult Create()
        {
            ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala");
            ViewData["TrainerID"] = new SelectList(_context.Trainer, "ID", "Nume");
            return View();
        }

        // POST: GymClasses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Nume,Durata,DataClasa,StudioID,TrainerID")] GymClass gymClass)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gymClass);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala", gymClass.StudioID);
            ViewData["TrainerID"] = new SelectList(_context.Trainer, "ID", "Nume", gymClass.TrainerID);
            return View(gymClass);
        }

        // GET: GymClasses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymClass = await _context.GymClass.FindAsync(id);
            if (gymClass == null)
            {
                return NotFound();
            }
            ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala", gymClass.StudioID);
            ViewData["TrainerID"] = new SelectList(_context.Trainer, "ID", "Nume", gymClass.TrainerID);
            return View(gymClass);
        }

        // POST: GymClasses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Nume,Durata,DataClasa,StudioID,TrainerID")] GymClass gymClass)
        {
            if (id != gymClass.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gymClass);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GymClassExists(gymClass.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["StudioID"] = new SelectList(_context.Studio, "ID", "NumeSala", gymClass.StudioID);
            ViewData["TrainerID"] = new SelectList(_context.Trainer, "ID", "Nume", gymClass.TrainerID);
            return View(gymClass);
        }

        // GET: GymClasses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gymClass = await _context.GymClass
                .Include(g => g.Studio)
                .Include(g => g.Trainer)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (gymClass == null)
            {
                return NotFound();
            }

            return View(gymClass);
        }

        // POST: GymClasses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gymClass = await _context.GymClass.FindAsync(id);
            if (gymClass != null)
            {
                _context.GymClass.Remove(gymClass);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GymClassExists(int id)
        {
            return _context.GymClass.Any(e => e.ID == id);
        }
    }
}