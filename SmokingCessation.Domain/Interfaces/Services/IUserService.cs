using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Domain.Interfaces.Services
{
	public interface IUserService
	{
		Task<BasePaginatedList<User>> GetAllUser(int index, int pageSize);
		
	}
}
