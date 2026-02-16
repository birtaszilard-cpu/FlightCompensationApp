using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_DelayReasons
{
    public class CreateModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public CreateModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public DelayReason DelayReason { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.DelayReasons.Add(DelayReason);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
