using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;

namespace Time2Pay.DAL.Configuration;

public class EmploymentConfiguration : IEntityTypeConfiguration<Employment>
{
    public void Configure(EntityTypeBuilder<Employment> builder)
    {
        builder.HasKey(emp => emp.Id);

        builder.Property(emp => emp.Id).HasMaxLength(Constants.IdMaxLength);

        builder.Property(emp => emp.Name).HasMaxLength(Constants.NameMaxLength);

        builder.Property(emp => emp.Description).HasMaxLength(Constants.DescriptionMaxLength);

        builder.ComplexProperty(emp => emp.Period, propertyBuilder =>
        {
            propertyBuilder.Property(emp => emp.Start)
                .HasColumnName(Constants.PropertyStart)
                .IsRequired();

            propertyBuilder.Property(emp => emp.End)
                .HasColumnName(Constants.PropertyEnd);
        });

        builder.HasQueryFilter(emp => !emp.IsDeleted);

        builder.HasIndex(emp => emp.IsDeleted)
            .HasFilter("is_deleted = false");

        builder.ToTable(table => table.HasCheckConstraint(Constants.EmploymentsEndDateAfterStartDateConstraintName,
            Constants.EndDateAfterStartDateConstraint));
    }
}
