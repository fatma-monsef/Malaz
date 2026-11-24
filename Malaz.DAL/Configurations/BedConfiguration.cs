using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Malaz.DAL.Configuration
{
    public class BedConfiguration : IEntityTypeConfiguration<Bed>
    {
        public void Configure(EntityTypeBuilder<Bed> builder)
        {
            builder.HasMany(b => b.Reservations)
                .WithOne(r => r.Bed)
                .HasForeignKey(r => r.BedId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
