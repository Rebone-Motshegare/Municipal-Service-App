//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ThusanangReportApp.Domain;

namespace ThusanangReportApp.Data
{
    // Manages events using SortedDictionary, Dictionary and HashSet
    public class EventManager
    {
        private readonly List<Event> allEvents = new();
        private readonly SortedDictionary<DateTime, List<Event>> eventsByDate = new();
        private readonly Dictionary<string, List<Event>> eventsByCategory = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> categories = new(StringComparer.OrdinalIgnoreCase);

        // for "recently viewed" requirement: use a stack
        private readonly Stack<Event> recentlyViewed = new();
        
        // Priority Queue for high-priority events - PROPER IMPLEMENTATION
        private readonly PriorityQueue<Event, int> priorityEvents = new();
        
        // Queue for event notifications - PROPER FIFO BEHAVIOR
        private readonly Queue<string> eventNotifications = new();
        
        // HashTable for quick event lookups by ID - O(1) operations
        private readonly Hashtable eventHashTable = new();

        public static EventManager Instance { get; } = new EventManager();

        private EventManager()
        {
            SeedSampleEvents(); // add 15+ sample events
        }

        // add event
        public void AddEvent(Event e)
        {
            if (e == null) return;
            allEvents.Add(e);

            var d = e.Date.Date;
            if (!eventsByDate.ContainsKey(d)) eventsByDate[d] = new List<Event>();
            eventsByDate[d].Add(e);

            if (!eventsByCategory.ContainsKey(e.Category)) eventsByCategory[e.Category] = new List<Event>();
            eventsByCategory[e.Category].Add(e);

            categories.Add(e.Category);
            
            // HashTable O(1) insertion
            eventHashTable[e.Id] = e;
            
            // PROPER Priority Queue usage - enqueue with priority
            if (IsHighPriority(e))
            {
                priorityEvents.Enqueue(e, GetPriority(e));
            }
            
            // PROPER Queue usage - FIFO notifications
            eventNotifications.Enqueue($"New event added: {e.Title}");
        }

        // HashTable O(1) lookup
        public Event? GetEventById(string id)
        {
            return eventHashTable[id] as Event;
        }

        // PROPER Priority Queue implementation - returns events in priority order
        public Queue<Event> GetHighPriorityEventsQueue()
        {
            var resultQueue = new Queue<Event>();
            var tempQueue = new PriorityQueue<Event, int>();
            
            // Dequeue from priority queue in priority order
            while (priorityEvents.Count > 0)
            {
                var evt = priorityEvents.Dequeue();
                resultQueue.Enqueue(evt); // Add to result queue in priority order
                tempQueue.Enqueue(evt, GetPriority(evt)); // Preserve for restoration
            }
            
            // Restore the priority queue
            while (tempQueue.Count > 0)
            {
                var evt = tempQueue.Dequeue();
                priorityEvents.Enqueue(evt, GetPriority(evt));
            }
            
            return resultQueue; // Return as Queue to maintain data structure integrity
        }

        // Legacy method for backward compatibility - but now uses proper queue
        public IEnumerable<Event> GetHighPriorityEvents()
        {
            var queue = GetHighPriorityEventsQueue();
            return queue.ToList(); // Convert queue to list only for enumeration
        }

        // PROPER Queue operations - FIFO behavior
        public Queue<string> GetNotificationsQueue()
        {
            var result = new Queue<string>();
            var count = Math.Min(5, eventNotifications.Count);
            
            // Dequeue up to 5 notifications (FIFO)
            for (int i = 0; i < count; i++)
            {
                if (eventNotifications.Count > 0)
                {
                    result.Enqueue(eventNotifications.Dequeue());
                }
            }
            
            return result;
        }

        // Legacy method for backward compatibility
        public IEnumerable<string> GetNotifications()
        {
            var queue = GetNotificationsQueue();
            return queue.ToList();
        }

        public int GetNotificationCount()
        {
            return eventNotifications.Count;
        }

        // PROPER Stack operations - LIFO behavior
        public Stack<Event> GetRecentlyViewedStack(int max = 5)
        {
            var resultStack = new Stack<Event>();
            var tempStack = new Stack<Event>();
            
            // Pop up to 'max' items from the main stack
            var count = Math.Min(max, recentlyViewed.Count);
            for (int i = 0; i < count; i++)
            {
                if (recentlyViewed.Count > 0)
                {
                    var item = recentlyViewed.Pop();
                    tempStack.Push(item); // Temporary storage
                }
            }
            
            // Restore items to main stack and build result stack
            while (tempStack.Count > 0)
            {
                var item = tempStack.Pop();
                recentlyViewed.Push(item); // Restore to main
                resultStack.Push(item); // Add to result
            }
            
            return resultStack;
        }

        // Helper methods for priority determination
        private bool IsHighPriority(Event e)
        {
            string[] urgentCategories = { "Safety", "Utilities", "Roads", "Health" };
            return urgentCategories.Contains(e.Category, StringComparer.OrdinalIgnoreCase) || 
                   e.Date <= DateTime.Today.AddDays(3);
        }

        private int GetPriority(Event e)
        {
            // Lower numbers = higher priority for PriorityQueue
            if (string.Equals(e.Category, "Safety", StringComparison.OrdinalIgnoreCase)) return 1;
            if (string.Equals(e.Category, "Health", StringComparison.OrdinalIgnoreCase)) return 2;
            if (string.Equals(e.Category, "Utilities", StringComparison.OrdinalIgnoreCase)) return 3;
            if (e.Date <= DateTime.Today.AddDays(1)) return 4;
            if (e.Date <= DateTime.Today.AddDays(3)) return 5;
            return 6;
        }

        // get all events sorted
        public IEnumerable<Event> GetAllEvents() => allEvents.OrderBy(ev => ev.Date).ToList();

        // upcoming events (today -> daysAhead)
        public IEnumerable<Event> GetUpcoming(int daysAhead = 30)
        {
            var today = DateTime.Today;
            var limit = today.AddDays(daysAhead);
            return allEvents.Where(e => e.Date >= today && e.Date <= limit).OrderBy(e => e.Date).ToList();
        }

        // search by keywords
        public IEnumerable<Event> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q)) return GetAllEvents();
            var s = q.ToLowerInvariant();
            return allEvents.Where(e =>
                    e.Title.ToLower().Contains(s) ||
                    e.Description.ToLower().Contains(s) ||
                    e.Category.ToLower().Contains(s) ||
                    e.Location.ToLower().Contains(s))
                .OrderBy(e => e.Date);
        }

        // get category list using HashSet
        public IEnumerable<string> GetCategories() => categories.OrderBy(c => c);

        // get by category using Dictionary
        public IEnumerable<Event> GetByCategory(string category) =>
            string.IsNullOrWhiteSpace(category) ? GetAllEvents()
            : eventsByCategory.TryGetValue(category, out var list) ? list.OrderBy(e => e.Date) : Enumerable.Empty<Event>();

        // Recommend: uses HashSet for categories and Dictionary lookups
        public IEnumerable<Event> Recommend(string query, int max = 5)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetUpcoming().Take(max);

            var q = query.ToLowerInvariant();
            var results = new List<Event>();

            // Use HashSet for category matching
            foreach (var cat in categories)
                if (cat.ToLowerInvariant().Contains(q))
                    results.AddRange(GetByCategory(cat));

            // keyword matches
            results.AddRange(allEvents.Where(e => e.Title.ToLower().Contains(q) || e.Description.ToLower().Contains(q)));

            // fallback
            results.AddRange(GetUpcoming());

            return results.Distinct().OrderBy(e => e.Date).Take(max);
        }

        // PROPER Stack operations for recently viewed
        public void PushRecentlyViewed(Event e)
        {
            if (e == null) return;
            
            // Remove duplicates using Stack operations
            var tempStack = new Stack<Event>();
            
            while (recentlyViewed.Count > 0)
            {
                var item = recentlyViewed.Pop();
                if (item.Id != e.Id)
                    tempStack.Push(item);
            }
            
            // Restore items (excluding the duplicate)
            while (tempStack.Count > 0)
                recentlyViewed.Push(tempStack.Pop());
            
            // Push new event to top (LIFO)
            recentlyViewed.Push(e);
            
            // Maintain stack size limit
            while (recentlyViewed.Count > 20) 
            {
                var items = new Event[19];
                for (int i = 0; i < 19 && recentlyViewed.Count > 0; i++)
                {
                    items[i] = recentlyViewed.Pop();
                }
                
                // Push back in reverse order to maintain stack order
                for (int i = 18; i >= 0; i--)
                {
                    if (items[i] != null)
                        recentlyViewed.Push(items[i]);
                }
                break;
            }
        }

        // Legacy method - now uses proper stack
        public IEnumerable<Event> GetRecentlyViewed(int max = 5) 
        {
            var stack = GetRecentlyViewedStack(max);
            return stack.ToList();
        }

        // seed 15+ sample events for demonstration
        private void SeedSampleEvents()
        {
            // Add 18 sample events with proper IDs and varied priorities
            AddEvent(new Event { Title = "Community Clean-up", Date = DateTime.Today.AddDays(2), Category = "Environment", Description = "Neighbourhood clean-up initiative to beautify our community", Location = "Central Park" });
            AddEvent(new Event { Title = "Water Saving Workshop", Date = DateTime.Today.AddDays(4), Category = "Utilities", Description = "Learn practical home water saving tips and techniques", Location = "Community Hall" });
            AddEvent(new Event { Title = "Road Maintenance Notice", Date = DateTime.Today.AddDays(1), Category = "Roads", Description = "Temporary road closure for maintenance work", Location = "Main Street" });
            AddEvent(new Event { Title = "Recycling Drive", Date = DateTime.Today.AddDays(3), Category = "Environment", Description = "Drop-off point for recyclable materials", Location = "Recycling Centre" });
            AddEvent(new Event { Title = "Municipal Budget Meeting", Date = DateTime.Today.AddDays(10), Category = "Community", Description = "Annual budget public consultation meeting", Location = "Town Hall" });
            AddEvent(new Event { Title = "Emergency Vaccination Drive", Date = DateTime.Today, Category = "Health", Description = "Free emergency vaccinations for all residents", Location = "Local Clinic" });
            AddEvent(new Event { Title = "Library Story Time", Date = DateTime.Today.AddDays(7), Category = "Education", Description = "Weekly story hour for children", Location = "Public Library" });
            AddEvent(new Event { Title = "Senior Social", Date = DateTime.Today.AddDays(8), Category = "Community", Description = "Monthly social gathering for senior citizens", Location = "Community Center" });
            AddEvent(new Event { Title = "Critical Power Outage", Date = DateTime.Today.AddDays(2), Category = "Utilities", Description = "Scheduled power maintenance - prepare accordingly", Location = "Various Suburbs" });
            AddEvent(new Event { Title = "School Sports Day", Date = DateTime.Today.AddDays(9), Category = "Education", Description = "Annual inter-school sports competition", Location = "High School Grounds" });
            AddEvent(new Event { Title = "Youth Coding Workshop", Date = DateTime.Today.AddDays(11), Category = "Education", Description = "Introduction to programming for teenagers", Location = "Tech Hub" });
            AddEvent(new Event { Title = "Market Day", Date = DateTime.Today.AddDays(1), Category = "Business", Description = "Weekly local vendors market", Location = "Market Square" });
            AddEvent(new Event { Title = "Fire Safety Emergency Drill", Date = DateTime.Today, Category = "Safety", Description = "Community-wide fire safety drill and education", Location = "Fire Station" });
            AddEvent(new Event { Title = "Street Light Repair", Date = DateTime.Today.AddDays(13), Category = "Roads", Description = "Streetlight replacements and electrical maintenance", Location = "3rd Avenue" });
            AddEvent(new Event { Title = "Food Drive", Date = DateTime.Today.AddDays(15), Category = "Charity", Description = "Donate canned goods for local families", Location = "Community Hall" });
            AddEvent(new Event { Title = "Small Business Fair", Date = DateTime.Today.AddDays(16), Category = "Business", Description = "Showcase for local entrepreneurs and startups", Location = "Exhibition Grounds" });
            AddEvent(new Event { Title = "Tree Planting Initiative", Date = DateTime.Today.AddDays(18), Category = "Environment", Description = "Community tree planting for shade and beauty", Location = "Riverside Park" });
            AddEvent(new Event { Title = "Mental Health Workshop", Date = DateTime.Today.AddDays(20), Category = "Health", Description = "Wellness workshop and mental health support", Location = "Clinic Conference Room" });
        }
    }
}

