using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Eventy.Data;
using Eventy.Models;

namespace Eventy.Controllers
{
    public class ResController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Res
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Res.Include(r => r.Client).Include(r => r.Evenement);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Res/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Res == null)
            {
                return NotFound();
            }

            var res = await _context.Res
                .Include(r => r.Client)
                .Include(r => r.Evenement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (res == null)
            {
                return NotFound();
            }

            return View(res);
        }

        // GET: Res/Create
        public IActionResult Create()
        {
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id");
            ViewData["EvenementId"] = new SelectList(_context.Evenements, "Id", "Description");
            return View();
        }

        // POST: Res/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Num,Nom,Prenom,CIN,NombreTicket,DateReservation,Etat,ClientId,EvenementId")] Res res)
        {
            if (ModelState.IsValid)
            {
                _context.Add(res);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", res.ClientId);
            ViewData["EvenementId"] = new SelectList(_context.Evenements, "Id", "Description", res.EvenementId);
            return View(res);
        }

        // GET: Res/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Res == null)
            {
                return NotFound();
            }

            var res = await _context.Res.FindAsync(id);
            if (res == null)
            {
                return NotFound();
            }
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", res.ClientId);
            ViewData["EvenementId"] = new SelectList(_context.Evenements, "Id", "Description", res.EvenementId);
            return View(res);
        }

        // POST: Res/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Num,Nom,Prenom,CIN,NombreTicket,DateReservation,Etat,ClientId,EvenementId")] Res res)
        {
            if (id != res.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(res);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResExists(res.Id))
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
            ViewData["ClientId"] = new SelectList(_context.Clients, "Id", "Id", res.ClientId);
            ViewData["EvenementId"] = new SelectList(_context.Evenements, "Id", "Description", res.EvenementId);
            return View(res);
        }

        // GET: Res/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Res == null)
            {
                return NotFound();
            }

            var res = await _context.Res
                .Include(r => r.Client)
                .Include(r => r.Evenement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (res == null)
            {
                return NotFound();
            }

            return View(res);
        }

        // POST: Res/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Res == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Res'  is null.");
            }
            var res = await _context.Res.FindAsync(id);
            if (res != null)
            {
                _context.Res.Remove(res);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ResExists(int id)
        {
          return (_context.Res?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
