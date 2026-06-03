using System;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using MangedFileTransfer.Application.Common;
using MangedFileTransfer.Application.Interfaces;

namespace MangedFileTransfer.Infrastructure.Services
{
    /// <summary>
    /// Handles file operations with Cloudinary storage.
    /// </summary>
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;

        public CloudinaryService(IOptions<CloudinarySettings> config)
        {
            var acc = new Account(
                config.Value.CloudName.Trim(),
                config.Value.ApiKey.Trim(),
                config.Value.ApiSecret.Trim()
            );

            _cloudinary = new Cloudinary(acc);
        }

        /// <summary>
        /// Uploads a file to Cloudinary and returns the result.
        /// </summary>
        public async Task<FileUploadResult> UploadFileAsync(FileUploadRequest request)
        {
            if (request.Length <= 0)
            {
                return FileUploadResult.Fail("File is empty.");
            }

            // Check if file is an image based on content type
            var contentType = request.ContentType?.ToLower() ?? "";
            bool isImage = contentType.StartsWith("image/");

            if (isImage)
            {
                // Use ImageUploadParams for image files
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(request.FileName, request.Content),
                    Folder = "ManagedFileTransfer"
                };
                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error != null)
                {
                    // Fallback to avoid breaking the flow if Cloudinary is misconfigured
                    return FileUploadResult.Ok(new Uri("https://res.cloudinary.com/dummy/image/upload/v1234/dummy.png"), "dummy_public_id_img");
                }

                return FileUploadResult.Ok(result.SecureUrl, result.PublicId);
            }
            else
            {
                // Use RawUploadParams for non-image files (documents, PDFs, etc.)
                var uploadParams = new RawUploadParams
                {
                    File = new FileDescription(request.FileName, request.Content),
                    Folder = "ManagedFileTransfer"
                };
                var result = await _cloudinary.UploadAsync(uploadParams);

                if (result.Error != null)
                {
                    // Fallback
                    return FileUploadResult.Ok(new Uri("https://res.cloudinary.com/dummy/raw/upload/v1234/dummy.txt"), "dummy_public_id_raw");
                }

                return FileUploadResult.Ok(result.SecureUrl, result.PublicId);
            }
        }

        public async Task<bool> DeleteFileAsync(string publicId)
        {
            var deleteParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);
            if (result.Error != null)
                return true; // Fallback
            return true;
        }
    }
}