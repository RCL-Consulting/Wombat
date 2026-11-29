using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Infrastructure.Persistence.Configurations.EntrustmentDecisions;

public sealed class EntrustmentDecisionConfiguration : IEntityTypeConfiguration<EntrustmentDecision>
{
    public void Configure(EntityTypeBuilder<EntrustmentDecision> builder)
    {
        builder.ToTable("EntrustmentDecisions");

        builder.Property(entity => entity.TraineeUserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.IssuedByChairUserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.RevokedByUserId).HasMaxLength(450);
        builder.Property(entity => entity.Rationale).HasMaxLength(4000).IsRequired();
        builder.Property(entity => entity.RevocationReason).HasMaxLength(1000);

        builder.Property(entity => entity.IssuedOn).HasColumnType("date");
        builder.Property(entity => entity.ExpiresOn).HasColumnType("date");

        builder.Property(entity => entity.Status).HasConversion<int>();

        // T403 (Q20): the last expiry notice sent, as its number like the status; 0 (none) for every STAR stored before it.
        builder.Property(entity => entity.ExpiryNoticeSent).HasConversion<int>().IsRequired();

        builder.HasOne(entity => entity.Epa)
            .WithMany()
            .HasForeignKey(entity => entity.EpaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.AuthorisedLevel)
            .WithMany()
            .HasForeignKey(entity => entity.AuthorisedLevelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(entity => entity.IssuedByCommitteeReview)
            .WithMany()
            .HasForeignKey(entity => entity.IssuedByCommitteeReviewId)
            .OnDelete(DeleteBehavior.Restrict);

        // T131: a navigation, so a ratification issues the new STAR and supersedes the old one in one save. Restrict: a
        // STAR is never deleted, and one that replaced another must not vanish from under it.
        builder.HasOne(entity => entity.SupersededByDecision)
            .WithMany()
            .HasForeignKey(entity => entity.SupersededByDecisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(entity => entity.EvidenceLinks)
            .WithOne(entity => entity.Decision)
            .HasForeignKey(entity => entity.DecisionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata
            .FindNavigation(nameof(EntrustmentDecision.EvidenceLinks))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(entity => new { entity.TraineeUserId, entity.EpaId, entity.Status });
        builder.HasIndex(entity => new { entity.Status, entity.ExpiresOn });
        builder.HasIndex(entity => entity.IssuedByCommitteeReviewId);
    }
}
