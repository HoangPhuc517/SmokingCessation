using Microsoft.AspNetCore.Identity;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;

namespace LocalExplorer.Services.Services
{
	public class UserService : IUserService
	{
		private readonly IUnitOfWork _unitOfWork;

		public UserService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<BasePaginatedList<User>> GetAllUser(int index, int pageSize)
		{
			var repo = _unitOfWork.GetRepository<User>();
			var query = repo.Entities.OrderBy(s => s.CreatedTime);

			return await repo.GetPagging(query, index, pageSize);
		}
	}
}
