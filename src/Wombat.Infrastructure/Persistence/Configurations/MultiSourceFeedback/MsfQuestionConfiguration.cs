using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wombat.Domain.Epas;
using Wombat.Domain.MultiSourceFeedback;

namespace Wombat.Infrastructure.Persistence.Configurations.MultiSourceFeedback;

public sealed class MsfQuestionConfiguration : IEntityTypeConfiguration<MsfQuestion>
{
    public void Configure(EntityTypeBuilder<MsfQuestion> builder)
    {
        builder.ToTable("MsfQuestions");
        builder.Property(entity => entity.Prompt).HasMaxLength(1000).IsRequired();
        builder.HasIndex(entity => new { entity.TemplateId, entity.Order }).IsUnique();

        builder.HasOne(entity => entity.Template)
            .WithMany(template => template.Questions)
            .HasForeignKey(entity => entity.TemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        // T272: a question's scale is a real reference, ON DELETE RESTRICT, as a curriculum item's pin and a progress row's
        // scale are (T109). Until T272 nothing held it: the scale's delete refused only because it asked first
        // (EntrustmentScaleUses), so a question created between that check and the delete's save was left naming a scale
        // that did not exist, and its answers had no points to mean. The create checks the scale exists before it adds.
        builder.HasOne<EntrustmentScale>()
            .WithMany()
            .HasForeignKey(entity => entity.ScaleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
