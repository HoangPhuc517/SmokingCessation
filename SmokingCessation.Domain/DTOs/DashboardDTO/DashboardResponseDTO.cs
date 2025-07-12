namespace SmokingCessation.Domain.DTOs.DashboardDTO
{
	public class DashboardResponseDTO
	{
		public CardObject Users { get; set; }
		public CardObject Groups { get; set; }
		public CardObject Feedbacks { get; set; }
		public CardObject Revenues { get; set; }
	}

    public class CardObject
	{
        public int Total { get; set; }
		public int Increase { get; set; }
		public double Percentage { get; set; }
		public string Trend { get; set; }
    }
}
