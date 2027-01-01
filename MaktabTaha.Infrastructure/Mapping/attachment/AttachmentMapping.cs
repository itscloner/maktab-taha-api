using MaktabTaha.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Mapping.attachment
{
    public class AttachmentMapping : IEntityTypeConfiguration<Attachments>
    {
        public void Configure(EntityTypeBuilder<Attachments> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AttachmentType).HasMaxLength(50);
            builder.Property(x => x.Attach);

            builder.Property(x => x.PersonId);
            builder.HasOne(x => x.Person)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.CaseId);
            builder.HasOne(x => x.Case)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.CaseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.TahghighId);
            builder.HasOne(x => x.Tahghigh)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.TahghighId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.DonorId);
            builder.HasOne(x => x.Donor)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.DonorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(x => x.TasvibId);
            builder.HasOne(x => x.Tasvib)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.TasvibId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.OnvaniPageId);
            builder.HasOne(x => x.OnvaniPage)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.OnvaniPageId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Property(x => x.CaseHelpsHistoryId);
            builder.HasOne(x => x.CaseHelpsHistory)
                .WithMany(x => x.Attachments)
                .HasForeignKey(x => x.CaseHelpsHistoryId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
