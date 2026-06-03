using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MangedFileTransfer.Domain.Entities;
using MangedFileTransfer.Application.Interfaces;
using MangedFileTransfer.Presentation.ViewModels;

namespace MangedFileTransfer.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IFileTransferService _fileTransferService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(IFileTransferService fileTransferService, UserManager<ApplicationUser> userManager)
        {
            _fileTransferService = fileTransferService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var files = await _fileTransferService.GetUserFilesAsync(string.Empty, isAdmin: true);
            var users = await _fileTransferService.GetAllUsersAsync();

            var model = new AdminDashboardViewModel
            {
                TotalUsers = users.Count(),
                TotalFiles = files.Count(),
                PublicFilesCount = files.Count(f => f.AccessType == Domain.Enums.AccessType.Public),
                PrivateFilesCount = files.Count(f => f.AccessType == Domain.Enums.AccessType.Private),
                SharedFilesCount = files.Count(f => f.AccessType == Domain.Enums.AccessType.Shared),
                RecentFiles = files.Take(10).ToList()
            };

            return View(model);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _fileTransferService.GetAllUsersAsync();
            var userViewModels = users.Select(u => new UserManagementViewModel
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email ?? "",
                Role = u.Role,
                FilesCount = u.UploadedFiles?.Count ?? 0
            }).ToList();

            return View(userViewModels);
        }

        public async Task<IActionResult> Files()
        {
            var files = await _fileTransferService.GetUserFilesAsync(string.Empty, isAdmin: true);
            return View(files);
        }
    }
}
