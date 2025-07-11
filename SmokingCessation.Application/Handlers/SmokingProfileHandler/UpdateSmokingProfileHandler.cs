using SmokingCessation.Application.Commands.SmokingProfile;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;

namespace SmokingCessation.Application.Handlers.SmokingProfileHandler
{
    public class UpdateSmokingProfileHandler : IRequestHandler<UpdateSmokingProfileCommand, SmokingProfileResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateSmokingProfileHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<SmokingProfileResponse> Handle(UpdateSmokingProfileCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var repository = _unitOfWork.GetRepository<SmokingProfile>();
                var updateSmoking = await repository.Entities.Include(c => c.User).FirstOrDefaultAsync(c => c.Id == request.SmokinProfileId);

                if (updateSmoking == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Smoking not found.");

                var user = _unitOfWork.GetRepository<User>().Entities.FirstOrDefault(c => c.Id == request.UserId);
                if (user == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "User not found.");

                bool isChanged = false;

                var data = request.Command;

                if (data.CigarettesPerDay.HasValue && updateSmoking.CigarettesPerDay != data.CigarettesPerDay.Value)
                {
                    updateSmoking.CigarettesPerDay = data.CigarettesPerDay.Value;
                    isChanged = true;
                }

                if (data.CigarettePrice.HasValue && updateSmoking.CigarettePrice != data.CigarettePrice.Value)
                {
                    updateSmoking.CigarettePrice = data.CigarettePrice.Value;
                    isChanged = true;
                }

                if (data.CigarettesPerPack.HasValue && updateSmoking.CigarettesPerPack != data.CigarettesPerPack.Value)
                {
                    updateSmoking.CigarettesPerPack = data.CigarettesPerPack.Value;
                    isChanged = true;
                }

                if (data.SmokingYears.HasValue && updateSmoking.SmokingYears != data.SmokingYears.Value)
                {
                    updateSmoking.SmokingYears = data.SmokingYears.Value;
                    isChanged = true;
                }

                if (!string.IsNullOrEmpty(data.Nicotine) && updateSmoking.Nicotine != data.Nicotine)
                {
                    updateSmoking.Nicotine = data.Nicotine;
                    isChanged = true;
                }

                if (!string.IsNullOrEmpty(data.SmokingTriggers) && updateSmoking.SmokingTriggers != data.SmokingTriggers)
                {
                    updateSmoking.SmokingTriggers = data.SmokingTriggers;
                    isChanged = true;
                }

                if (data.QuitAttempts.HasValue && updateSmoking.QuitAttempts != data.QuitAttempts.Value)
                {
                    updateSmoking.QuitAttempts = data.QuitAttempts.Value;
                    isChanged = true;
                }

                if (!string.IsNullOrEmpty(data.HealthConcerns) && updateSmoking.HealthConcerns != data.HealthConcerns)
                {
                    updateSmoking.HealthConcerns = data.HealthConcerns;
                    isChanged = true;
                }

                if (isChanged)
                {
                    updateSmoking.LastUpdatedBy = user.FirstName;
                    updateSmoking.LastUpdatedTime = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));

                    await repository.UpdateAsync(updateSmoking);
                    await _unitOfWork.SaveAsync();
                    _unitOfWork.CommitTransaction();
                }
                else
                {
                    _unitOfWork.RollBack();
                }

                var response = _mapper.Map<SmokingProfileResponse>(updateSmoking); 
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
