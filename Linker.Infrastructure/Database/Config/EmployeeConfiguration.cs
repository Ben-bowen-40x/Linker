using Linker.Domain.Entity;
using Linker.Domain.ValueObjects;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ConfigureAuditable();

        builder.Property(e => e.Username).IsRequired().HasMaxLength(256);
        builder.HasIndex(e => e.Username).IsUnique();
        builder.Property(e => e.PasswordHash).IsRequired().HasMaxLength(512);
        builder.Property(e => e.Status).IsRequired();

        // PersonName — multi-field VO → owned, inline columns
        builder.OwnsOne(e => e.Name, n =>
        {
            n.Property(p => p.First).HasColumnName("FirstName").IsRequired().HasMaxLength(128);
            n.Property(p => p.Last).HasColumnName("LastName").IsRequired().HasMaxLength(128);
        });
        builder.Navigation(e => e.Name).IsRequired();

        // Email / PhoneNumber — single-value VO → scalar via converter
        builder.Property(e => e.Email)
            .HasConversion(v => v.Value, s => Email.Create(s).Value)
            .HasColumnName("Email").IsRequired().HasMaxLength(320);

        builder.Property(e => e.Phone)
            .HasConversion(v => v.Value, s => PhoneNumber.Create(s).Value)
            .HasColumnName("Phone").IsRequired().HasMaxLength(32);
    }
}
