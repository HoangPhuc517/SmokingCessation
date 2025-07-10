using SmokingCessation.Domain.DTOs.QuitPlanceDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.QuitPlan
{
    public class GetQuitPlanByIdQuery : IRequest<QuitPlanDetailResponse>
    {
        public Guid Id { get; set; }
        public GetQuitPlanByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
