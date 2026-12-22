using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mal3ab.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mal3ab.Infrastructure.Persistence.Configurations;
public class VenueAmenityConfiguration : IEntityTypeConfiguration<VenueAmenity>
{
    public void Configure(EntityTypeBuilder<VenueAmenity> builder)
    {
        builder.HasKey(a => new { a.VenueId, a.AmenityId });
    }
}
