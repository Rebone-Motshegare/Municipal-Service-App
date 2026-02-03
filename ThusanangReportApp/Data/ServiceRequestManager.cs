//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
//GeeksforGeeks. (n.d.). Introduction to Data Structures. https://www.geeksforgeeks.org/data-structures/
//GeeksforGeeks. (n.d.). Time Complexity and Space Complexity. https://www.geeksforgeeks.org/time-complexity-and-space-complexity/
//GeeksforGeeks. (n.d.). Analysis of Algorithms | Big-O analysis. https://www.geeksforgeeks.org/analysis-of-algorithms-set-1-asymptotic-analysis/
using System;
using System.Collections.Generic;
using System.Linq;
using ThusanangReportApp.Domain;
using ThusanangReportApp.Data.Trees;

namespace ThusanangReportApp.Data
{
    /// <summary>
    /// Manages service requests using advanced data structures:
    /// - BST for O(log n) search by ID
    /// - Min-Heap for priority-based retrieval
    /// - Graph for relationship management
    /// </summary>
    public class ServiceRequestManager
    {
        // Binary Search Tree for efficient ID-based lookups
        private readonly ServiceRequestBST bst;
        
        // Min-Heap for priority queue functionality
        private readonly ServiceRequestMinHeap priorityHeap;
        
        // Graph for managing relationships between requests
        private readonly ServiceRequestGraph graph;

        public static ServiceRequestManager Instance { get; } = new ServiceRequestManager();

        private ServiceRequestManager()
        {
            bst = new ServiceRequestBST();
            priorityHeap = new ServiceRequestMinHeap();
            graph = new ServiceRequestGraph();
            
            SeedSampleRequests();
        }

        /// <summary>
        /// Add a new service request to all data structures
        /// </summary>
        public void AddRequest(ServiceRequest request)
        {
            if (request == null) return;

            bst.Insert(request);
            priorityHeap.Insert(request);
            graph.AddVertex(request);
        }

        /// <summary>
        /// Search for a request by ID using BST - O(log n)
        /// </summary>
        public ServiceRequest? SearchById(string id)
        {
            return bst.Search(id);
        }

        /// <summary>
        /// Get all requests sorted by ID (BST in-order traversal)
        /// </summary>
        public List<ServiceRequest> GetAllSortedById()
        {
            return bst.InOrderTraversal();
        }

        /// <summary>
        /// Get all requests sorted by priority (using Min-Heap)
        /// </summary>
        public List<ServiceRequest> GetAllSortedByPriority()
        {
            return priorityHeap.GetSortedByPriority();
        }

        /// <summary>
        /// Get highest priority pending request
        /// </summary>
        public ServiceRequest? GetHighestPriorityRequest()
        {
            return priorityHeap.Peek();
        }

        /// <summary>
        /// Get requests by status
        /// </summary>
        public List<ServiceRequest> GetRequestsByStatus(ServiceRequestStatus status)
        {
            return bst.InOrderTraversal()
                .Where(r => r.Status == status)
                .ToList();
        }

        /// <summary>
        /// Get requests by user
        /// </summary>
        public List<ServiceRequest> GetRequestsByUser(string userName)
        {
            return bst.InOrderTraversal()
                .Where(r => r.RequestedBy.Equals(userName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Link two related service requests (adds edge in graph)
        /// </summary>
        public void LinkRelatedRequests(string requestId1, string requestId2, int relationWeight = 1)
        {
            graph.AddEdge(requestId1, requestId2, relationWeight);
        }

        /// <summary>
        /// Get related requests using BFS graph traversal
        /// </summary>
        public List<ServiceRequest> GetRelatedRequests(string requestId)
        {
            return graph.BFSTraversal(requestId);
        }

        /// <summary>
        /// Get neighbors (directly related) requests
        /// </summary>
        public List<ServiceRequest> GetDirectlyRelatedRequests(string requestId)
        {
            return graph.GetNeighbors(requestId);
        }

        /// <summary>
        /// Get Minimum Spanning Tree for optimal request relationship visualization
        /// </summary>
        public List<MSTEdge> GetRequestRelationshipMST()
        {
            return graph.GetMinimumSpanningTree();
        }

        /// <summary>
        /// Find shortest relationship path between two requests
        /// </summary>
        public List<ServiceRequest> FindConnectionPath(string fromId, string toId)
        {
            return graph.FindShortestPath(fromId, toId);
        }

        /// <summary>
        /// Update request status
        /// </summary>
        public bool UpdateRequestStatus(string id, ServiceRequestStatus newStatus)
        {
            var request = bst.Search(id);
            if (request == null) return false;

            request.Status = newStatus;
            
            if (newStatus == ServiceRequestStatus.Completed)
            {
                request.DateCompleted = DateTime.Now;
                request.ProgressPercentage = 100;
            }

            return true;
        }

        /// <summary>
        /// Update request progress
        /// </summary>
        public bool UpdateProgress(string id, int percentage)
        {
            var request = bst.Search(id);
            if (request == null) return false;

            request.ProgressPercentage = Math.Clamp(percentage, 0, 100);
            
            if (percentage >= 100)
            {
                request.Status = ServiceRequestStatus.Completed;
                request.DateCompleted = DateTime.Now;
            }
            else if (percentage > 0 && request.Status == ServiceRequestStatus.Pending)
            {
                request.Status = ServiceRequestStatus.InProgress;
            }

            return true;
        }

        /// <summary>
        /// Get statistics about service requests
        /// </summary>
        public ServiceRequestStatistics GetStatistics()
        {
            var all = bst.InOrderTraversal();
            
            return new ServiceRequestStatistics
            {
                TotalRequests = all.Count,
                PendingCount = all.Count(r => r.Status == ServiceRequestStatus.Pending),
                InProgressCount = all.Count(r => r.Status == ServiceRequestStatus.InProgress),
                CompletedCount = all.Count(r => r.Status == ServiceRequestStatus.Completed),
                OnHoldCount = all.Count(r => r.Status == ServiceRequestStatus.OnHold),
                RejectedCount = all.Count(r => r.Status == ServiceRequestStatus.Rejected),
                BSTHeight = bst.GetHeight(),
                GraphVertexCount = graph.VertexCount,
                GraphEdgeCount = graph.EdgeCount,
                AverageCompletionDays = CalculateAverageCompletionDays(all)
            };
        }

        private double CalculateAverageCompletionDays(List<ServiceRequest> requests)
        {
            var completed = requests
                .Where(r => r.Status == ServiceRequestStatus.Completed && r.DateCompleted.HasValue)
                .ToList();

            if (completed.Count == 0) return 0;

            return completed.Average(r => (r.DateCompleted!.Value - r.DateSubmitted).TotalDays);
        }

        /// <summary>
        /// Seed sample service requests for demonstration
        /// </summary>
        private void SeedSampleRequests()
        {
            // Create diverse sample requests
            var requests = new List<ServiceRequest>
            {
                new ServiceRequest
                {
                    Title = "Water Leak on Main Street",
                    Description = "Large water leak causing flooding on Main Street near the intersection",
                    RequestedBy = "John Smith",
                    DateSubmitted = DateTime.Now.AddDays(-15),
                    Status = ServiceRequestStatus.Completed,
                    Priority = ServiceRequestPriority.High,
                    Category = "Water",
                    Location = "Main Street",
                    AssignedTo = "Water Department",
                    ProgressPercentage = 100,
                    DateCompleted = DateTime.Now.AddDays(-2)
                },
                new ServiceRequest
                {
                    Title = "Pothole Repair - Oak Avenue",
                    Description = "Multiple deep potholes on Oak Avenue causing vehicle damage",
                    RequestedBy = "Mary Johnson",
                    DateSubmitted = DateTime.Now.AddDays(-10),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Roads",
                    Location = "Oak Avenue",
                    AssignedTo = "Road Maintenance",
                    ProgressPercentage = 65
                },
                new ServiceRequest
                {
                    Title = "Broken Street Light - Park Road",
                    Description = "Street light not working, creating safety hazard at night",
                    RequestedBy = "Robert Brown",
                    DateSubmitted = DateTime.Now.AddDays(-5),
                    Status = ServiceRequestStatus.Pending,
                    Priority = ServiceRequestPriority.High,
                    Category = "Electricity",
                    Location = "Park Road",
                    AssignedTo = "Electrical Services",
                    ProgressPercentage = 0
                },
                new ServiceRequest
                {
                    Title = "Garbage Collection Missed",
                    Description = "Garbage not collected for two weeks in residential area",
                    RequestedBy = "Sarah Davis",
                    DateSubmitted = DateTime.Now.AddDays(-7),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Sanitation",
                    Location = "Residential Zone A",
                    AssignedTo = "Waste Management",
                    ProgressPercentage = 30
                },
                new ServiceRequest
                {
                    Title = "Park Vandalism",
                    Description = "Playground equipment damaged and graffiti on park benches",
                    RequestedBy = "Michael Wilson",
                    DateSubmitted = DateTime.Now.AddDays(-12),
                    Status = ServiceRequestStatus.Completed,
                    Priority = ServiceRequestPriority.Low,
                    Category = "Parks",
                    Location = "Central Park",
                    AssignedTo = "Parks Department",
                    ProgressPercentage = 100,
                    DateCompleted = DateTime.Now.AddDays(-3)
                },
                new ServiceRequest
                {
                    Title = "Emergency Gas Leak",
                    Description = "Strong gas smell reported in commercial district",
                    RequestedBy = "Emergency Services",
                    DateSubmitted = DateTime.Now.AddHours(-2),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.Critical,
                    Category = "Gas",
                    Location = "Commercial District",
                    AssignedTo = "Gas Emergency Team",
                    ProgressPercentage = 80
                },
                new ServiceRequest
                {
                    Title = "Sidewalk Repair Needed",
                    Description = "Cracked and uneven sidewalk creating tripping hazard",
                    RequestedBy = "Jennifer Lee",
                    DateSubmitted = DateTime.Now.AddDays(-20),
                    Status = ServiceRequestStatus.OnHold,
                    Priority = ServiceRequestPriority.Low,
                    Category = "Sidewalks",
                    Location = "Elm Street",
                    AssignedTo = "Construction",
                    ProgressPercentage = 20
                },
                new ServiceRequest
                {
                    Title = "Tree Trimming Request",
                    Description = "Overgrown tree branches blocking road signs and power lines",
                    RequestedBy = "David Martinez",
                    DateSubmitted = DateTime.Now.AddDays(-8),
                    Status = ServiceRequestStatus.Pending,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Forestry",
                    Location = "Maple Drive",
                    AssignedTo = "",
                    ProgressPercentage = 0
                },
                new ServiceRequest
                {
                    Title = "Noise Complaint - Construction",
                    Description = "Construction work continuing past permitted hours",
                    RequestedBy = "Lisa Anderson",
                    DateSubmitted = DateTime.Now.AddDays(-3),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Enforcement",
                    Location = "Industrial Area",
                    AssignedTo = "Code Enforcement",
                    ProgressPercentage = 50
                },
                new ServiceRequest
                {
                    Title = "Traffic Light Malfunction",
                    Description = "Traffic light stuck on red, causing traffic backup",
                    RequestedBy = "Police Department",
                    DateSubmitted = DateTime.Now.AddHours(-6),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.High,
                    Category = "Traffic",
                    Location = "Highway Intersection",
                    AssignedTo = "Traffic Control",
                    ProgressPercentage = 90
                },
                new ServiceRequest
                {
                    Title = "Stray Animal Issue",
                    Description = "Pack of stray dogs in residential neighborhood",
                    RequestedBy = "Community Watch",
                    DateSubmitted = DateTime.Now.AddDays(-4),
                    Status = ServiceRequestStatus.Pending,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Animal Control",
                    Location = "Residential Zone B",
                    AssignedTo = "",
                    ProgressPercentage = 0
                },
                new ServiceRequest
                {
                    Title = "Building Permit Inquiry",
                    Description = "Question about residential addition permit requirements",
                    RequestedBy = "Thomas White",
                    DateSubmitted = DateTime.Now.AddDays(-6),
                    Status = ServiceRequestStatus.Completed,
                    Priority = ServiceRequestPriority.Low,
                    Category = "Permits",
                    Location = "Planning Office",
                    AssignedTo = "Planning Department",
                    ProgressPercentage = 100,
                    DateCompleted = DateTime.Now.AddDays(-4)
                },
                new ServiceRequest
                {
                    Title = "Flooded Storm Drain",
                    Description = "Storm drain overflowing after heavy rain",
                    RequestedBy = "Public Works",
                    DateSubmitted = DateTime.Now.AddHours(-12),
                    Status = ServiceRequestStatus.InProgress,
                    Priority = ServiceRequestPriority.High,
                    Category = "Drainage",
                    Location = "Low-lying Area",
                    AssignedTo = "Drainage Team",
                    ProgressPercentage = 40
                },
                new ServiceRequest
                {
                    Title = "Illegal Dumping Site",
                    Description = "Large amount of construction debris illegally dumped",
                    RequestedBy = "Environmental Watch",
                    DateSubmitted = DateTime.Now.AddDays(-9),
                    Status = ServiceRequestStatus.Pending,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Environment",
                    Location = "Rural Road 45",
                    AssignedTo = "",
                    ProgressPercentage = 0
                },
                new ServiceRequest
                {
                    Title = "Fire Hydrant Inspection",
                    Description = "Routine fire hydrant inspection and maintenance required",
                    RequestedBy = "Fire Department",
                    DateSubmitted = DateTime.Now.AddDays(-14),
                    Status = ServiceRequestStatus.Completed,
                    Priority = ServiceRequestPriority.Medium,
                    Category = "Fire Safety",
                    Location = "Various Locations",
                    AssignedTo = "Fire Safety Team",
                    ProgressPercentage = 100,
                    DateCompleted = DateTime.Now.AddDays(-7)
                }
            };

            // Add all requests to data structures
            foreach (var request in requests)
            {
                AddRequest(request);
            }

            // Create some relationships for graph demonstration
            var allRequests = bst.InOrderTraversal();
            if (allRequests.Count >= 5)
            {
                // Link related infrastructure requests
                LinkRelatedRequests(allRequests[0].Id, allRequests[1].Id, 2); // Water leak -> Pothole (road damage)
                LinkRelatedRequests(allRequests[1].Id, allRequests[6].Id, 3); // Pothole -> Sidewalk repair
                LinkRelatedRequests(allRequests[2].Id, allRequests[9].Id, 2); // Street light -> Traffic light (electrical)
                LinkRelatedRequests(allRequests[3].Id, allRequests[13].Id, 1); // Garbage -> Illegal dumping
                LinkRelatedRequests(allRequests[5].Id, allRequests[12].Id, 3); // Gas leak -> Storm drain (underground utilities)
            }
        }
    }

    /// <summary>
    /// Statistics about service requests
    /// </summary>
    public class ServiceRequestStatistics
    {
        public int TotalRequests { get; set; }
        public int PendingCount { get; set; }
        public int InProgressCount { get; set; }
        public int CompletedCount { get; set; }
        public int OnHoldCount { get; set; }
        public int RejectedCount { get; set; }
        public int BSTHeight { get; set; }
        public int GraphVertexCount { get; set; }
        public int GraphEdgeCount { get; set; }
        public double AverageCompletionDays { get; set; }
    }
}
