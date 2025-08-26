using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFcoreA2.Configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department").HasKey(e => e.ID);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(e => e.Name).IsUnique();
            builder.Property(e => e.HiringDate).HasColumnType("date").IsRequired();
            // builder.HasCheckConstraint("CK_Department_HiringDate", "[HiringDate] <= CAST(GETDATE() AS date)");
            builder.HasOne(d => d.Head).WithOne(i => i.HeadOf)
            .HasForeignKey<Department>(d => d.Ins_ID)
            .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
