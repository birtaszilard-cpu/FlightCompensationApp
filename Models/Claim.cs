using System.ComponentModel.DataAnnotations;

namespace FlightCompensationApp.Models
{
    public enum ClaimStatus
    {
        Submitted = 1,
        AutoValidated = 2,
        PendingVerification = 3,
        RejectedAuto = 4
    }

    public class Claim
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string PassengerFullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string PassengerEmail { get; set; } = string.Empty;

        [Required]
        public int FlightId { get; set; }
        public Flight? Flight { get; set; }

        [Range(0, 20000)]
        public int ReportedDelayMinutes { get; set; }

        public bool ReportedCancelled { get; set; }

        public int? ReportedDelayReasonId { get; set; }
        public DelayReason? ReportedDelayReason { get; set; }

        [Range(0, 10000)]
        public int CalculatedCompensationEur { get; set; }
        public bool IsEligible { get; set; }

        [StringLength(500)]
        public string? DecisionMessage { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

