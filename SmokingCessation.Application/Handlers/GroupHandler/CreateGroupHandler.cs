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
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContextService.GetUserId();
				var userRole = _userContextService.GetUserRole();

				if (userRole == RoleEnum.Member.ToString())
				{
					throw new BaseException(StatusCodes.Status403Forbidden, "You are not allowed to create a group");
				}

				var group = _mapper.Map<Group>(request.CreateGroupDTO);
				group.CreateBy = userId;

				await _unitOfWork.GetRepository<Group>().InsertAsync(group);

				var member = new GroupMember
				{
					GroupId = group.Id,
					UserId = userId,
					Role = GroupRoles.Member.ToString()
				};
			
				await _unitOfWork.GetRepository<GroupMember>().InsertAsync(member);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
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
