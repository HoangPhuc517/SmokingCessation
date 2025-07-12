using System.ComponentModel.DataAnnotations;

namespace SmokingCessation.Domain.DTOs.DailyProgressDTO
{
    public class DailyProgressResponse
    {
        public Guid Id { get; set; }
        public int CigarettesSmoked { get; set; }
        public string? HealthStatus { get; set; }
        public decimal MoneySaved { get; set; }
        public int MoodRating { get; set; }
        public int CravingRating { get; set; }
        public string? Triggers { get; set; }
        public DateTime StartDate { get; set; }
        public string? Note { get; set; }
        public Guid UserId { get; set; }
    }
    public class CreateDailyProgress
    {
        [Required]
        [Range(0, 100)]
        public int CigarettesSmoked { get; set; }

        [MaxLength(255)]
        public string? HealthStatus { get; set; }

        [Required]
        [Range(1, 5)]
        public int MoodRating { get; set; }

        [Required]
        [Range(1, 5)]
        public int CravingRating { get; set; }

        [MaxLength(255)]
        public string? Triggers { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }
    }
    public class DailyProgressStatisticResponse
    {
        public int TotalDaysTracked { get; set; }
        public int SmokeFreeDays { get; set; }
        public decimal TotalMoneySaved { get; set; }
        public double AverageMood { get; set; }
        public double AverageCraving { get; set; }
    }
}
