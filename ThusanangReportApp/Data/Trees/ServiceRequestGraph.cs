//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
//GeeksforGeeks. (n.d.). Graph Data Structure And Algorithms. https://www.geeksforgeeks.org/graph-data-structure-and-algorithms/
//GeeksforGeeks. (n.d.). Breadth First Search or BFS for a Graph. https://www.geeksforgeeks.org/breadth-first-search-or-bfs-for-a-graph/
//GeeksforGeeks. (n.d.). Depth First Search or DFS for a Graph. https://www.geeksforgeeks.org/depth-first-search-or-dfs-for-a-graph/
//GeeksforGeeks. (n.d.). Prim's Minimum Spanning Tree (MST). https://www.geeksforgeeks.org/prims-minimum-spanning-tree-mst-greedy-algo-5/
//GeeksforGeeks. (n.d.). Dijkstra's Shortest Path Algorithm. https://www.geeksforgeeks.org/dijkstras-shortest-path-algorithm-greedy-algo-7/
//GeeksforGeeks. (n.d.). Applications of Minimum Spanning Tree. https://www.geeksforgeeks.org/applications-of-minimum-spanning-tree/
using System;
using System.Collections.Generic;
using System.Linq;
using ThusanangReportApp.Domain;

namespace ThusanangReportApp.Data.Trees
{
    /// <summary>
    /// Graph implementation for managing related service requests
    /// Supports graph traversal (BFS, DFS) and minimum spanning tree
    /// </summary>
    public class ServiceRequestGraph
    {
        // Adjacency list representation
        private Dictionary<string, List<GraphEdge>> adjacencyList;
        private Dictionary<string, ServiceRequest> vertices;

        public int VertexCount => vertices.Count;
        public int EdgeCount { get; private set; }

        public ServiceRequestGraph()
        {
            adjacencyList = new Dictionary<string, List<GraphEdge>>();
            vertices = new Dictionary<string, ServiceRequest>();
            EdgeCount = 0;
        }

        /// <summary>
        /// Add a service request as a vertex
        /// </summary>
        public void AddVertex(ServiceRequest request)
        {
            if (request == null || vertices.ContainsKey(request.Id)) return;

            vertices[request.Id] = request;
            adjacencyList[request.Id] = new List<GraphEdge>();
        }

        /// <summary>
        /// Add an edge (relationship) between two service requests
        /// </summary>
        public void AddEdge(string fromId, string toId, int weight = 1)
        {
            if (!vertices.ContainsKey(fromId) || !vertices.ContainsKey(toId)) return;

            adjacencyList[fromId].Add(new GraphEdge(toId, weight));
            adjacencyList[toId].Add(new GraphEdge(fromId, weight)); // Undirected graph
            EdgeCount++;
        }

        /// <summary>
        /// Get a service request by ID
        /// </summary>
        public ServiceRequest? GetVertex(string id)
        {
            return vertices.TryGetValue(id, out var request) ? request : null;
        }

        /// <summary>
        /// Get all vertices
        /// </summary>
        public List<ServiceRequest> GetAllVertices()
        {
            return vertices.Values.ToList();
        }

        /// <summary>
        /// Get neighbors (related requests) of a given request
        /// </summary>
        public List<ServiceRequest> GetNeighbors(string id)
        {
            if (!adjacencyList.ContainsKey(id)) return new List<ServiceRequest>();

            return adjacencyList[id]
                .Select(edge => vertices[edge.ToId])
                .ToList();
        }

        /// <summary>
        /// Breadth-First Search traversal starting from a given request
        /// </summary>
        public List<ServiceRequest> BFSTraversal(string startId)
        {
            if (!vertices.ContainsKey(startId)) return new List<ServiceRequest>();

            var result = new List<ServiceRequest>();
            var visited = new HashSet<string>();
            var queue = new Queue<string>();

            queue.Enqueue(startId);
            visited.Add(startId);

            while (queue.Count > 0)
            {
                string currentId = queue.Dequeue();
                result.Add(vertices[currentId]);

                foreach (var edge in adjacencyList[currentId])
                {
                    if (!visited.Contains(edge.ToId))
                    {
                        visited.Add(edge.ToId);
                        queue.Enqueue(edge.ToId);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Depth-First Search traversal starting from a given request
        /// </summary>
        public List<ServiceRequest> DFSTraversal(string startId)
        {
            if (!vertices.ContainsKey(startId)) return new List<ServiceRequest>();

            var result = new List<ServiceRequest>();
            var visited = new HashSet<string>();

            DFSRecursive(startId, visited, result);

            return result;
        }

        private void DFSRecursive(string currentId, HashSet<string> visited, List<ServiceRequest> result)
        {
            visited.Add(currentId);
            result.Add(vertices[currentId]);

            foreach (var edge in adjacencyList[currentId])
            {
                if (!visited.Contains(edge.ToId))
                {
                    DFSRecursive(edge.ToId, visited, result);
                }
            }
        }

        /// <summary>
        /// Find Minimum Spanning Tree using Prim's algorithm
        /// Returns edges that form the MST
        /// </summary>
        public List<MSTEdge> GetMinimumSpanningTree()
        {
            if (vertices.Count == 0) return new List<MSTEdge>();

            var mstEdges = new List<MSTEdge>();
            var visited = new HashSet<string>();
            var priorityQueue = new PriorityQueue<MSTEdge, int>();

            // Start from first vertex
            string startId = vertices.Keys.First();
            visited.Add(startId);

            // Add all edges from start vertex to priority queue
            foreach (var edge in adjacencyList[startId])
            {
                priorityQueue.Enqueue(
                    new MSTEdge(startId, edge.ToId, edge.Weight),
                    edge.Weight
                );
            }

            // Prim's algorithm
            while (priorityQueue.Count > 0 && visited.Count < vertices.Count)
            {
                var minEdge = priorityQueue.Dequeue();

                if (visited.Contains(minEdge.ToId))
                    continue;

                mstEdges.Add(minEdge);
                visited.Add(minEdge.ToId);

                // Add new edges to queue
                foreach (var edge in adjacencyList[minEdge.ToId])
                {
                    if (!visited.Contains(edge.ToId))
                    {
                        priorityQueue.Enqueue(
                            new MSTEdge(minEdge.ToId, edge.ToId, edge.Weight),
                            edge.Weight
                        );
                    }
                }
            }

            return mstEdges;
        }

        /// <summary>
        /// Get total weight of MST
        /// </summary>
        public int GetMSTTotalWeight()
        {
            var mst = GetMinimumSpanningTree();
            return mst.Sum(edge => edge.Weight);
        }

        /// <summary>
        /// Find shortest path between two requests using Dijkstra's algorithm
        /// </summary>
        public List<ServiceRequest> FindShortestPath(string startId, string endId)
        {
            if (!vertices.ContainsKey(startId) || !vertices.ContainsKey(endId))
                return new List<ServiceRequest>();

            var distances = new Dictionary<string, int>();
            var previous = new Dictionary<string, string?>();
            var unvisited = new HashSet<string>(vertices.Keys);

            // Initialize distances
            foreach (var id in vertices.Keys)
            {
                distances[id] = int.MaxValue;
                previous[id] = null;
            }
            distances[startId] = 0;

            while (unvisited.Count > 0)
            {
                // Find vertex with minimum distance
                string? current = null;
                int minDistance = int.MaxValue;
                foreach (var id in unvisited)
                {
                    if (distances[id] < minDistance)
                    {
                        minDistance = distances[id];
                        current = id;
                    }
                }

                if (current == null || distances[current] == int.MaxValue)
                    break;

                unvisited.Remove(current);

                if (current == endId)
                    break;

                // Update distances to neighbors
                foreach (var edge in adjacencyList[current])
                {
                    int alt = distances[current] + edge.Weight;
                    if (alt < distances[edge.ToId])
                    {
                        distances[edge.ToId] = alt;
                        previous[edge.ToId] = current;
                    }
                }
            }

            // Reconstruct path
            var path = new List<ServiceRequest>();
            string? node = endId;
            while (node != null)
            {
                path.Insert(0, vertices[node]);
                node = previous[node];
            }

            return path.Count > 0 && path[0].Id == startId ? path : new List<ServiceRequest>();
        }
    }

    /// <summary>
    /// Represents an edge in the graph
    /// </summary>
    public class GraphEdge
    {
        public string ToId { get; set; }
        public int Weight { get; set; }

        public GraphEdge(string toId, int weight)
        {
            ToId = toId;
            Weight = weight;
        }
    }

    /// <summary>
    /// Represents an edge in the Minimum Spanning Tree
    /// </summary>
    public class MSTEdge
    {
        public string FromId { get; set; }
        public string ToId { get; set; }
        public int Weight { get; set; }

        public MSTEdge(string fromId, string toId, int weight)
        {
            FromId = fromId;
            ToId = toId;
            Weight = weight;
        }
    }
}
