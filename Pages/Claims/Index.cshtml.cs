using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages.Claims
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Claim> Claims { get; set; } = new List<Claim>();

        public async Task OnGetAsync()
        {
            Claims = await _context.Claims
                .Include(c => c.Flight)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }
    }
}

