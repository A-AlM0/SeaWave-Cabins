using System.ComponentModel.DataAnnotations;

namespace SmartBeachCabins.Models
{
    public class Cabin
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(1, 100000)]
        public decimal PricePerDay { get; set; }

        public int Capacity { get; set; }

        public string? ImageUrl { get; set; }

        public string? LocationUrl { get; set; }  

        public bool IsAvailable { get; set; } = true;

        // Navigation
        public ICollection<Booking>? Bookings { get; set; }
    }
}