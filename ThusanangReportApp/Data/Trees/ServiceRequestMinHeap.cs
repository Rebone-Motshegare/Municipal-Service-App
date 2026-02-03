//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
//GeeksforGeeks. (n.d.). Heap Data Structure. https://www.geeksforgeeks.org/heap-data-structure/
//GeeksforGeeks. (n.d.). Min Heap in C#. https://www.geeksforgeeks.org/min-heap-in-csharp/
//GeeksforGeeks. (n.d.). Binary Heap. https://www.geeksforgeeks.org/binary-heap/
//GeeksforGeeks. (n.d.). Building Heap from Array. https://www.geeksforgeeks.org/building-heap-from-array/
using System;
using System.Collections.Generic;
using ThusanangReportApp.Domain;

namespace ThusanangReportApp.Data.Trees
{
    /// <summary>
    /// Min-Heap implementation for managing service requests by priority
    /// Provides O(log n) insert and O(1) access to highest priority request
    /// </summary>
    public class ServiceRequestMinHeap
    {
        private List<ServiceRequest> heap;

        public int Count => heap.Count;

        public ServiceRequestMinHeap()
        {
            heap = new List<ServiceRequest>();
        }

        /// <summary>
        /// Insert a service request - O(log n)
        /// </summary>
        public void Insert(ServiceRequest request)
        {
            if (request == null) return;

            heap.Add(request);
            HeapifyUp(heap.Count - 1);
        }

        /// <summary>
        /// Get the highest priority request without removing - O(1)
        /// </summary>
        public ServiceRequest? Peek()
        {
            if (heap.Count == 0) return null;
            return heap[0];
        }

        /// <summary>
        /// Remove and return the highest priority request - O(log n)
        /// </summary>
        public ServiceRequest? ExtractMin()
        {
            if (heap.Count == 0) return null;

            ServiceRequest min = heap[0];
            
            // Move last element to root
            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            if (heap.Count > 0)
                HeapifyDown(0);

            return min;
        }

        /// <summary>
        /// Get all requests in heap order (maintains heap structure)
        /// </summary>
        public List<ServiceRequest> GetAll()
        {
            return new List<ServiceRequest>(heap);
        }

        /// <summary>
        /// Get requests sorted by priority (destructive - rebuilds heap)
        /// </summary>
        public List<ServiceRequest> GetSortedByPriority()
        {
            var sorted = new List<ServiceRequest>();
            var tempHeap = new List<ServiceRequest>(heap);

            while (heap.Count > 0)
            {
                sorted.Add(ExtractMin()!);
            }

            // Restore original heap
            heap = tempHeap;
            for (int i = 0; i < heap.Count; i++)
            {
                HeapifyUp(i);
            }

            return sorted;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                if (ComparePriority(heap[index], heap[parentIndex]) >= 0)
                    break;

                // Swap
                (heap[index], heap[parentIndex]) = (heap[parentIndex], heap[index]);
                index = parentIndex;
            }
        }

        private void HeapifyDown(int index)
        {
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int smallest = index;

                if (leftChild < heap.Count && ComparePriority(heap[leftChild], heap[smallest]) < 0)
                    smallest = leftChild;

                if (rightChild < heap.Count && ComparePriority(heap[rightChild], heap[smallest]) < 0)
                    smallest = rightChild;

                if (smallest == index)
                    break;

                // Swap
                (heap[index], heap[smallest]) = (heap[smallest], heap[index]);
                index = smallest;
            }
        }

        /// <summary>
        /// Compare two requests by priority (lower priority value = higher urgency)
        /// </summary>
        private int ComparePriority(ServiceRequest a, ServiceRequest b)
        {
            // First compare by priority enum value
            int priorityCompare = a.Priority.CompareTo(b.Priority);
            if (priorityCompare != 0) return priorityCompare;

            // If same priority, older requests have higher priority
            return a.DateSubmitted.CompareTo(b.DateSubmitted);
        }

        /// <summary>
        /// Build heap from existing collection - O(n)
        /// </summary>
        public void BuildHeap(IEnumerable<ServiceRequest> requests)
        {
            heap.Clear();
            heap.AddRange(requests);

            // Start from last non-leaf node and heapify down
            for (int i = heap.Count / 2 - 1; i >= 0; i--)
            {
                HeapifyDown(i);
            }
        }
    }
}
