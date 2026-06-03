using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MangedFileTransfer.Application.Interfaces;
using MangedFileTransfer.Domain.Entities;
using MangedFileTransfer.Domain.Enums;

namespace MangedFileTransfer.Infrastructure.Data
{
    /// <summary>
    /// Implements IFileRepository using Entity Framework Core and ApplicationDbContext.
    /// </summary>
    public class FileRepository : IFileRepository
    {
        private readonly ApplicationDbContext _context;

        public FileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FileRecord>> GetFilesAsync(string userId, bool isAdmin)
        {
            if (isAdmin)
            {
                return await _context.Files
                    .Include(f => f.UploadedBy)
                    .OrderByDescending(f => f.CreatedAt)
                    .ToListAsync();
            }

            return await _context.Files
                .Include(f => f.UploadedBy)
                .Where(f => f.UploadedById == userId ||
                            f.AccessType == AccessType.Public ||
                            f.SharedAccess.Any(sa => sa.UserId == userId))
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<FileRecord?> GetFileWithDetailsAsync(int fileId)
        {
            return await _context.Files
                .Include(f => f.UploadedBy)
                .Include(f => f.SharedAccess)
                .FirstOrDefaultAsync(f => f.Id == fileId);
        }

        public async Task<FileRecord?> GetFileWithAccessAsync(int fileId)
        {
            return await _context.Files
                .Include(f => f.SharedAccess)
                .FirstOrDefaultAsync(f => f.Id == fileId);
        }

        public async Task<FileRecord> AddFileAsync(FileRecord file)
        {
            _context.Files.Add(file);
            await _context.SaveChangesAsync();
            return file;
        }

        public async Task<FileRecord?> GetFileByIdAsync(int fileId)
        {
            return await _context.Files.FindAsync(fileId);
        }

        public async Task DeleteFileAsync(FileRecord file)
        {
            _context.Files.Remove(file);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateFileAsync(FileRecord file)
        {
            _context.Files.Update(file);
            await _context.SaveChangesAsync();
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<bool> IsFileSharedWithUserAsync(int fileId, string userId)
        {
            return await _context.FileAccesses
                .AnyAsync(sa => sa.FileId == fileId && sa.UserId == userId);
        }

        public async Task AddFileAccessAndUpdateTypeAsync(int fileId, string userId, AccessType newAccessType)
        {
            var access = new FileAccessRecord
            {
                FileId = fileId,
                UserId = userId
            };

            _context.FileAccesses.Add(access);

            var file = await _context.Files.FindAsync(fileId);
            if (file != null)
            {
                file.AccessType = newAccessType;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }
    }
}
