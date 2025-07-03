using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class QuitPlanPhrase : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int PhaseNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CigarettesPerDay { get; set; }
        public Guid QuitPlanId { get; set; }

        public QuitPlan QuitPlan { get; set; }
    }
} 