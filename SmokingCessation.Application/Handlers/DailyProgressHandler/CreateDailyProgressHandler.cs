using SmokingCessation.Application.Commands.DailyProgress;
using SmokingCessation.Domain.DTOs.DailyProgressDTO;
using SmokingCessation.Domain.DTOs.SmokingProfileDTO;
using SmokingCessation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers.DailyProgressHandler
{
    public class CreateDailyProgressHandler : IRequestHandler<CreateDailyProgressCommand, BaseResponse<DailyProgressResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateDailyProgressHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<DailyProgressResponse>> Handle(CreateDailyProgressCommand request, CancellationToken cancellationToken)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                var profileRepo = _unitOfWork.GetRepository<SmokingProfile>();           
                var createDailyProgress = _mapper.Map<DailyProgress>(request.CreateDailyProgressDto);
                var user = _unitOfWork.GetRepository<User>().Entities.Include(c => c.SmokingProfile).FirstOrDefault(c => c.Id == request.UserId);
                if (user != null)
                {
                    createDailyProgress.User = user;
                    createDailyProgress.CreatedBy = user.FirstName;
                    if (user.SmokingProfile == null)
                    {                       
                        return BaseResponse<DailyProgressResponse>.FailResponse("You need to add your smoking profile before submit daily progress");
                    }
                } 
                if (createDailyProgress == null) return BaseResponse<DailyProgressResponse>.FailResponse("Mapping fail or object is null");
                //tính tiền tiết kiệm
                var pricePerStick = user.SmokingProfile.CigarettePrice / user.SmokingProfile.CigarettesPerPack;
                var saved = pricePerStick * (user.SmokingProfile.CigarettesPerDay - request.CreateDailyProgressDto.CigarettesSmoked);
                //if (saved < 0) saved = 0;
                createDailyProgress.MoneySaved = saved;
                user.SurveyCompleted = true;
                await _unitOfWork.GetRepository<DailyProgress>().InsertAsync(createDailyProgress);
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                var response = _mapper.Map<DailyProgressResponse>(createDailyProgress);
                return BaseResponse<DailyProgressResponse>.OkResponse(response, "Created successfully");
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }
    }
}
