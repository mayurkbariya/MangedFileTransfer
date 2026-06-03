using System.Collections.Generic;
using MangedFileTransfer.Domain.Entities;

namespace MangedFileTransfer.Presentation.ViewModels
{
    public class FileListViewModel
    {
        public IEnumerable<FileRecord> Files { get; set; } = new List<FileRecord>();
        public bool IsAdmin { get; set; }
        public string? CurrentUserId { get; set; }
    }
}
