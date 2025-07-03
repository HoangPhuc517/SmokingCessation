using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class Subscription : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public bool AutoRenewal { get; set; }
        public bool IsActive { get; set; }
        public Guid UserId { get; set; }
        public Guid PlanId { get; set; }

        public User User { get; set; }
        public MembershipPlan Plan { get; set; }
    }
} 