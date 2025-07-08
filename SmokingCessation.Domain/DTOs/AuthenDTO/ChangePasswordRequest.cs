using SmokingCessation.Domain.Store;
using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Domain.DTOs.AuthenDTO
{
    public class ChangePasswordRequest
    {
        [Required(ErrorMessage = ErrorMessages.ErrorMessagePasswordRequired)]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = ErrorMessages.ErrorMessagePasswordRequired)]
        [MinLength(8, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        [MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[\W_]).{8,}$", ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = ErrorMessages.ErrorMessagePasswordRequired)]
        [Compare("NewPassword", ErrorMessage = ErrorMessages.ErrorMessageIncorrectConfirm)]
        public string ConfirmNewPassword { get; set; }
    }
}
