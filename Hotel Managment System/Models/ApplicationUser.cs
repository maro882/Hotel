using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Hotel_Managment_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "please enter the name")]
        [MaxLength(100,ErrorMessage ="Max length is 100 ")]
        public string FullName { get; set; }
        public ICollection<Reservation> Reservations { get; set; }
    }
}
