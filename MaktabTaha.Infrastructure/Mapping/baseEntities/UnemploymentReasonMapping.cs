using MaktabTaha.Domain.Entites.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaktabTaha.Infrastructure.Mapping.baseEntities
{
    public class UnemploymentReasonMapping : IEntityTypeConfiguration<UnemploymentReason>
    {
        public void Configure(EntityTypeBuilder<UnemploymentReason> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.UnemploymentReasonName).HasMaxLength(50);
        }
    }
}
