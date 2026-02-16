using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_Flights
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
        ViewData["ArrivalAirportId"] = new SelectList(_context.Airports, "Id", "City");
        ViewData["DelayReasonId"] = new SelectList(_context.DelayReasons, "Id", "Name");
        ViewData["DepartureAirportId"] = new SelectList(_context.Airports, "Id", "City");
            return Page();
        }

        [BindProperty]
        public Flight Flight { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ArrivalAirportId"] = new SelectList(_context.Airports, "Id", "City");
                ViewData["DepartureAirportId"] = new SelectList(_context.Airports, "Id", "City");
                ViewData["DelayReasonId"] = new SelectList(_context.DelayReasons, "Id", "Name");
                return Page();
            }

            _context.Flights.Add(Flight);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
