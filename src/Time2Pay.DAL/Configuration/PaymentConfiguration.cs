using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;
using Time2Pay.Shared.Enums;
using Time2Pay.Shared.Utils;

namespace Time2Pay.DAL.Configuration;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.Id).HasMaxLength(Constants.IdMaxLength);

        builder.Property(payment => payment.Comment).HasMaxLength(Constants.CommentMaxLength);

        builder.Property(payment => payment.Amount).HasPrecision(12, 2);

        builder.Property(payment => payment.Currency).HasConversion<string>();

        builder.Property(payment => payment.PaymentMethod).HasConversion<string>();

        builder.ComplexProperty(payment => payment.Period, propertyBuilder =>
        {
            propertyBuilder.Property(payment => payment.Start)
                .HasColumnName(Constants.PropertyStartDate)
                .IsRequired();

            propertyBuilder.Property(payment => payment.End)
                .HasColumnName(Constants.PropertyEndDate)
                .IsRequired();
        });

        builder.HasQueryFilter(payment => !payment.Employment.IsDeleted);

        var currencyProperty = EnumHelpers.GetCurrencyProperty();
        var paymentMethodProperty = EnumHelpers.GetPropertyName<PaymentMethod>();

        builder.HasQueryFilter(payment => !payment.Employment.IsDeleted);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TablePayments, currencyProperty),
                SqlHelpers.GetEnumValidSql<Currency>(currencyProperty));

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TablePayments, paymentMethodProperty),
                SqlHelpers.GetEnumValidSql<PaymentMethod>(paymentMethodProperty));

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TablePayments, Constants.PropertyPeriodDate),
                SqlHelpers.GetValidDatePeriodSql(false));
        });

        builder.HasOne<Employment>(payment => payment.Employment)
            .WithMany(employment => employment.Payments)
            .HasForeignKey(payment => payment.EmploymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
