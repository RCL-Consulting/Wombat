using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.Institutions;

namespace Wombat.Infrastructure.Persistence.Configurations;

public sealed class InstitutionConfiguration : IEntityTypeConfiguration<Institution>
{
    public void Configure(EntityTypeBuilder<Institution> builder)
    {
        // T438: a semester-1 committee review day, April to September, or none (both null): CommitteeReviewDate.IsValid in SQL.
        builder.ToTable("Institutions", table => table.HasCheckConstraint(
            "CK_Institutions_SemesterOneReview",
            "(\"SemesterOneReviewMonth\" IS NULL AND \"SemesterOneReviewDay\" IS NULL) OR " +
            "(\"SemesterOneReviewMonth\" IS NOT NULL AND \"SemesterOneReviewDay\" IS NOT NULL AND \"SemesterOneReviewMonth\" BETWEEN 4 AND 9 AND \"SemesterOneReviewDay\" >= 1 AND " +
            "\"SemesterOneReviewDay\" <= CASE WHEN \"SemesterOneReviewMonth\" IN (4, 6, 9) THEN 30 ELSE 31 END)"));
        builder.Ignore(entity => entity.ReviewDate);
        builder.Property(entity => entity.Name).HasMaxLength(200).IsRequired();
        builder.Property(entity => entity.ShortCode).HasMaxLength(32).IsRequired();
        builder.Property(entity => entity.ContactEmail).HasMaxLength(320);
        builder.HasIndex(entity => entity.Name).IsUnique();
        builder.HasIndex(entity => entity.ShortCode).IsUnique();
        builder.HasSeedKey();
    }
}
