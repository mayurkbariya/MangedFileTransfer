using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MangedFileTransfer.Domain.Enums;

namespace MangedFileTransfer.Presentation.ViewModels
{
    public class FileUploadViewModel
    {
        [Required]
        [Display(Name = "Select File")]
        public IFormFile? File { get; set; }

        [Required]
        [Display(Name = "Access Type")]
        public AccessType AccessType { get; set; } = AccessType.Private;
    }
}
