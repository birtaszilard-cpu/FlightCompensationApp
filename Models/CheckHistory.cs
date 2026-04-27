using System;
using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Models
{
    public class CheckHistory
    {
        public int Id { get; set; }

        [Required]
        public string FlightNumber { get; set; } = string.Empty;

        public DateTime FlightDate { get; set; }

        [Required]
        public string DepartureAirport { get; set; } = string.Empty;

        [Required]
        public string ArrivalAirport { get; set; } = string.Empty;

        public bool IsEligible { get; set; }

        public int Compensation { get; set; }

        public DateTime CheckedAt { get; set; } = DateTime.Now;
    }
}
