using AirAstana.Flights.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AirAstana.Flights.Infrastructure.Persistence.Configurations;

public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Origin)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Destination)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Departure).IsRequired();
        builder.Property(x => x.Arrival).IsRequired();
        builder.Property(x => x.Status).HasConversion<int>().IsRequired();

        builder.HasIndex(x => x.Arrival);
    }
}
