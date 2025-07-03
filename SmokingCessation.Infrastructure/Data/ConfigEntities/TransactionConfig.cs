using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmokingCessation.Domain.Entities;

namespace SmokingCessation.Infrastructure.Data.ConfigEntities
{
    public class TransactionConfig : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OrderCode).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Type).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.AccountNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            builder.Property(x => x.PaymentLinkId).HasMaxLength(100);
            builder.Property(x => x.ExpiredAt);
            builder.Property(x => x.CheckoutUrl).HasMaxLength(255);
            builder.Property(x => x.QRCode).HasMaxLength(255);
            builder.Property(x => x.ReturnMessage).HasMaxLength(255);
            builder.Property(x => x.ReturnCode).HasMaxLength(50);
            builder.Property(x => x.PaidAt);
            builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
            builder.Property(x => x.SubscriptionId).IsRequired();
            builder.HasOne(x => x.Subscription)
                .WithMany()
                .HasForeignKey(x => x.SubscriptionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
} 