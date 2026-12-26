using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Time2Pay.DAL.Entities;
using Time2Pay.Shared;
using Time2Pay.Shared.Enums;
using Time2Pay.Shared.Utils;

namespace Time2Pay.DAL.Configuration;

public class WorkDayConfiguration : IEntityTypeConfiguration<WorkDay>
{
    public void Configure(EntityTypeBuilder<WorkDay> builder)
    {
        builder.HasKey(day => day.Id);

        builder.Property(day => day.Id).HasMaxLength(Constants.IdMaxLength);

        builder.Property(day => day.Comment).HasMaxLength(Constants.CommentMaxLength);

        builder.Property(day => day.DurationMinutes)
            .HasComputedColumnSql(SqlHelpers.DurationMinutesSql, true);

        builder.HasIndex(day => new { day.EmploymentId, day.Date })
            .IsUnique();

        builder.Property(day => day.DayType).HasConversion<string>();

        builder.HasQueryFilter(day => !day.Employment.IsDeleted);

        var dayTypeProperty = EnumHelpers.GetPropertyName<DayType>();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableWorkDays, dayTypeProperty),
                SqlHelpers.GetEnumValidSql<DayType>(dayTypeProperty));

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableWorkDays, Constants.PropertyBreakMinutes),
                SqlHelpers.BreakMinutesValid);

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableWorkDays, SqlHelpers.TimesMatchDayType),
                SqlHelpers.WorkDaysTimesMatchDayTypeConstraint);

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableWorkDays, Constants.PropertyPeriodTime),
                SqlHelpers.GetValidTimePeriodSql());

            table.HasCheckConstraint(SqlHelpers.GetTableColumnValid(Constants.TableWorkDays, SqlHelpers.WorkDaysBreakWithinShift),
                SqlHelpers.WorkDaysBreakWithinShiftConstraint);
        });

        builder.HasOne<Employment>(day => day.Employment)
            .WithMany(emp => emp.WorkDays)
            .HasForeignKey(day => day.EmploymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
