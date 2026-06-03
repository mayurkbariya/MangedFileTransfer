using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace MangedFileTransfer.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        // Navigation property for uploaded files
        public virtual ICollection<FileRecord> UploadedFiles { get; set; } = new List<FileRecord>();
    }
}