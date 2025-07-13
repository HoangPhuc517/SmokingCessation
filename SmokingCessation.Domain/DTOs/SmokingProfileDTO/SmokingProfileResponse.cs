
using SmokingCessation.Domain.Store;
using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Domain.DTOs.SmokingProfileDTO
{
    public class SmokingProfileResponse
    {
        public Guid Id { get; set; }
        public int CigarettesPerDay { get; set; }
        public decimal CigarettePrice { get; set; }
        public int CigarettesPerPack { get; set; }
        public int SmokingYears { get; set; }
        public decimal Nicotine { get; set; }
        public string SmokingTriggers { get; set; }
        public int QuitAttempts { get; set; }
        public string? HealthConcerns { get; set; }
        public DateTimeOffset CreatedTime { get; set; }  
    }
    public class CreateSmokingProfile
    {
        [Required(ErrorMessage = "CigarettesPerDay is required.")]
        [Range(1, 100, ErrorMessage = "CigarettesPerDay must be between 1 and 100.")]
        public int CigarettesPerDay { get; set; }

        [Required(ErrorMessage = "CigarettePrice is required.")]
        [Range(10000, 100000, ErrorMessage = "CigarettePrice must be a positive value.")]
        public decimal CigarettePrice { get; set; }

        [Required(ErrorMessage = "CigarettesPerPack is required.")]
        [Range(1, 100, ErrorMessage = "CigarettesPerPack must be between 1 and 100.")]
        public int CigarettesPerPack { get; set; }

        [Required(ErrorMessage = "SmokingYears is required.")]
        [Range(0, 100, ErrorMessage = "SmokingYears must be between 0 and 100.")]
        public int SmokingYears { get; set; }

        [Required(ErrorMessage = "Nicotine is required.")]
        [Range(0.01, 500, ErrorMessage = "Nicotine must be a positive value.")]
        public decimal Nicotine { get; set; }

        [Required(ErrorMessage = "SmokingTriggers is required.")]
        [MaxLength(500, ErrorMessage = "SmokingTriggers cannot exceed 500 characters.")]
        public string SmokingTriggers { get; set; }

        [Required(ErrorMessage = "QuitAttempts is required.")]
        [Range(0, 100, ErrorMessage = "QuitAttempts must be between 0 and 100.")]
        public int QuitAttempts { get; set; }

        [MaxLength(500, ErrorMessage = "HealthConcerns cannot exceed 500 characters.")]
        public string? HealthConcerns { get; set; }
    }

    public class UpdateSmokingProfile
    {
        [Range(1, 100, ErrorMessage = "CigarettesPerDay must be between 1 and 100.")]
        public int? CigarettesPerDay { get; set; }

        [Range(10000, 100000, ErrorMessage = "CigarettePrice must be a positive value.")]
        public decimal? CigarettePrice { get; set; }

        [Range(1, 100, ErrorMessage = "CigarettesPerPack must be between 1 and 100.")]
        public int? CigarettesPerPack { get; set; }

        [Range(0, 100, ErrorMessage = "SmokingYears must be between 0 and 100.")]
        public int? SmokingYears { get; set; }

        [Range(0.01, 500, ErrorMessage = "Nicotine must be a positive value.")]
        public decimal? Nicotine { get; set; }

        [MaxLength(500, ErrorMessage = "SmokingTriggers cannot exceed 500 characters.")]
        [MinLength(1, ErrorMessage = "SmokingTriggers cannot be empty.")]
        public string? SmokingTriggers { get; set; }

        [Range(0, 100, ErrorMessage = "QuitAttempts must be between 0 and 100.")]
        public int? QuitAttempts { get; set; }

        [MaxLength(500, ErrorMessage = "HealthConcerns cannot exceed 500 characters.")]
        public string? HealthConcerns { get; set; }
    }
}
