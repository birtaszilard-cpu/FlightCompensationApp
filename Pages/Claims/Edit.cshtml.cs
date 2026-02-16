using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages.Claims
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Claim Claim { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var claim = await _context.Claims.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (claim == null) return NotFound();

            Claim = claim;
            PopulateDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return Page();
            }

            // atașăm și salvăm
            _context.Attach(Claim).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                bool exists = await _context.Claims.AnyAsync(c => c.Id == Claim.Id);
                if (!exists) return NotFound();
                throw;
            }

            return RedirectToPage("Index");
        }

        private void PopulateDropdowns()
        {
            ViewData["FlightId"] = new SelectList(_context.Flights.AsNoTracking().OrderByDescending(f => f.FlightDate), "Id", "FlightNumber");
            ViewData["ReportedDelayReasonId"] = new SelectList(_context.DelayReasons.AsNoTracking().OrderBy(d => d.Name), "Id", "Name");
        }
    }
}

