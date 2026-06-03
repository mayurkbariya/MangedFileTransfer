using System;

namespace MangedFileTransfer.Application.Common
{
    /// <summary>
    /// Result of a file upload attempt, decoupled from any specific cloud storage provider.
    /// </summary>
    public sealed record FileUploadResult(
        bool Success,
        Uri? SecureUrl,
        string? PublicId,
        string? ErrorMessage)
    {
        public static FileUploadResult Ok(Uri secureUrl, string publicId) =>
            new(true, secureUrl, publicId, null);

        public static FileUploadResult Fail(string errorMessage) =>
            new(false, null, null, errorMessage);
    }
}
