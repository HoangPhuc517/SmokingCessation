using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.QuitPlanceDTO
{
    public class CreateQuitPlanceRequest
    {
        public string Reason { get; set; }
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime TargetQuitDate { get; set; }
        public ICollection<CreateQuitPlanPhraseRequest>? QuitPlanPhrases { get; set; } = new List<CreateQuitPlanPhraseRequest>();
    }

    public class CreateQuitPlanPhraseRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int PhaseNumber { get; set; }
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
        public int CigarettesPerDay { get; set; }
    }
}
