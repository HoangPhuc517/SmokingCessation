using SmokingCessation.Domain.Enums;
using SmokingCessation.Domain.Store;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.AuthenDTO
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = ErrorMessages.ErrorMessageFirstNameRequired)]
        [MinLength(2, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
        [MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.ErrorMessageLastNameRequired)]
        [MinLength(2, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
        [MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageInvalidNameLength)]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.ErrorMessageEmailRequired)]
        [EmailAddress(ErrorMessage = ErrorMessages.ErrorMessageInvalidEmailFormat)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.ErrorMessagePhoneRequired)]
        [Phone(ErrorMessage = ErrorMessages.ErrorMessageInvalidPhoneFormat)]
        [RegularExpression(@"^0([0-9]{9})$", ErrorMessage = ErrorMessages.ErrorMessageInvalidPhoneFormat)]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = ErrorMessages.ErrorMessagePasswordRequired)]
        [MinLength(8, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        [MaxLength(50, ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*[\W_]).{8,}$", ErrorMessage = ErrorMessages.ErrorMessageWeakPassword)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format!")]
        public DateTime DOB { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public GenderEnum Gender { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public RoleEnum Role { get; set; }
    }
}
