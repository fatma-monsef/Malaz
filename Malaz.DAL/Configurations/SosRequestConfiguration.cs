using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Malaz.DAL.Configuration
{
    public class SosRequestConfiguration : IEntityTypeConfiguration<SosRequest>
    {
        public void Configure(EntityTypeBuilder<SosRequest> builder)
        {
            builder.HasMany(s => s.Reservations)
                .WithOne(r => r.SosRequest)
                .HasForeignKey(r => r.SosRequestId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
