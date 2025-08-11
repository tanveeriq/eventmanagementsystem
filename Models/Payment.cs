using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [ForeignKey("EventAttendeeRegistration")]
        public int RegistrationId { get; set; }
        public EventAttendeeRegistration EventAttendeeRegistration { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required, StringLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [StringLength(100)]
        public string TransactionId { get; set; }

        [Required]
        public string Status { get; set; } // Success, Failed, Pending
    }
} 