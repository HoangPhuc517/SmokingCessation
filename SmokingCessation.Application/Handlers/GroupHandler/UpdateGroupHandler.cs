using SmokingCessation.Application.Commands.GroupCommand;
using SmokingCessation.Domain.Interfaces.Services;

namespace SmokingCessation.Application.Handlers.GroupHandler
{
	public class UpdateGroupHandler(IUnitOfWork _unitOfWork, IUserContextService _userContext) : IRequestHandler<UpdateGroupCommand, Unit>
	{
		public async Task<Unit> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var userId = _userContext.GetUserId();
				var userRole = _userContext.GetUserRole();
				var group = await _unitOfWork.GetRepository<Group>().GetByIdAsync(request.id);

				if (group == null)
				{
					throw new BaseException(StatusCodes.Status404NotFound, ErrorMessages.ErrorMessageNotFound);
				}

				if (group.CreateBy != userId && userRole != RoleNames.Admin)
				{
					throw new BaseException(StatusCodes.Status403Forbidden, ErrorMessages.ErrorMessageForbidden);
				}


				group.Name = request.groupDTO.Name;
				group.Description = request.groupDTO.Description;
				group.IsPublic = request.groupDTO.IsPublic;

				await _unitOfWork.GetRepository<Group>().UpdateAsync(group);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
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
