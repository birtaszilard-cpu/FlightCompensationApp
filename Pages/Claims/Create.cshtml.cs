using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FlightCompensationApp.Pages.Claims
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Claim Claim { get; set; } = new Claim();

        public IActionResult OnGet()
        {
            PopulateDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return Page();
            }

            // 1) Luăm zborul selectat + datele “oficiale”
            var flight = await _context.Flights
                .Include(f => f.DepartureAirport)
                .Include(f => f.ArrivalAirport)
                .Include(f => f.DelayReason)
                .FirstOrDefaultAsync(f => f.Id == Claim.FlightId);

            if (flight == null)
            {
                ModelState.AddModelError(string.Empty, "Flight not found.");
                PopulateDropdowns();
                return Page();
            }

            // 2) Auto-validare: comparăm “reported” cu “official”
            bool matchesCancelled = Claim.ReportedCancelled == flight.IsCancelled;

            // dacă flight.DelayMinutes e null, considerăm 0 ca să putem compara
            int officialDelay = flight.DelayMinutes ?? 0;
            bool matchesDelay = Claim.ReportedDelayMinutes == officialDelay;

            bool matchesReason =
                (Claim.ReportedDelayReasonId == null && flight.DelayReasonId == null) ||
                (Claim.ReportedDelayReasonId != null && flight.DelayReasonId != null &&
                 Claim.ReportedDelayReasonId == flight.DelayReasonId);

            bool autoValidated = matchesCancelled && matchesDelay && matchesReason;

            Claim.Status = autoValidated ? ClaimStatus.AutoValidated : ClaimStatus.PendingVerification;

            // 3) Calcul compensație (simplificat – după regulile “distance buckets”)
            //    Plătim doar dacă: (a) cancelled OR (b) delay >= 180 minute
            //    (poți rafina ulterior cu excepții / extraordinary circumstances)
            bool eligible = flight.IsCancelled || officialDelay >= 180;

            if (!eligible)
            {
                Claim.CalculatedCompensationEur = 0;
            }
            else
            {
                // bucket după distanță
                int distance = flight.DistanceKm;

                if (distance <= 1500)
                    Claim.CalculatedCompensationEur = 250;
                else if (distance <= 3500)
                    Claim.CalculatedCompensationEur = 400;
                else
                    Claim.CalculatedCompensationEur = 600;
            }

            // 4) Salvăm
            _context.Claims.Add(Claim);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private void PopulateDropdowns()
        {
            // util: afișăm în dropdown un text mai descriptiv decât doar FlightNumber
            ViewData["FlightId"] = new SelectList(
                _context.Flights.AsNoTracking().OrderByDescending(f => f.FlightDate),
                "Id",
                "FlightNumber"
            );

            ViewData["ReportedDelayReasonId"] = new SelectList(
                _context.DelayReasons.AsNoTracking().OrderBy(d => d.Name),
                "Id",
                "Name"
            );
        }
    }
}


