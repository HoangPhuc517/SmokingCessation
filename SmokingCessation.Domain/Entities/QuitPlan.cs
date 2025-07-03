using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class QuitPlan : BaseEntity
    {
        public string Reason { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TargetQuitDate { get; set; }
        public int SuccessRate { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; }
        public ICollection<QuitPlanPhrase> QuitPlanPhrases { get; set; }
    }
} 