using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.QuitPlanceDTO
{
    public class QuitPlanPhraseResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int PhaseNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CigarettesPerDay { get; set; }
    }
}
