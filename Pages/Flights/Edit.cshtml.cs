using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlightCompensationApp.Data;
using FlightCompensationApp.Models;

namespace FlightCompensationApp.Pages_Flights
{
    public class EditModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public EditModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Flight Flight { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight =  await _context.Flights.FirstOrDefaultAsync(m => m.Id == id);
            if (flight == null)
            {
                return NotFound();
            }
            Flight = flight;
           ViewData["ArrivalAirportId"] = new SelectList(_context.Airports, "Id", "City");
           ViewData["DelayReasonId"] = new SelectList(_context.DelayReasons, "Id", "Name");
           ViewData["DepartureAirportId"] = new SelectList(_context.Airports, "Id", "City");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["ArrivalAirportId"] = new SelectList(_context.Airports, "Id", "City");
                ViewData["DepartureAirportId"] = new SelectList(_context.Airports, "Id", "City");
                ViewData["DelayReasonId"] = new SelectList(_context.DelayReasons, "Id", "Name");
                return Page();
            }

            _context.Attach(Flight).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlightExists(Flight.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool FlightExists(int id)
        {
            return _context.Flights.Any(e => e.Id == id);
        }
    }
}
