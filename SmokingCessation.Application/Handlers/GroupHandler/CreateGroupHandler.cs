using SmokingCessation.Application.Commands.GroupCommand;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class CreateGroupHandler : IRequestHandler<CreateGroupCommand, string>
	{

		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUserContextService _userContextService;
		public CreateGroupHandler(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_userContextService = userContextService;
		}
		public async Task<string> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
		{
			try
			{
				var group = _mapper.Map<Group>(request.CreateGroupDTO);

				group.CreateBy = _userContextService.GetUserId();
			
				await _unitOfWork.GetRepository<Group>().InsertAsync(group);
				await _unitOfWork.SaveAsync();

				return SuccessMessages.SuccessMessageCreate;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
