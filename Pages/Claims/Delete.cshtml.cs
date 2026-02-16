using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages.Claims
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Claim Claim { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var claim = await _context.Claims
                .Include(c => c.Flight)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null) return NotFound();

            Claim = claim;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = await _context.Claims.FindAsync(Claim.Id);
            if (claim == null) return NotFound();

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
