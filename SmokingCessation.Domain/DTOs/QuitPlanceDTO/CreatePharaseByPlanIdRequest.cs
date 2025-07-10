using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.QuitPlanceDTO
{
    public class CreatePharaseByPlanIdRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int PhaseNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CigarettesPerDay { get; set; }
        public Guid QuitPlanId { get; set; }
    }
}
