using WorkoutTemplates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users;

namespace Data.Configurations
{
    public class WorkoutTemplateConfiguration : IEntityTypeConfiguration<WorkoutTemplate>
    {
        public void Configure(EntityTypeBuilder<WorkoutTemplate> builder)
        {
            builder.HasKey(wt => wt.WorkoutTemplateId);

            builder.Property(wt => wt.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(wt => wt.Description)
                .HasMaxLength(500);

            builder.HasIndex((wt => wt.UserId));

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}