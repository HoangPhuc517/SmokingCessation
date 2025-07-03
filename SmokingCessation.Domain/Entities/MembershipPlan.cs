using SmokingCessation.Domain.Base;
using System;
using System.Collections.Generic;

namespace SmokingCessation.Domain.Entities
{
    public class MembershipPlan : BaseEntity
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public string? Features { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; }
    }
} 