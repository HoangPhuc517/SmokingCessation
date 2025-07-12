using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.QuitPlanceDTO
{
    public class CreateQuitPlanWithAI
    {
        public string Reason { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TargetQuitDate { get; set; }
        public int PhraseCount { get; set; }
    }
}
