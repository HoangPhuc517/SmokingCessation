using MediatR;
using SmokingCessation.Application.Queries;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Handlers
{
	public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, BasePaginatedList<User>>
	{
		 private readonly IUserService _userService;

		public GetAllUsersHandler(IUserService userService)
		{
			_userService = userService;
		}

		public async Task<BasePaginatedList<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
		{
			return await _userService.GetAllUser(0, 100);
		}
	}
}
