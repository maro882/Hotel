using System.ComponentModel.DataAnnotations;

namespace Hotel_Managment_System.Dtos.req
{
    public class SignInDto
    {

        [Required(ErrorMessage = "please enter your email")]
        public string Email { get; set; }
        [Required(ErrorMessage = "please enter your password")]
        public string Password { get; set; }
    }
}
