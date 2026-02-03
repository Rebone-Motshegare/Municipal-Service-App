//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
//GeeksforGeeks. (n.d.). Binary Search Tree Data Structure. https://www.geeksforgeeks.org/binary-search-tree-data-structure/
//GeeksforGeeks. (n.d.). Binary Search. https://www.geeksforgeeks.org/binary-search/
//GeeksforGeeks. (n.d.). Tree Traversals (Inorder, Preorder and Postorder). https://www.geeksforgeeks.org/tree-traversals-inorder-preorder-and-postorder/
//GeeksforGeeks. (n.d.). Insertion in Binary Search Tree. https://www.geeksforgeeks.org/insertion-in-binary-search-tree/
//GeeksforGeeks. (n.d.). Binary Search Tree | Set 2 (Delete). https://www.geeksforgeeks.org/binary-search-tree-set-2-delete/
using System;
using System.Collections.Generic;
using ThusanangReportApp.Domain;

namespace ThusanangReportApp.Data.Trees
{
    /// <summary>
    /// Binary Search Tree Node for storing ServiceRequest objects
    /// </summary>
    public class BSTNode
    {
        public ServiceRequest Data { get; set; }
        public BSTNode? Left { get; set; }
        public BSTNode? Right { get; set; }

        public BSTNode(ServiceRequest data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    /// <summary>
    /// Binary Search Tree for efficient service request storage and retrieval
    /// Provides O(log n) average search, insert, and delete operations
    /// </summary>
    public class ServiceRequestBST
    {
        private BSTNode? root;
        public int Count { get; private set; }

        public ServiceRequestBST()
        {
            root = null;
            Count = 0;
        }

        /// <summary>
        /// Insert a service request into the BST - O(log n) average
        /// </summary>
        public void Insert(ServiceRequest request)
        {
            if (request == null) return;
            root = InsertRecursive(root, request);
            Count++;
        }

        private BSTNode InsertRecursive(BSTNode? node, ServiceRequest request)
        {
            if (node == null)
                return new BSTNode(request);

            int comparison = request.CompareTo(node.Data);
            
            if (comparison < 0)
                node.Left = InsertRecursive(node.Left, request);
            else if (comparison > 0)
                node.Right = InsertRecursive(node.Right, request);
            
            return node;
        }

        /// <summary>
        /// Search for a service request by ID - O(log n) average
        /// </summary>
        public ServiceRequest? Search(string id)
        {
            return SearchRecursive(root, id);
        }

        private ServiceRequest? SearchRecursive(BSTNode? node, string id)
        {
            if (node == null) return null;

            int comparison = string.Compare(id, node.Data.Id, StringComparison.Ordinal);

            if (comparison == 0)
                return node.Data;
            else if (comparison < 0)
                return SearchRecursive(node.Left, id);
            else
                return SearchRecursive(node.Right, id);
        }

        /// <summary>
        /// In-order traversal - returns requests in sorted order by ID
        /// </summary>
        public List<ServiceRequest> InOrderTraversal()
        {
            var result = new List<ServiceRequest>();
            InOrderRecursive(root, result);
            return result;
        }

        private void InOrderRecursive(BSTNode? node, List<ServiceRequest> result)
        {
            if (node == null) return;

            InOrderRecursive(node.Left, result);
            result.Add(node.Data);
            InOrderRecursive(node.Right, result);
        }

        /// <summary>
        /// Pre-order traversal - useful for tree structure display
        /// </summary>
        public List<ServiceRequest> PreOrderTraversal()
        {
            var result = new List<ServiceRequest>();
            PreOrderRecursive(root, result);
            return result;
        }

        private void PreOrderRecursive(BSTNode? node, List<ServiceRequest> result)
        {
            if (node == null) return;

            result.Add(node.Data);
            PreOrderRecursive(node.Left, result);
            PreOrderRecursive(node.Right, result);
        }

        /// <summary>
        /// Post-order traversal
        /// </summary>
        public List<ServiceRequest> PostOrderTraversal()
        {
            var result = new List<ServiceRequest>();
            PostOrderRecursive(root, result);
            return result;
        }

        private void PostOrderRecursive(BSTNode? node, List<ServiceRequest> result)
        {
            if (node == null) return;

            PostOrderRecursive(node.Left, result);
            PostOrderRecursive(node.Right, result);
            result.Add(node.Data);
        }

        /// <summary>
        /// Get tree height - useful for performance analysis
        /// </summary>
        public int GetHeight()
        {
            return GetHeightRecursive(root);
        }

        private int GetHeightRecursive(BSTNode? node)
        {
            if (node == null) return 0;
            
            int leftHeight = GetHeightRecursive(node.Left);
            int rightHeight = GetHeightRecursive(node.Right);
            
            return Math.Max(leftHeight, rightHeight) + 1;
        }

        /// <summary>
        /// Find minimum value node
        /// </summary>
        private BSTNode? FindMin(BSTNode? node)
        {
            while (node?.Left != null)
                node = node.Left;
            return node;
        }

        /// <summary>
        /// Delete a service request - O(log n) average
        /// </summary>
        public bool Delete(string id)
        {
            int initialCount = Count;
            root = DeleteRecursive(root, id);
            return Count < initialCount;
        }

        private BSTNode? DeleteRecursive(BSTNode? node, string id)
        {
            if (node == null) return null;

            int comparison = string.Compare(id, node.Data.Id, StringComparison.Ordinal);

            if (comparison < 0)
            {
                node.Left = DeleteRecursive(node.Left, id);
            }
            else if (comparison > 0)
            {
                node.Right = DeleteRecursive(node.Right, id);
            }
            else
            {
                // Node to be deleted found
                Count--;

                // Case 1: No children
                if (node.Left == null && node.Right == null)
                    return null;

                // Case 2: One child
                if (node.Left == null)
                    return node.Right;
                if (node.Right == null)
                    return node.Left;

                // Case 3: Two children
                BSTNode? minRight = FindMin(node.Right);
                if (minRight != null)
                {
                    node.Data = minRight.Data;
                    node.Right = DeleteRecursive(node.Right, minRight.Data.Id);
                    Count++; // Adjust because DeleteRecursive decrements
                }
            }

            return node;
        }
    }
}
