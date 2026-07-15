using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBeachCabins.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int CabinId { get; set; }

        [ForeignKey("CabinId")]
        public Cabin? Cabin { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Confirmed"; // Confirmed, Cancelled
    }
}