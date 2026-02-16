using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages.Claims
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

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
    }
}

