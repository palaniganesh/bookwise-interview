using BookWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookWise.Infrastructure.Persistence.Configurations;

public class BorrowingRecordConfiguration : IEntityTypeConfiguration<BorrowingRecord>
{
    public void Configure(EntityTypeBuilder<BorrowingRecord> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasOne(r => r.Book)
            .WithMany()
            .HasForeignKey(r => r.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Member)
            .WithMany(m => m.BorrowingRecords)
            .HasForeignKey(r => r.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ensure a book cannot have more than one active (unreturned) borrowing at a time
        builder.HasIndex(r => new { r.BookId, r.ReturnedAt })
            .HasFilter("[ReturnedAt] IS NULL")
            .IsUnique();

        builder.HasIndex(r => r.MemberId);
        builder.HasIndex(r => r.DueDate);
    }
}
