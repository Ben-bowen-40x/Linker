using Linker.Domain.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config.ConfigExtensions;

internal static class AuditConfigurationExtensions
{
    public static void ConfigureCreatedOnly<T>(this EntityTypeBuilder<T> builder)
        where T : CreatedOnlyEntity
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();          // Guid v7 generated client-side
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedByEmployeeId).IsRequired();
    }

    public static void ConfigureAuditable<T>(this EntityTypeBuilder<T> builder)
        where T : AuditableEntity
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedByEmployeeId).IsRequired();
        builder.Property(x => x.ConcurrencyToken)
            .IsConcurrencyToken()
            .ValueGeneratedNever();                                 // interceptor assigns it
        // ModifiedAt / ModifiedByEmployeeId are nullable — no extra config needed
    }
}
