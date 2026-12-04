using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.Identity;

namespace Wombat.Infrastructure.Persistence.Configurations;

/// <summary>
/// A registrar's recorded leave (T139). The profile holds it (<see cref="TraineeProfileConfiguration" />), and the domain keeps
/// it inside the programme and apart (<see cref="ProgrammeLength.Refusal" />); the table refuses only what no row may hold: a
/// kind the enum does not define, and an end before the start.
/// </summary>
public sealed class TraineeLeaveConfiguration : IEntityTypeConfiguration<TraineeLeave>
{
    public void Configure(EntityTypeBuilder<TraineeLeave> builder)
    {
        builder.ToTable("TraineeLeaves", table =>
        {
            table.HasCheckConstraint("CK_TraineeLeaves_Kind", "\"Kind\" IN (0, 1)");
            table.HasCheckConstraint("CK_TraineeLeaves_ToNotBeforeFrom", "\"ToDate\" >= \"FromDate\"");
        });

        builder.HasIndex(leave => new { leave.TraineeProfileId, leave.FromDate });
        builder.Ignore(leave => leave.Days);
    }
}
