using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MangedFileTransfer.Domain.Entities;
using MangedFileTransfer.Application.Interfaces;
using MangedFileTransfer.Presentation.ViewModels;
using Microsoft.Extensions.Logging;

namespace MangedFileTransfer.Presentation.Controllers
{
    [Authorize]
    public class FilesController : Controller
    {
        private readonly IFileTransferService _fileTransferService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<FilesController> _logger;
        private readonly IFileDownloadClient _fileDownloadClient;

        // Note: 10MB limit
        private const long MaxFileSize = 10 * 1024 * 1024;

        // Allowed file extensions for upload security
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx",
            ".txt", ".csv", ".zip", ".rar", ".7z",
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp",
            ".mp4", ".avi", ".mov", ".mkv",
            ".mp3", ".wav", ".flac"
        };

        public FilesController(
            IFileTransferService fileTransferService, 
            ICloudinaryService cloudinaryService, 
            UserManager<ApplicationUser> userManager,
            ILogger<FilesController> logger,
            IFileDownloadClient fileDownloadClient)
        {
            _fileTransferService = fileTransferService;
            _cloudinaryService = cloudinaryService;
            _userManager = userManager;
            _logger = logger;
            _fileDownloadClient = fileDownloadClient;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var files = await _fileTransferService.GetUserFilesAsync(userId!, isAdmin);

            _logger.LogInformation("Fetched {FileCount} files for user {UserId}", files.Count(), userId);

            var model = new FileListViewModel
            {
                Files = files,
                IsAdmin = isAdmin,
                CurrentUserId = userId
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(FileUploadViewModel model)
        {
            if (ModelState.IsValid && model.File != null)
            {
                if (model.File.Length > MaxFileSize)
                {
                    ModelState.AddModelError("File", $"File size cannot exceed {MaxFileSize / (1024 * 1024)}MB.");
                    return View(model);
                }

                if (model.File.Length == 0)
                {
                    ModelState.AddModelError("File", "File is empty or invalid.");
                    return View(model);
                }

                // Validate file extension
                var fileExtension = Path.GetExtension(model.File.FileName);
                if (string.IsNullOrEmpty(fileExtension) || !AllowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("File", $"File type '{fileExtension}' is not supported. Allowed types: {string.Join(", ", AllowedExtensions)}");
                    return View(model);
                }

                await using var fileStream = model.File.OpenReadStream();
                var uploadRequest = new MangedFileTransfer.Application.Common.FileUploadRequest(
                    model.File.FileName,
                    fileStream,
                    model.File.ContentType ?? "application/octet-stream",
                    model.File.Length);

                var uploadResult = await _cloudinaryService.UploadFileAsync(uploadRequest);

                if (!uploadResult.Success)
                {
                    ModelState.AddModelError(string.Empty, "Cloudinary Upload Failed: " + uploadResult.ErrorMessage);
                    return View(model);
                }

                var userId = _userManager.GetUserId(User);

                var fileRecord = new FileRecord
                {
                    FileName = model.File.FileName,
                    FileUrl = uploadResult.SecureUrl!.ToString(),
                    CloudinaryPublicId = uploadResult.PublicId!,
                    UploadedById = userId!,
                    AccessType = model.AccessType,
                    CreatedAt = DateTime.UtcNow,
                    Size = model.File.Length
                };

                await _fileTransferService.UploadFileAsync(fileRecord);

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        public async Task<IActionResult> Download(int id)
        {
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var hasAccess = await _fileTransferService.HasAccessAsync(id, userId!, isAdmin);
            if (!hasAccess)
            {
                return Forbid();
            }

            var file = await _fileTransferService.GetFileDetailsAsync(id);
            if (file == null) return NotFound();

            var result = await _fileDownloadClient.DownloadAsync(file.FileUrl, HttpContext.RequestAborted);

            if (!result.Success || result.Content == null)
            {
                _logger.LogWarning(
                    "Download failed for FileId {FileId} (FileName: {FileName}). Reason: {Reason}",
                    file.Id, file.FileName, result.ErrorMessage);

                TempData["Error"] = result.ErrorMessage ?? "Could not download file from storage.";
                return RedirectToAction(nameof(Index));
            }

            var contentType = string.IsNullOrWhiteSpace(result.ContentType)
                ? "application/octet-stream"
                : result.ContentType!;

            return File(result.Content, contentType, file.FileName);
        }

        [HttpGet]
        public async Task<IActionResult> Share(int id)
        {
            var userId = _userManager.GetUserId(User);
            var file = await _fileTransferService.GetFileDetailsAsync(id);

            if (file == null)
            {
                TempData["Error"] = "File not found.";
                return RedirectToAction(nameof(Index));
            }

            if (file.UploadedById != userId)
            {
                TempData["Error"] = "You do not have permission to share this file. Only the owner can share it.";
                return RedirectToAction(nameof(Index));
            }

            var model = new FileShareViewModel
            {
                FileId = id,
                FileName = file.FileName
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Share(FileShareViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _fileTransferService.ShareFileAsync(model.FileId, model.ShareWithEmail);
                if (success)
                {
                    TempData["Success"] = $"File shared with {model.ShareWithEmail}";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("ShareWithEmail", "User not found or sharing failed.");
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var isAdmin = User.IsInRole("Admin");

            var file = await _fileTransferService.GetFileDetailsAsync(id);
            if (file == null) return NotFound();

            if (!isAdmin && file.UploadedById != userId)
            {
                return Forbid();
            }

            await _fileTransferService.DeleteFileAsync(id);

            TempData["Success"] = "File deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
