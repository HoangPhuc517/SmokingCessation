using SmokingCessation.Domain.DTOs.TransactionDTO;

namespace SmokingCessation.Application.Queries.TransactionQuery
{
	public class GetAllTransactionQuery : IRequest<BasePaginatedList<GetAllTransactionDTO>>
	{
		public GetAllTransactionQuery(TransactionSpecification specification)
		{
			SpecParams = specification;
		}

		public TransactionSpecification SpecParams { get; set; }
	}
}
