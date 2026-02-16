using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Models
{
    public class DelayReason
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        public bool IsExtraordinary { get; set; }
    }
}

