using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_DelayReasons
{
    public class DetailsModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public DetailsModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public DelayReason DelayReason { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delayreason = await _context.DelayReasons.FirstOrDefaultAsync(m => m.Id == id);
            if (delayreason == null)
            {
                return NotFound();
            }
            else
            {
                DelayReason = delayreason;
            }
            return Page();
        }
    }
}
