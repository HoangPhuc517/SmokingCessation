using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmokingCessation.Domain.DTOs.SubscriptionDTO
{
	public class GetSubscriptionDTO
	{
		public Guid Id { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public decimal Amount { get; set; }
		public bool AutoRenewal { get; set; }
		public bool IsActive { get; set; }
		public string PlanName { get; set; }
		public string PlanType { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public DateTimeOffset? DeletedTime { get; set; }
	}
}
