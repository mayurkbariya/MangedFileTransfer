using System.Threading.Tasks;
using MangedFileTransfer.Application.Common;

namespace MangedFileTransfer.Application.Interfaces
{
    public interface ICloudinaryService
    {
        Task<FileUploadResult> UploadFileAsync(FileUploadRequest request);
        Task<bool> DeleteFileAsync(string publicId);
    }
}