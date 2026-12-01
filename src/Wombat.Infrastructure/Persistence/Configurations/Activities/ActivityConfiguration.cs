using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.Activities;

namespace Wombat.Infrastructure.Persistence.Configurations.Activities;

public sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("Activities");
        builder.Property(entity => entity.SubjectUserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.CreatedByUserId).HasMaxLength(450).IsRequired();
        builder.Property(entity => entity.CurrentState).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.DataJson).HasColumnType("jsonb").IsRequired();
        builder.Property(entity => entity.CreatedOn).HasColumnType("timestamp with time zone");
        builder.Property(entity => entity.UpdatedOn).HasColumnType("timestamp with time zone");

        builder.HasIndex(entity => new { entity.ActivityTypeId, entity.CurrentState, entity.SubjectUserId });
        builder.HasIndex(entity => entity.SubjectUserId);
        builder.HasIndex(entity => entity.CreatedOn);

        // T119: every window filter, trajectory sort and (from phase 3) period GROUP BY runs on this.
        // Non-null, so it is directly indexable and directly groupable — which is why the column is not
        // nullable with a COALESCE at each site.
        builder.HasIndex(entity => entity.ObservedOn);
        builder.HasIndex(entity => entity.DataJson).HasMethod("gin");

        // T101: read authorization filters lists by the activity's own scope, so these are read-path
        // indexes, not FKs. No foreign key is declared deliberately — the columns are a snapshot of
        // where the subject trained at creation, and a later restructure of the institution tree must
        // not cascade into, or be blocked by, historical assessments.
        builder.HasIndex(entity => entity.InstitutionId);
        builder.HasIndex(entity => entity.SpecialityId);
        builder.HasIndex(entity => entity.SubSpecialityId);

        // T137: the EPA the activity is evidence for, stamped from the pinned schema's pointer. Indexed for the
        // per-EPA readers the stamp exists for (the committee's evidence snapshot, a trajectory by EPA), which filter
        // on it rather than re-parsing DataJson. No foreign key, for the T101 reason: it is a stamp of what the form
        // said, the resolver never writes an id that did not exist, and every reader joins it LEFT.
        builder.HasIndex(entity => entity.EpaId);

        // T344. Optimistic concurrency on Postgres's own xmin (no column, no write path), as CommitteeReview and MsfCampaign
        // have. A draft save (ActivityService.SaveDraftAsync) writes the whole DataJson, EpaId and ObservedOn it read, so
        // without a token a save that read the draft before a submit from another tab committed would overwrite the
        // submitted data and leave a Requested row that differs from its submit's snapshot. Now whichever of two writes
        // that read the same row saves second is refused whole (ActivityConcurrency, ActivityConcurrencyPostgresTests).
        builder.Property<uint>("xmin").HasColumnName("xmin").HasColumnType("xid").ValueGeneratedOnAddOrUpdate().IsConcurrencyToken();

        builder.HasMany(entity => entity.Transitions)
            .WithOne(entity => entity.Activity)
            .HasForeignKey(entity => entity.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
