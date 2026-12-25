using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;
using Time2Pay.Shared.Enums;
using Time2Pay.Shared.Utils;

namespace Time2Pay.DAL.Configuration;

public class CompensationRateConfiguration : IEntityTypeConfiguration<CompensationRate>
{
    public void Configure(EntityTypeBuilder<CompensationRate> builder)
    {
        builder.HasKey(rate => rate.Id);

        builder.Property(rate => rate.Id).HasMaxLength(Constants.IdMaxLength);

        builder.Property(rate => rate.Amount).HasPrecision(12, 2);

        builder.Property(rate => rate.RateType).HasConversion<string>();

        builder.Property(rate => rate.Currency).HasConversion<string>();

        builder.ComplexProperty(rate => rate.Period, propertyBuilder =>
        {
            propertyBuilder.Property(range => range.Start)
                .HasColumnName(Constants.PropertyStart)
                .IsRequired();

            propertyBuilder.Property(range => range.End)
                .HasColumnName(Constants.PropertyEnd);
        });

        builder.HasQueryFilter(rate => !rate.Employment.IsDeleted);

        var currencyProperty = EnumHelpers.GetPropertyName<Currency>();
        var rateTypeProperty = EnumHelpers.GetPropertyName<RateType>();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(ConstraintsHelpers
                    .GetTableColumnValidName(Constants.TableCompensationRates, currencyProperty),
                ConstraintsHelpers.GetEnumValidSql<Currency>(currencyProperty));

            table.HasCheckConstraint(ConstraintsHelpers
                    .GetTableColumnValidName(Constants.TableCompensationRates, rateTypeProperty),
                ConstraintsHelpers.GetEnumValidSql<RateType>(rateTypeProperty));

            table.HasCheckConstraint(Constants.CompensationRatesEndDateAfterStartDateConstraintName,
                Constants.EndDateAfterStartDateConstraint);
        });

        builder.HasOne<Employment>(rate => rate.Employment)
            .WithMany(emp => emp.CompensationRates)
            .HasForeignKey(rate => rate.EmploymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
