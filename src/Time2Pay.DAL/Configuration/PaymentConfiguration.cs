using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;

namespace Time2Pay.DAL.Configuration;

// TODO It's not finished yet
// public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
// {
//     public void Configure(EntityTypeBuilder<Payment> builder)
//     {
//         builder.HasKey(payment => payment.Id);
//
//         builder.Property(payment => payment.Id).HasMaxLength(Constants.IdMaxLength);
//
//         builder.Property(payment => payment.Amount).HasPrecision(12, 2);
//
//         builder.Property(payment => payment.Currency).HasConversion<string>();
//
//         builder.Property(payment => payment.PaymentMethod).HasConversion<string>();
//
//         builder.ComplexProperty(payment => payment.Period, propertyBuilder =>
//         {
//             propertyBuilder.Property(payment => payment.Start)
//                 .HasColumnName(Constants.PropertyStartDate)
//                 .IsRequired();
//
//             propertyBuilder.Property(payment => payment.End)
//                 .HasColumnName(Constants.PropertyEndDate)
//                 .IsRequired();
//         });
//
//         builder.HasQueryFilter(payment => !payment.Employment.IsDeleted);
//
//         builder.ToTable(table =>
//         {
//         });
//     }
// }
