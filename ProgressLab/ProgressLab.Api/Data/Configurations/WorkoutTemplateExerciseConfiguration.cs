using WorkoutTemplates;
using Exercises;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class WorkoutTemplateExerciseConfiguration : IEntityTypeConfiguration<WorkoutTemplateExercise>
{
    public void Configure(EntityTypeBuilder<WorkoutTemplateExercise> builder)
    {
        builder.HasKey(x => x.WorkoutTemplateExerciseId);

        builder.Property(x => x.Order)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.WorkoutTemplateId,
            x.Order
        }).IsUnique();

        builder.HasOne(wte => wte.WorkoutTemplate)
            .WithMany(wt => wt.Exercises)
            .HasForeignKey(wte => wte.WorkoutTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(wte => wte.Exercise)
            .WithMany()
            .HasForeignKey(wte => wte.ExerciseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}