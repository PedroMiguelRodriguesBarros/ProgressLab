using WorkoutTemplates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WorkoutTemplateSetConfiguration : IEntityTypeConfiguration<WorkoutTemplateSet>
{
    public void Configure(EntityTypeBuilder<WorkoutTemplateSet> builder)
    {
        builder.HasKey(x => x.WorkoutTemplateSetId);

        builder.Property(x => x.SetNumber)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.WorkoutTemplateExerciseId,
            x.SetNumber
        }).IsUnique();

        builder.HasOne(wts => wts.WorkoutTemplateExercise)
            .WithMany(wte => wte.Sets)
            .HasForeignKey(wts => wts.WorkoutTemplateExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}