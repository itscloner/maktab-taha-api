using MaktabTaha.Domain.Entites;
using MaktabTaha.Domain.Entites.BaseEntities;
using MaktabTaha.Domain.Entites.BaseEntities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Mapping.caseDesc
{
    public class CaseMapping : IEntityTypeConfiguration<Case>
    {
        public void Configure(EntityTypeBuilder<Case> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedDate);

            builder.Property(x => x.CaseNumber).HasMaxLength(50);
            builder.HasAlternateKey(x => x.CaseNumber);

            builder.Property(x => x.RequestId);
            builder.HasOne(x => x.Request)
                .WithOne()
                .HasForeignKey<Case>(x => x.RequestId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.CaseTypeId);
            builder.HasOne(x => x.CaseType)
                .WithMany()
                .HasForeignKey(x => x.CaseTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.PrivatenessStatusId);
            builder.HasOne(x => x.PrivatenessStatus)
                .WithMany()
                .HasForeignKey(x => x.PrivatenessStatusId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.HouseHeadStatusId);
            builder.HasOne(x => x.HouseHeadStatus)
                .WithMany()
                .HasForeignKey(x => x.HouseHeadStatusId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.ReferrerId);
            builder.HasOne(x => x.Referrer)
                .WithMany()
                .HasForeignKey(x => x.ReferrerId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Property(x => x.CityId);
            builder.HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.ProvinceId);
            builder.HasOne(x => x.Province)
                .WithMany()
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.AddressDesc);
            builder.Property(x => x.PostalCode);

            builder.Property(x => x.AreaId);
            builder.HasOne(x => x.Area)
                .WithMany()
                .HasForeignKey(x => x.AreaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.Latitude);
            builder.Property(x => x.Longitude);
            builder.Property(x => x.HomeNumber).HasMaxLength(1000);
            builder.Property(x => x.PhoneNumber).HasMaxLength(50);

            builder.Property(x => x.AccountName).HasMaxLength(50);

            builder.Property(x => x.BankId);
            builder.HasOne(x => x.Bank)
                .WithMany()
                .HasForeignKey(x => x.BankId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(x => x.BankBranchName).HasMaxLength(50);
            builder.Property(x => x.BankBranchCode).HasMaxLength(50);
            builder.Property(x => x.AccountNumber).HasMaxLength(50);
            builder.Property(x => x.IBAN).HasMaxLength(50);
            builder.Property(x => x.CardNumber).HasMaxLength(50);

            builder.Property(x => x.CaseStageId);
            builder.HasOne(x => x.CaseStage)
                .WithMany()
                .HasForeignKey(x => x.CaseStageId)
                .OnDelete(DeleteBehavior.Cascade);

            // enum وضعیت فعال بودن
            builder.Property(x => x.ActiveStatus)
                .HasConversion(
                    v => v == CaseActiveStatus.Active ? "فعال" :
                         v == CaseActiveStatus.NotActive ? "غیرفعال" :
                         "در انتظار",

                    v => v == "فعال" ? CaseActiveStatus.Active :
                         v == "غیرفعال" ? CaseActiveStatus.NotActive :
                         CaseActiveStatus.Pending
                )
                .HasMaxLength(50);


        }
    }
}
