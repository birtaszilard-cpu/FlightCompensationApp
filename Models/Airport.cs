using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Models
{
    public class Airport
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(3, MinimumLength = 3)]
        public string IATACode { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Country { get; set; } = string.Empty;
    }
}

