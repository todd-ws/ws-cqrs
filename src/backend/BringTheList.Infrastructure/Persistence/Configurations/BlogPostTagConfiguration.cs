using BringTheList.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BringTheList.Infrastructure.Persistence.Configurations;

public class BlogPostTagConfiguration : IEntityTypeConfiguration<BlogPostTag>
{
    public void Configure(EntityTypeBuilder<BlogPostTag> builder)
    {
        builder.ToTable("BlogPostTags");
        builder.HasKey(bt => new { bt.BlogPostId, bt.BlogTagId });
        builder.HasOne(bt => bt.BlogTag).WithMany().HasForeignKey(bt => bt.BlogTagId).OnDelete(DeleteBehavior.Restrict);
    }
}
