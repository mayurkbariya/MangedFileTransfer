using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MangedFileTransfer.Domain.Entities;

namespace MangedFileTransfer.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FileRecord> Files { get; set; }
        public DbSet<FileAccessRecord> FileAccesses { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationship: User -> Files (UploadedBy)
            builder.Entity<FileRecord>()
                .HasOne(f => f.UploadedBy)
                .WithMany(u => u.UploadedFiles)
                .HasForeignKey(f => f.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure relationship: File -> FileAccessRecords
            builder.Entity<FileAccessRecord>()
                .HasOne(fa => fa.File)
                .WithMany(f => f.SharedAccess)
                .HasForeignKey(fa => fa.FileId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}