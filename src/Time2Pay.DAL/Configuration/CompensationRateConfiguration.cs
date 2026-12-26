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
                .HasColumnName(Constants.PropertyStartDate)
                .IsRequired();

            propertyBuilder.Property(range => range.End)
                .HasColumnName(Constants.PropertyEndDate);
        });

        builder.HasQueryFilter(rate => !rate.Employment.IsDeleted);

        var currencyProperty = EnumHelpers.GetCurrencyProperty();
        var rateTypeProperty = EnumHelpers.GetPropertyName<RateType>();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableCompensationRates, currencyProperty),
                SqlHelpers.GetEnumValidSql<Currency>(currencyProperty));

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableCompensationRates, rateTypeProperty),
                SqlHelpers.GetEnumValidSql<RateType>(rateTypeProperty));

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableCompensationRates,
                    Constants.PropertyPeriodDate),
                SqlHelpers.GetValidDatePeriodSql(true));
        });

        builder.HasOne<Employment>(rate => rate.Employment)
            .WithMany(employment => employment.CompensationRates)
            .HasForeignKey(rate => rate.EmploymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
