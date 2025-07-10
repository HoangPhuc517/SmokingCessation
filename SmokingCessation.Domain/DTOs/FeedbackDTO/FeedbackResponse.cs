using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.FeedbackDTO
{
    public class FeedbackResponse
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public Guid UserId { get; set; }
        public string Fullname { get; set; }
        public string AvatarUrl { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
    }
    public class CreateFeedbackDto
    {
        public int Rating { get; set; }
        [StringLength(500)]
        public string? Comment { get; set; }
        public Guid UserId { get; set; }
    }
    public class UpdateFeedbackDto
    {
        public int Rating { get; set; }
        [StringLength(500)]
        public string? Comment { get; set; }
        public Guid UserId { get; set; }
    }
}
