using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Domain.DTOs.AuthenDTO
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Required")]
        public string Password { get; set; }
    }
}
