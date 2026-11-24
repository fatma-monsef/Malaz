using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Malaz.DAL.Configuration
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasMany(r => r.Notifications)
                .WithOne(n => n.Reservation)
                .HasForeignKey(n => n.ReservationId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
