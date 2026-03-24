using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
{
    public void Configure(EntityTypeBuilder<BlogPost> builder)
    {
        builder.ToTable("BlogPosts");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Title).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Slug).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Content).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(b => b.Excerpt).HasMaxLength(1000);
        builder.Property(b => b.FeaturedImageUrl).HasMaxLength(2048);
        builder.Property(b => b.Status).HasConversion<int>();

        builder.OwnsOne(b => b.Seo, seo =>
        {
            seo.Property(s => s.MetaTitle).HasColumnName("SeoMetaTitle").HasMaxLength(200);
            seo.Property(s => s.MetaDescription).HasColumnName("SeoMetaDescription").HasMaxLength(500);
            seo.Property(s => s.Keywords).HasColumnName("SeoKeywords").HasMaxLength(500);
            seo.Property(s => s.CanonicalUrl).HasColumnName("SeoCanonicalUrl").HasMaxLength(2048);
        });

        builder.HasOne(b => b.Author).WithMany().HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Category).WithMany().HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(b => b.Tags).WithOne(bt => bt.BlogPost).HasForeignKey(bt => bt.BlogPostId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(b => b.Comments).WithOne(c => c.BlogPost).HasForeignKey(c => c.BlogPostId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(b => b.Slug).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.AuthorId);
        builder.HasQueryFilter(b => !b.IsDeleted);
        builder.Ignore(b => b.DomainEvents);
    }
}
