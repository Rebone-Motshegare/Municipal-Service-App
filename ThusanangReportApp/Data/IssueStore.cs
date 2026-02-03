//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System.Collections.Generic;
using ThusanangReportApp.Domain;

namespace ThusanangReportApp.Data
{
    // Simple in-memory store for issues (Part 1 compatibility)
    public class IssueStore
    {
        private readonly List<Issue> _issues = new();

        public void Add(Issue issue)
        {
            if (issue != null) _issues.Add(issue);
        }

        public IEnumerable<Issue> GetAll() => _issues;
    }
}

