using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;
using Time2Pay.Shared.Utils;

namespace Time2Pay.DAL.Configuration;

public class EmploymentConfiguration : IEntityTypeConfiguration<Employment>
{
    public void Configure(EntityTypeBuilder<Employment> builder)
    {
        builder.HasKey(employment => employment.Id);

        builder.Property(employment => employment.Id).HasMaxLength(Constants.IdMaxLength);

        builder.Property(employment => employment.Name).HasMaxLength(Constants.NameMaxLength);

        builder.Property(employment => employment.Description).HasMaxLength(Constants.DescriptionMaxLength);

        builder.ComplexProperty(employment => employment.Period, propertyBuilder =>
        {
            propertyBuilder.Property(employment => employment.Start)
                .HasColumnName(Constants.PropertyStartDate)
                .IsRequired();

            propertyBuilder.Property(employment => employment.End)
                .HasColumnName(Constants.PropertyEndDate);
        });

        builder.HasQueryFilter(employment => !employment.IsDeleted);

        builder.HasIndex(employment => employment.IsDeleted)
            .HasFilter(SqlHelpers.SoftDeleteFilter);

        builder.ToTable(table => table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableEmployments,
                Constants.PropertyPeriodDate),
            SqlHelpers.GetValidDatePeriodSql(true)));
    }
}
