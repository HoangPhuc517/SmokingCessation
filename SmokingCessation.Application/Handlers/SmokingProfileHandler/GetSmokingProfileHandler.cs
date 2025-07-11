
using SmokingCessation.Application.Queries.Feedback;
using SmokingCessation.Application.Queries.SmokingProfile;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;

namespace SmokingCessation.Application.Handlers.SmokingProfileHandler
{
    public class GetSmokingProfileHandler : IRequestHandler<GetSmokingProfileQuery, BaseResponse<SmokingProfileResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IMapper _mapper;
        public GetSmokingProfileHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<BaseResponse<SmokingProfileResponse>> Handle(GetSmokingProfileQuery request, CancellationToken cancellationToken)
        {
            var repo = _unitOfWork.GetRepository<SmokingProfile>();
            var query = repo.Entities
                .FirstOrDefault(c => c.UserId == request.UserId);
            if (query == null) 
            {
                return BaseResponse<SmokingProfileResponse>.OkResponse("User has not created smoking profile");
            }
            var result = _mapper.Map<SmokingProfileResponse>(query);
            return BaseResponse<SmokingProfileResponse>.OkResponse(result, "Get Successful");
        }
    }
}
