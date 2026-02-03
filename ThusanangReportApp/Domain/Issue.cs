using System;
using System.Collections.Generic;

namespace ThusanangReportApp.Domain
{
    // Minimal Issue model for Report Issues feature compatibility
    public class Issue
    {
        public string Reference { get; set; } = Guid.NewGuid().ToString();
        public string Location { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> AttachmentPaths { get; set; } = new List<string>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

