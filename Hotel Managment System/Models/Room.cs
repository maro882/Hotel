using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_Managment_System.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Room number is required.")]
        [StringLength(10)]
        public string RoomNumber { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10,000.")]
        [Column(TypeName = "decimal(18,2)")] 
        public decimal PricePerNight { get; set; }

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}