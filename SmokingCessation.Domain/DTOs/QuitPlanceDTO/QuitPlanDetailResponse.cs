using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.QuitPlanceDTO
{
    public class QuitPlanDetailResponse
    {
        public Guid Id { get; set; }
        public DateTimeOffset CreatedTime { get; set; }
        public string Reason { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime TargetQuitDate { get; set; }
        public int PhraseCount { get; set; }
        public ICollection<QuitPlanPhraseResponse> QuitPlanPhrases { get; set; } = new List<QuitPlanPhraseResponse>();
    }

}
