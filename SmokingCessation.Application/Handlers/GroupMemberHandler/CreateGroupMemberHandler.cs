using SmokingCessation.Application.Commands.GroupMemberCommand;
using SmokingCessation.Domain.Enums;

namespace SmokingCessation.Application.Handlers.GroupMemberHandler
{
	public class CreateGroupMemberHandler : IRequestHandler<CreateGroupMemberCommand, string>
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		public CreateGroupMemberHandler(IUnitOfWork unitOfWork, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
		}
		public async Task<string> Handle(CreateGroupMemberCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContextService.GetUserId();
				var group = await _unitOfWork.GetRepository<Group>()
				.FirstOrDefaultAsync(g => g.Id == request.GroupId);
				if (group == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, "Group not found");
				}

				var existingMember = await _unitOfWork.GetRepository<GroupMember>()
					.FirstOrDefaultAsync(m => m.GroupId == request.GroupId && m.UserId == userId);
				if (existingMember != null)
				{
					throw new BaseException(StatusCodes.Status400BadRequest, "You are already a member of this group");
				}

				var member = new GroupMember
				{
					GroupId = request.GroupId,
					UserId = userId,
					Role = GroupRoles.Member.ToString()
				};

				await _unitOfWork.GetRepository<GroupMember>().InsertAsync(member);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return SuccessMessages.SuccessMessageJoined;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}
	}
}
