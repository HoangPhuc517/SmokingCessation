using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.QuitPlan
{
    public class GetAllQuitPlanPhraseQuery : IRequest<BasePaginatedList<QuitPlanPhraseResponse>>
    {
        public Guid Id { get; set; }
        public BaseInputPaging Paging { get; set; }
        public GetAllQuitPlanPhraseQuery(Guid id, BaseInputPaging paging)
        {
            Id = id;
            Paging = paging;
        }
    }
}
