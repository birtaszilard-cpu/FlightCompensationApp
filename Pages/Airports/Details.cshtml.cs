using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_Airports
{
    public class DetailsModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public DetailsModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Airport Airport { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var airport = await _context.Airports.FirstOrDefaultAsync(m => m.Id == id);
            if (airport == null)
            {
                return NotFound();
            }
            else
            {
                Airport = airport;
            }
            return Page();
        }
    }
}
