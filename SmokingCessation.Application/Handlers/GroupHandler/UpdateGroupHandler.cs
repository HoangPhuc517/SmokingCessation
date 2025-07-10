using SmokingCessation.Application.Commands.GroupCommand;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class UpdateGroupHandler(IUnitOfWork _unitOfWork, IUserContextService _userContext) : IRequestHandler<UpdateGroupCommand, Unit>
	{
		public async Task<Unit> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
		{
			try
			{
				var group = await _unitOfWork.GetRepository<Group>().GetByIdAsync(request.id);

				if (group == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
				}

				if (group.Id != _userContext.GetUserId() && _userContext.GetUserRole() != RoleNames.Admin)
				{
					throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
				}


				group.Name = request.groupDTO.Name;
				group.Description = request.groupDTO.Description;
				group.IsPublic = request.groupDTO.IsPublic;

				await _unitOfWork.GetRepository<Group>().UpdateAsync(group);
				await _unitOfWork.SaveAsync();
				return Unit.Value;
			}
			catch (Exception ex)
			{
				 _unitOfWork.RollBack();
				throw new BaseException(StatusCodes.Status500InternalServerError, ex.Message);
			}
		}
	}
}
