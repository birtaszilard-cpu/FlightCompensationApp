using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_Flights
{
    public class IndexModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public IndexModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Flight> Flight { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Flight = await _context.Flights
                .Include(f => f.ArrivalAirport)
                .Include(f => f.DelayReason)
                .Include(f => f.DepartureAirport).ToListAsync();
        }
    }
}
