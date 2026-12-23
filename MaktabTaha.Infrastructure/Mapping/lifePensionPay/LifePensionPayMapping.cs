using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.lifePensionPay
{
    public class LifePensionPayMapping : IEntityTypeConfiguration<LifePensionPay>
    {
        public void Configure(EntityTypeBuilder<LifePensionPay> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.LifePensionId);
            builder.HasOne(x => x.LifePension)
                .WithMany()
                .HasForeignKey(x => x.LifePensionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.PayDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MonthlyMoneyAmount);
            builder.Property(x => x.Year);
            builder.Property(x => x.Month);
            builder.Property(x => x.Stage);

        }
    }
}
