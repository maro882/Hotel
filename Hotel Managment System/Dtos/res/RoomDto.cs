using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Hotel_Managment_System.Dtos.res
{
    public class RoomDto
    {
        
        public string RoomNumber { get; set; }
        public string? Description { get; set; }
        public decimal PricePerNight { get; set; }
    }
}
