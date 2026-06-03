using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using MangedFileTransfer.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace MangedFileTransfer.Infrastructure.Services
{
    /// <summary>
    /// Typed HttpClient that downloads files from remote storage (e.g., Cloudinary).
    /// Registered via <see cref="Microsoft.Extensions.DependencyInjection.HttpClientFactoryServiceCollectionExtensions.AddHttpClient{TClient,TImplementation}(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>
    /// so it benefits from connection pooling and a configured timeout.
    /// </summary>
    public class FileDownloadClient : IFileDownloadClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FileDownloadClient> _logger;

        public FileDownloadClient(HttpClient httpClient, ILogger<FileDownloadClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<FileDownloadResult> DownloadAsync(string url, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return FileDownloadResult.Fail("Download URL was not provided.");
            }

            try
            {
                using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Remote file download failed. Url: {Url}, Status: {StatusCode}",
                        url,
                        (int)response.StatusCode);

                    return FileDownloadResult.Fail(
                        $"Remote storage returned status {(int)response.StatusCode} ({response.ReasonPhrase}).");
                }

                var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
                var contentType = response.Content.Headers.ContentType?.MediaType;

                return FileDownloadResult.Ok(bytes, contentType);
            }
            catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
            {
                // TaskCanceledException without caller cancellation == HttpClient timeout.
                _logger.LogWarning(ex, "Timed out downloading file from {Url}", url);
                return FileDownloadResult.Fail("The download timed out. Please try again.");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error downloading file from {Url}", url);
                return FileDownloadResult.Fail("A network error occurred while downloading the file.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error downloading file from {Url}", url);
                return FileDownloadResult.Fail("An unexpected error occurred while downloading the file.");
            }
        }
    }
}
