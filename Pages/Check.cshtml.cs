using FlightCompensationApp.Data;
using FlightCompensationApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Pages
{
    public class CheckModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CheckModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required]
        [RegularExpression("^[A-Z]{3}$", ErrorMessage = "IATA must be 3 uppercase letters")]
        public string DepartureAirport { get; set; }

        [BindProperty]
        [Required]
        [RegularExpression("^[A-Z]{3}$", ErrorMessage = "IATA must be 3 uppercase letters")]
        public string ArrivalAirport { get; set; }

        [BindProperty]
        [Required]
        [RegularExpression("^[0-9]{3,4}$", ErrorMessage = "Flight number must be 3-4 digits")]
        public string FlightNumber { get; set; }

        [BindProperty]
        public DateTime FlightDate { get; set; }

        [BindProperty]
        [Required]
        public string IssueType { get; set; } // delay / cancelled

        [BindProperty]
        [Range(0, 2000)]
        public int? DelayMinutesInput { get; set; }

        [BindProperty]
        [Required]
        public string DelayReasonInput { get; set; }

        public string? ResultMessage { get; set; }
        public bool IsEligible { get; set; }

        public void OnGet()
        {
            FlightDate = new DateTime(2013, 1, 1);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            bool isCancelled = IssueType == "cancelled";
            int delayMinutes = DelayMinutesInput ?? 0;

            bool isExtraordinary =
                DelayReasonInput == "Weather conditions" ||
                DelayReasonInput == "Strike" ||
                DelayReasonInput == "ATC slots";

            if (!isCancelled && delayMinutes < 180)
            {
                IsEligible = false;
                ResultMessage = "We regret to inform you that you are not entitled to compensation. According to EC261/2004, delays under 3 hours are not eligible.";

                SaveHistory(false, 0);
                return Page();
            }

            if (isExtraordinary)
            {
                IsEligible = false;
                ResultMessage = $"We regret to inform you that you are not entitled to compensation. According to EC261/2004, the airline is not obliged to compensate you if the disruption was caused by {DelayReasonInput.ToLower()}.";

                SaveHistory(false, 0);
                return Page();
            }

            ResultMessage = "Checking your flight in our database...";
            await Task.Delay(1000);

            var flight = _context.Flights
                .FirstOrDefault(f =>
                    f.FlightNumber.Trim() == FlightNumber.Trim()
                    && f.FlightDate.Date == FlightDate.Date);

            if (flight == null)
            {
                IsEligible = false;
                ResultMessage = "Flight not found in our database.";

                SaveHistory(false, 0);
                return Page();
            }

            int realDelay = flight.DelayMinutes ?? 0;
            int distance = flight.DistanceKm;

            int compensation =
                distance <= 1500 ? 250 :
                distance <= 3500 ? 400 : 600;

            IsEligible = true;

            ResultMessage =
                $"According to our records, your flight from {DepartureAirport} to {ArrivalAirport} was delayed by {realDelay} minutes. " +
                $"You are entitled to a compensation of {compensation} EUR, based on a distance of {distance} km.";

            SaveHistory(true, compensation);

            return Page();
        }

        private void SaveHistory(bool isEligible, int compensation)
        {
            var history = new CheckHistory
            {
                FlightNumber = FlightNumber,
                FlightDate = FlightDate,
                DepartureAirport = DepartureAirport,
                ArrivalAirport = ArrivalAirport,
                IsEligible = isEligible,
                Compensation = compensation
            };

            _context.CheckHistories.Add(history);
            _context.SaveChanges();
        }
    }
}