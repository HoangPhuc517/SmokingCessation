using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.QuitPlan
{
    public class GetQuitPlanPhraseCurrentQuery : IRequest<List<QuitPlanPhraseResponse>>
    {
        public GetQuitPlanPhraseCurrentQuery() { }
    }
}
