
using SmokingCessation.Application.Commands.SmokingProfile;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;

namespace SmokingCessation.Application.Handlers.SmokingProfileHandler
{
    public class CreateSmokingProfileHandler : IRequestHandler<CreateSmokingProfileCommand, SmokingProfileResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;     
        public CreateSmokingProfileHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<SmokingProfileResponse> Handle(CreateSmokingProfileCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var smokingProfile = _mapper.Map<SmokingProfile>(request.CreateSmokingDto);
                var user = _unitOfWork.GetRepository<User>().Entities.FirstOrDefault(c => c.Id == request.UserId);
                if (user != null)
                {
                    smokingProfile.User = user;
                    //smokingProfile.UserId = request.UserId;
                    smokingProfile.CreatedBy = user.FirstName;
                } // CurrentUserID
                if (smokingProfile == null) throw new BaseException(StatusCodes.Status400BadRequest, ErrorMessages.ErrorMessageObjectNull);

                await _unitOfWork.GetRepository<SmokingProfile>().InsertAsync(smokingProfile);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                var response = _mapper.Map<SmokingProfileResponse>(smokingProfile);
                return response;
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
