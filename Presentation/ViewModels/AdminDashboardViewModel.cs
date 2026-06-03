using System.Collections.Generic;
using MangedFileTransfer.Domain.Entities;

namespace MangedFileTransfer.Presentation.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalFiles { get; set; }
        public int PublicFilesCount { get; set; }
        public int PrivateFilesCount { get; set; }
        public int SharedFilesCount { get; set; }
        public List<FileRecord> RecentFiles { get; set; } = new();
    }
}
