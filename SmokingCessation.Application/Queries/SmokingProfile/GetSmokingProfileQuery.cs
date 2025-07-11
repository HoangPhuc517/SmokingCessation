using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.SmokingProfile
{
    public class GetSmokingProfileQuery : IRequest<BaseResponse<SmokingProfileResponse>>
    {
        public Guid UserId { get; set; }
        public GetSmokingProfileQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
