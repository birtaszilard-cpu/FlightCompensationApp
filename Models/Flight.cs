using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Models
{
    public class Flight
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime FlightDate { get; set; }


        [Display(Name = "Departure Airport")]
        public int? DepartureAirportId { get; set; }
        public Airport? DepartureAirport { get; set; }

        [Display(Name = "Arrival Airport")]
        public int? ArrivalAirportId { get; set; }
        public Airport? ArrivalAirport { get; set; }

        [Range(0, 2000)]
        [Display(Name = "Delay Minutes")]
        public int? DelayMinutes { get; set; }

        [Display(Name = "Cancelled")]
        public bool IsCancelled { get; set; }


        [Display(Name = "Delay Reason")]
        public int? DelayReasonId { get; set; }
        public DelayReason? DelayReason { get; set; }

        [Range(0, 20000)]
        [Display(Name = "Distance (km)")]
        public int DistanceKm { get; set; }
    }
}