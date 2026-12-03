using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.CommitteeDecisions;
using Wombat.Domain.Institutions;

namespace Wombat.Infrastructure.Persistence.Configurations.CommitteeDecisions;

public sealed class DecisionPanelConfiguration : IEntityTypeConfiguration<DecisionPanel>
{
    public void Configure(EntityTypeBuilder<DecisionPanel> builder)
    {
        // A panel's scope and its speciality say the same thing (T131 slice 3): institution-wide (1) has no speciality,
        // Speciality (2) has one. Eligibility reads the scope (DecisionRouting.IsEligible), so a row where they disagreed
        // (institution-wide with a speciality) would read as covering every speciality. The handlers never write one; this
        // keeps any other writer out.
        builder.ToTable("DecisionPanels", table => table.HasCheckConstraint(
            "CK_DecisionPanels_ScopeMatchesSpeciality",
            "(\"Scope\" = 1 AND \"SpecialityId\" IS NULL) OR (\"Scope\" = 2 AND \"SpecialityId\" IS NOT NULL)"));

        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => entity.Name);

        // Every panel sits at one institution (T182): the committee rules compare it with the trainee's, and a panel
        // without one matched nobody, so it could review no one.
        builder.HasOne<Institution>()
            .WithMany()
            .HasForeignKey(entity => entity.InstitutionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Every panel list filters on the institution, and deleting an institution checks its panels.
        builder.HasIndex(entity => entity.InstitutionId);

        builder.HasMany(entity => entity.Members)
            .WithOne(entity => entity.Panel)
            .HasForeignKey(entity => entity.PanelId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(entity => entity.Reviews)
            .WithOne(entity => entity.Panel)
            .HasForeignKey(entity => entity.PanelId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
