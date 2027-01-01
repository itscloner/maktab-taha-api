using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaktabTaha.Infrastructure.Mapping.caseHelpsHistory
{
    public class CaseHelpsHistoryMapping : IEntityTypeConfiguration<CaseHelpsHistory>
    {
        public void Configure(EntityTypeBuilder<CaseHelpsHistory> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Property(x => x.RequestTypeId);
            builder.HasOne(x => x.RequestType)
                .WithMany()
                .HasForeignKey(x => x.RequestTypeId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.StartDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(x => x.EndDate)
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);


            builder.Property(x => x.MonthlyMoneyAmount);
            builder.Property(x => x.AllMoneyAmounts);


            builder.Property(x => x.CaseHelpsHistoryStatus)
                .HasConversion(
                     v => v == CaseHelpsHistoryStatusEnum.Approve ? "تایید" : "تحت بررسی",
                     v => v == "تایید"
                            ? CaseHelpsHistoryStatusEnum.Approve
                            : CaseHelpsHistoryStatusEnum.UnderReview
                            );


        }
    }
}
