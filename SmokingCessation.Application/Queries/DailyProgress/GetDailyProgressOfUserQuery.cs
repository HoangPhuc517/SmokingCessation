using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.Specifications.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.DailyProgress
{
    public class GetDailyProgressOfUserQuery : IRequest<BaseResponse<BasePaginatedList<DailyProgressResponse>>>
    {
        public BaseSpecification BaseSpecification { get; set; }
        public Guid UserId { get; set; }
        public GetDailyProgressOfUserQuery(BaseSpecification baseSpecification, Guid userId) 
        {
            BaseSpecification = baseSpecification;
            UserId = userId;
        }
    }
}
