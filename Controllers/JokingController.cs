using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JokesApp.Models;
using JokingApp.Data;
using Microsoft.AspNetCore.Authorization;//for authorizing to accessing the cntrller

namespace JokesApp.Controllers
{
    public class JokingController : Controller
    {
        private readonly JokesAppContext _context;

        public JokingController(JokesAppContext context)
        {
            _context = context;
        }

        // GET: Joking
        public async Task<IActionResult> Index()
        {
            return View(await _context.Joking.ToListAsync());
        }

        // GET: Joking/ShowSearchForm
        public async Task<IActionResult> ShowSearchForm()
        {
            return View();
        }
        // Post: Joking/ShowSearchResult
        public async Task<IActionResult> ShowSearchResult(string SearchPhrase)
        {
            return View("index", await _context.Joking.Where(j=>j.JokeQuestion.Contains(SearchPhrase)).ToListAsync());
        }

        // GET: Joking/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joking = await _context.Joking
                .FirstOrDefaultAsync(m => m.Id == id);
            if (joking == null)
            {
                return NotFound();
            }

            return View(joking);
        }

        // GET: Joking/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Joking/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]//this allow http request
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,JokeQuestion,JokeAnswer")] Joking joking)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joking);
        }

        // GET: Joking/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joking = await _context.Joking.FindAsync(id);
            if (joking == null)
            {
                return NotFound();
            }
            return View(joking);
        }

        // POST: Joking/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,JokeQuestion,JokeAnswer")] Joking joking)
        {
            if (id != joking.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokingExists(joking.Id))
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
            return View(joking);
        }

        // GET: Joking/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joking = await _context.Joking
                .FirstOrDefaultAsync(m => m.Id == id);
            if (joking == null)
            {
                return NotFound();
            }

            return View(joking);
        }

        // POST: Joking/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joking = await _context.Joking.FindAsync(id);
            if (joking != null)
            {
                _context.Joking.Remove(joking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JokingExists(int id)
        {
            return _context.Joking.Any(e => e.Id == id);
        }
    }
}
