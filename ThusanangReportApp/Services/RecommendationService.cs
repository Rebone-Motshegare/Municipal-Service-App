//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System.Collections.Generic;
using System.Linq;

namespace ThusanangReportApp.Services
{
    // Tracks recent search queries for recommendations (simple)
    public class RecommendationService
    {
        private readonly LinkedList<string> recent = new();
        private readonly int capacity;

        public RecommendationService(int capacity = 15) { this.capacity = capacity; }

        public void AddSearch(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return;
            var q = query.Trim().ToLowerInvariant();

            // move duplicate to front
            var node = recent.FirstOrDefault(x => x == q);
            if (node != null) recent.Remove(node);
            recent.AddFirst(q);
            if (recent.Count > capacity) recent.RemoveLast();
        }

        public IEnumerable<string> GetRecent() => recent.ToList();
    }

    // small helper for LinkedList FirstOrDefault with predicate
    static class LinkedListExtensions
    {
        public static T? FirstOrDefault<T>(this LinkedList<T> list, System.Predicate<T> match)
        {
            var n = list.First;
            while (n != null)
            {
                if (match(n.Value)) return n.Value;
                n = n.Next;
            }
            return default;
        }
    }
}

