using SmokingCessation.Domain.DTOs.GroupPostDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Application.Queries.GroupPostsQuery
{
	public class GetAllGroupPostsQuery : IRequest<BasePaginatedList<GetAllGroupPostDTO>>
	{
		public GroupPostSpecifications SpecParams { get; set; }

		public GetAllGroupPostsQuery(GroupPostSpecifications specParams)
		{
			SpecParams = specParams;
		}
	}
}
