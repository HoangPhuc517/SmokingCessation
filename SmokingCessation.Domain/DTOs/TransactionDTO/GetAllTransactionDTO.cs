namespace SmokingCessation.Domain.DTOs.TransactionDTO
{
	public class GetAllTransactionDTO
	{
		public Guid Id { get; set; }
		public string OrderCode { get; set; }
		public string Type { get; set; }
		public decimal Amount { get; set; }
		public string AccountNumber { get; set; }
		public string? Description { get; set; }
		public string Currency { get; set; }
		public string? PaymentLinkId { get; set; }
		public DateTime? ExpiredAt { get; set; }
		public string? CheckoutUrl { get; set; }
		public string? QRCode { get; set; }
		public string? ReturnMessage { get; set; }
		public string? ReturnCode { get; set; }
		public DateTime? PaidAt { get; set; }
		public string Status { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public Payer Payer { get; set; }
	}


	public class Payer {
		public string FullName { get; set; }
		public string? AvatarUrl { get; set; }
	}
}
