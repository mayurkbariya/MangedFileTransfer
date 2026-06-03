using System.IO;

namespace MangedFileTransfer.Application.Common
{
    /// <summary>
    /// Abstraction for a file upload, decoupled from any ASP.NET/IFormFile dependency.
    /// Created from IFormFile in the Presentation layer and passed to Application services.
    /// </summary>
    public class FileUploadRequest
    {
        public string FileName { get; }
        public Stream Content { get; }
        public string ContentType { get; }
        public long Length { get; }

        public FileUploadRequest(string fileName, Stream content, string contentType, long length)
        {
            FileName = fileName;
            Content = content;
            ContentType = contentType;
            Length = length;
        }
    }
}
