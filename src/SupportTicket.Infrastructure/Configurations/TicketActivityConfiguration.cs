using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicket.Domain.Entities;

namespace SupportTicket.Infrastructure.Configurations;

public sealed class TicketActivityConfiguration
    : IEntityTypeConfiguration<TicketActivity>
{
    public void Configure(
        EntityTypeBuilder<TicketActivity> builder)
    {
        builder.ToTable("TicketActivities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.TicketId)
            .IsRequired();

        builder.Property(x => x.PerformedByUserId)
            .IsRequired();

        builder.HasIndex(x => x.TicketId);

        builder.HasIndex(x => new
        {
            x.TicketId,
            x.Type
        });

        builder.HasOne<Ticket>()
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.PerformedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}