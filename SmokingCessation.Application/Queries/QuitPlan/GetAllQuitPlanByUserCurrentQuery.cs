using SmokingCessation.Application.Handlers.QuitPlanHandler;
using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.QuitPlan
{
    public class GetAllQuitPlanByUserCurrentQuery : IRequest<BasePaginatedList<QuitPlanResponse>>
    {
        public BaseInputPaging Paging { get; set; }
        public GetAllQuitPlanByUserCurrentQuery(BaseInputPaging paging)
        {
            Paging = paging;
        }
    }
}
