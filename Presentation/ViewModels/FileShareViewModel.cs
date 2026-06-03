using System.ComponentModel.DataAnnotations;

namespace MangedFileTransfer.Presentation.ViewModels
{
    public class FileShareViewModel
    {
        public int FileId { get; set; }
        public string FileName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Share with User (Email)")]
        public string ShareWithEmail { get; set; } = string.Empty;
    }
}
