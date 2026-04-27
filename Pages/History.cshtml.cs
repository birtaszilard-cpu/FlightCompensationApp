using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages
{
    public class HistoryModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public HistoryModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CheckHistory>
    HistoryList
        { get; set; } = new List<CheckHistory>
        ();

        public async Task OnGetAsync()
        {
            HistoryList = await _context.CheckHistories
            .OrderByDescending(h => h.CheckedAt)
            .ToListAsync();
        }
    }
}

