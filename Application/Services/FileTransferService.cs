using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MangedFileTransfer.Application.Interfaces;
using MangedFileTransfer.Domain.Entities;
using MangedFileTransfer.Domain.Enums;

namespace MangedFileTransfer.Application.Services
{
    public class FileTransferService : IFileTransferService
    {
        private readonly IFileRepository _repository;
        private readonly ICloudinaryService _cloudinaryService;

        public FileTransferService(IFileRepository repository, ICloudinaryService cloudinaryService)
        {
            _repository = repository;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<IEnumerable<FileRecord>> GetUserFilesAsync(string userId, bool isAdmin = false)
        {
            return await _repository.GetFilesAsync(userId, isAdmin);
        }

        public async Task<FileRecord?> GetFileDetailsAsync(int fileId)
        {
            return await _repository.GetFileWithDetailsAsync(fileId);
        }

        public async Task<bool> HasAccessAsync(int fileId, string userId, bool isAdmin = false)
        {
            if (isAdmin) return true;

            var file = await _repository.GetFileWithAccessAsync(fileId);

            if (file == null) return false;

            if (file.AccessType == AccessType.Public) return true;
            if (file.UploadedById == userId) return true;
            if (file.SharedAccess.Any(sa => sa.UserId == userId)) return true;

            return false;
        }

        public async Task<FileRecord> UploadFileAsync(FileRecord file)
        {
            return await _repository.AddFileAsync(file);
        }

        public async Task<bool> DeleteFileAsync(int fileId)
        {
            var file = await _repository.GetFileByIdAsync(fileId);
            if (file == null) return false;

            if (!string.IsNullOrEmpty(file.CloudinaryPublicId))
            {
                await _cloudinaryService.DeleteFileAsync(file.CloudinaryPublicId);
            }

            await _repository.DeleteFileAsync(file);
            return true;
        }

        public async Task<bool> ShareFileAsync(int fileId, string sharedWithEmail)
        {
            var user = await _repository.GetUserByEmailAsync(sharedWithEmail);
            if (user == null) return false;

            var file = await _repository.GetFileByIdAsync(fileId);
            if (file == null) return false;

            var alreadyShared = await _repository.IsFileSharedWithUserAsync(fileId, user.Id);
            
            if (alreadyShared) return true;

            if (file.AccessType == AccessType.Private)
            {
                await _repository.AddFileAccessAndUpdateTypeAsync(fileId, user.Id, AccessType.Shared);
            }
            else
            {
                await _repository.AddFileAccessAndUpdateTypeAsync(fileId, user.Id, file.AccessType);
            }

            return true;
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            return await _repository.GetAllUsersAsync();
        }
    }
}