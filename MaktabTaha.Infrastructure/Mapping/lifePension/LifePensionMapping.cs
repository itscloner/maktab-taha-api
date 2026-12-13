using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Mapping.lifePension
{
    public class LifePensionMapping : IEntityTypeConfiguration<LifePension>
    {
        public void Configure(EntityTypeBuilder<LifePension> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TasvibDate);

            builder.Property(x => x.TasvibId);
            builder.HasOne(x => x.Tasvib)
                .WithMany()
                .HasForeignKey(x => x.TasvibId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.OnvaniPageId);
            builder.HasOne(x => x.OnvaniPage)
                .WithMany()
                .HasForeignKey(x => x.OnvaniPageId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.CaseNumber);
            builder.HasOne(x => x.Case)
                .WithMany()
                .HasForeignKey(x => x.CaseNumber)
                .HasPrincipalKey(x => x.CaseNumber)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.MonthlyMoneyAmount);
            builder.Property(x => x.StartDate);
            builder.Property(x => x.FinishDate);

            builder.Property(x => x.LivePensionStatus)
                .HasConversion(
                     v => v == LifePensionStatusEnum.Active ? "فعال" : "غیرفعال",
                     v => v == "فعال"
                            ? LifePensionStatusEnum.Active
                            : LifePensionStatusEnum.NotActive
                            );

            builder.Property(x => x.NotActiveReason).HasMaxLength(200);

        }
    }
}
