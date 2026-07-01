using Linker.Domain.Entity;
using Linker.Domain.ValueObjects;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ConfigureAuditable();

        builder.OwnsOne(c => c.Name, n =>
        {
            n.Property(p => p.First).HasColumnName("FirstName").IsRequired().HasMaxLength(128);
            n.Property(p => p.Last).HasColumnName("LastName").IsRequired().HasMaxLength(128);
        });
        builder.Navigation(c => c.Name).IsRequired();

        // VendorCode — single-value VO (long), nullable, unique when set
        builder.Property(c => c.VendorCode)
            .HasConversion(v => v!.Value, l => VendorCode.Create(l).Value)
            .HasColumnName("VendorCode");
        builder.HasIndex(c => c.VendorCode).IsUnique();   // NULLs not compared → many null, one per value

        // --- Owned collections: separate tables, shadow (ContactId, Id) key ---
        builder.OwnsMany(c => c.Emails, b =>
        {
            b.ToTable("ContactEmail");
            b.WithOwner().HasForeignKey("ContactId");
            b.Property<System.Guid>("Id");
            b.HasKey("ContactId", "Id");
            b.Property(e => e.Value)
                .HasConversion(v => v.Value, s => Email.Create(s).Value)
                .HasColumnName("Email").IsRequired().HasMaxLength(320);
            b.Property(e => e.Label).IsRequired().HasMaxLength(50);
            b.Property(e => e.IsPrimary).IsRequired();
        });

        builder.OwnsMany(c => c.Phones, b =>
        {
            b.ToTable("ContactPhone");
            b.WithOwner().HasForeignKey("ContactId");
            b.Property<System.Guid>("Id");
            b.HasKey("ContactId", "Id");
            b.Property(p => p.Value)
                .HasConversion(v => v.Value, s => PhoneNumber.Create(s).Value)
                .HasColumnName("Phone").IsRequired().HasMaxLength(32);
            b.Property(p => p.Label).IsRequired().HasMaxLength(50);
            b.Property(p => p.IsPrimary).IsRequired();
        });

        builder.OwnsMany(c => c.Addresses, b =>
        {
            b.ToTable("ContactAddress");
            b.WithOwner().HasForeignKey("ContactId");
            b.Property<System.Guid>("Id");
            b.HasKey("ContactId", "Id");
            b.OwnsOne(a => a.Value, addr =>      // Address is multi-field → nested owned
            {
                addr.Property(x => x.Street).HasColumnName("Street").IsRequired().HasMaxLength(256);
                addr.Property(x => x.City).HasColumnName("City").IsRequired().HasMaxLength(128);
                addr.Property(x => x.Region).HasColumnName("Region").HasMaxLength(128);
                addr.Property(x => x.PostalCode).HasColumnName("PostalCode").HasMaxLength(32);
                addr.Property(x => x.Country).HasColumnName("Country").IsRequired().HasMaxLength(128);
            });
            b.Navigation(a => a.Value).IsRequired();
            b.Property(a => a.Label).IsRequired().HasMaxLength(50);
            b.Property(a => a.IsPrimary).IsRequired();
        });
    }
}
