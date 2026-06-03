using System.Threading;
using System.Threading.Tasks;

namespace MangedFileTransfer.Application.Interfaces
{
    /// <summary>
    /// Result of a remote file download attempt.
    /// </summary>
    public sealed record FileDownloadResult(
        bool Success,
        byte[]? Content,
        string? ContentType,
        string? ErrorMessage)
    {
        public static FileDownloadResult Ok(byte[] content, string? contentType) =>
            new(true, content, contentType, null);

        public static FileDownloadResult Fail(string errorMessage) =>
            new(false, null, null, errorMessage);
    }

    /// <summary>
    /// Typed HttpClient wrapper used to download files from remote storage (e.g., Cloudinary).
    /// </summary>
    public interface IFileDownloadClient
    {
        Task<FileDownloadResult> DownloadAsync(string url, CancellationToken cancellationToken = default);
    }
}
