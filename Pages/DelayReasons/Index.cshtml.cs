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
    public class IndexModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public IndexModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<DelayReason> DelayReason { get;set; } = default!;

        public async Task OnGetAsync()
        {
            DelayReason = await _context.DelayReasons.ToListAsync();
        }
    }
}
