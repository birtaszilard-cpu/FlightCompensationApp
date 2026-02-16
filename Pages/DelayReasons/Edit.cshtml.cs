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

namespace FlightCompensationApp.Pages_DelayReasons
{
    public class EditModel : PageModel
    {
        private readonly FlightCompensationApp.Data.ApplicationDbContext _context;

        public EditModel(FlightCompensationApp.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DelayReason DelayReason { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delayreason =  await _context.DelayReasons.FirstOrDefaultAsync(m => m.Id == id);
            if (delayreason == null)
            {
                return NotFound();
            }
            DelayReason = delayreason;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(DelayReason).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DelayReasonExists(DelayReason.Id))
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

        private bool DelayReasonExists(int id)
        {
            return _context.DelayReasons.Any(e => e.Id == id);
        }
    }
}
