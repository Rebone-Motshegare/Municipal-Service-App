//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;

namespace ThusanangReportApp.Domain
{
    /// <summary>
    /// Represents a service request submitted by a user
    /// </summary>
    public class ServiceRequest : IComparable<ServiceRequest>
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string RequestedBy { get; set; } = string.Empty;
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;
        public ServiceRequestPriority Priority { get; set; } = ServiceRequestPriority.Medium;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime? DateCompleted { get; set; }
        public string AssignedTo { get; set; } = string.Empty;
        public int ProgressPercentage { get; set; } = 0;

        // For graph relationships - related service requests
        public List<string> RelatedRequestIds { get; set; } = new();

        public int CompareTo(ServiceRequest? other)
        {
            if (other == null) return 1;
            // Compare by ID for BST ordering
            return string.Compare(this.Id, other.Id, StringComparison.Ordinal);
        }

        public override string ToString()
        {
            return $"[{Id.Substring(0, 8)}] {Title} - {Status} ({Priority})";
        }

        public string GetStatusIcon()
        {
            return Status switch
            {
                ServiceRequestStatus.Pending => "?",
                ServiceRequestStatus.InProgress => "??",
                ServiceRequestStatus.Completed => "?",
                ServiceRequestStatus.Rejected => "?",
                ServiceRequestStatus.OnHold => "??",
                _ => "?"
            };
        }
    }

    public enum ServiceRequestStatus
    {
        Pending,
        InProgress,
        OnHold,
        Completed,
        Rejected
    }

    public enum ServiceRequestPriority
    {
        Low = 3,
        Medium = 2,
        High = 1,
        Critical = 0
    }
}
