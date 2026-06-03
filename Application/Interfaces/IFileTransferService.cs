using System.Collections.Generic;
using System.Threading.Tasks;
using MangedFileTransfer.Domain.Entities;

namespace MangedFileTransfer.Application.Interfaces
{
    public interface IFileTransferService
    {
        Task<IEnumerable<FileRecord>> GetUserFilesAsync(string userId, bool isAdmin = false);
        Task<FileRecord?> GetFileDetailsAsync(int fileId);
        Task<bool> HasAccessAsync(int fileId, string userId, bool isAdmin = false);
        Task<FileRecord> UploadFileAsync(FileRecord file);
        Task<bool> DeleteFileAsync(int fileId);
        Task<bool> ShareFileAsync(int fileId, string sharedWithEmail);
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
    }
}