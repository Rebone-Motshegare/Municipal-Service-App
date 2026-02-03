using System;

namespace ThusanangReportApp.Domain
{
    // Simple Event model
    public class Event
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string? MediaPath { get; set; } // optional path to image/flyer

        public override string ToString() => $"{Title} - {Date:yyyy-MM-dd} [{Category}]";
    }
}

