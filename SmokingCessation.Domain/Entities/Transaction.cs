using SmokingCessation.Domain.Base;
using System;

namespace SmokingCessation.Domain.Entities
{
    public class Transaction : BaseEntity
    {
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
        public Guid SubscriptionId { get; set; }

        // Navigation property
        public Subscription Subscription { get; set; }
    }
} 