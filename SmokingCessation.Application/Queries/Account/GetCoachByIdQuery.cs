using SmokingCessation.Domain.DTOs.AccountDTO;

namespace SmokingCessation.Application.Queries.Account
{
	public class GetCoachByIdQuery : IRequest<GetCoachByIdDTO>
	{
		public Guid CoachId { get; set; }

		public GetCoachByIdQuery(Guid coachId)
		{
			CoachId = coachId;
		}
	}
}
