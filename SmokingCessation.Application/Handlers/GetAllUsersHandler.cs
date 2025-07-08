using MediatR;
using SmokingCessation.Application.Queries;
using SmokingCessation.Domain.Base;
using SmokingCessation.Domain.Entities;
using SmokingCessation.Domain.Interfaces.Repositories;
using SmokingCessation.Domain.Interfaces.Services;
using SmokingCessation.Domain.Interfaces.UOW;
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
		 private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;

		public GetAllUsersHandler(IUnitOfWork unitOfWork, IUserContextService userContextService )
		{
			_unitOfWork = unitOfWork;
			_userContextService = userContextService;
		}

		public async Task<BasePaginatedList<User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
		{
			var userId = _userContextService.GetUserId();
			await Console.Out.WriteLineAsync("Test " + userId);
            return await _unitOfWork
				.GetRepository<User>()
				.GetPagging(_unitOfWork.GetRepository<User>().Entities, request.SpecParams.PageIndex, request.SpecParams.PageSize);
		}
	}
}
