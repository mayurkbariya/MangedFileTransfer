using System.Collections.Generic;
using System.Threading.Tasks;
using MangedFileTransfer.Domain.Entities;
using MangedFileTransfer.Domain.Enums;

namespace MangedFileTransfer.Application.Interfaces
{
    /// <summary>
    /// Repository abstraction for file and user data access.
    /// Implemented in the Infrastructure layer.
    /// </summary>
    public interface IFileRepository
    {
        Task<List<FileRecord>> GetFilesAsync(string userId, bool isAdmin);
        Task<FileRecord?> GetFileWithDetailsAsync(int fileId);
        Task<FileRecord?> GetFileWithAccessAsync(int fileId);
        Task<FileRecord> AddFileAsync(FileRecord file);
        Task<FileRecord?> GetFileByIdAsync(int fileId);
        Task DeleteFileAsync(FileRecord file);
        Task UpdateFileAsync(FileRecord file);
        Task<ApplicationUser?> GetUserByEmailAsync(string email);
        Task<bool> IsFileSharedWithUserAsync(int fileId, string userId);
        Task AddFileAccessAndUpdateTypeAsync(int fileId, string userId, AccessType newAccessType);
        Task<List<ApplicationUser>> GetAllUsersAsync();
    }
}
