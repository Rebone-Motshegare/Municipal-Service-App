//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;
using System.Drawing;
using System.Windows.Forms;
using ThusanangReportApp.Data;
using ThusanangReportApp.Domain;
using ThusanangReportApp.Services;

namespace ThusanangReportApp.Forms
{
    public partial class ServiceRequestStatusForm : Form
    {
        public ServiceRequestStatusForm()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            UIStyles.ApplyGradientBackground(this);
            
            // Populate status filter combo box
            comboBoxStatus.Items.Add("All");
            comboBoxStatus.Items.Add(ServiceRequestStatus.Pending);
            comboBoxStatus.Items.Add(ServiceRequestStatus.InProgress);
            comboBoxStatus.Items.Add(ServiceRequestStatus.OnHold);
            comboBoxStatus.Items.Add(ServiceRequestStatus.Completed);
            comboBoxStatus.Items.Add(ServiceRequestStatus.Rejected);
            comboBoxStatus.SelectedIndex = 0;
            
            LoadInitialData();
        }

        private void LoadInitialData()
        {
            LoadAllRequests();
            LoadStatistics();
        }

        private void LoadAllRequests()
        {
            lvAllRequests.Items.Clear();
            var requests = ServiceRequestManager.Instance.GetAllSortedById();
            
            foreach (var request in requests)
            {
                AddRequestToListView(lvAllRequests, request);
            }
        }

        private void AddRequestToListView(ListView listView, ServiceRequest request)
        {
            var item = new ListViewItem(request.Id.Substring(0, 8));
            item.SubItems.Add(request.Title);
            item.SubItems.Add(request.Status.ToString());
            item.SubItems.Add(request.Priority.ToString());
            item.SubItems.Add(request.ProgressPercentage + "%");
            item.SubItems.Add(request.DateSubmitted.ToString("yyyy-MM-dd"));
            item.SubItems.Add(request.RequestedBy);
            item.Tag = request;

            // Color code by status
            switch (request.Status)
            {
                case ServiceRequestStatus.Completed:
                    item.BackColor = Color.LightGreen;
                    break;
                case ServiceRequestStatus.InProgress:
                    item.BackColor = Color.LightYellow;
                    break;
                case ServiceRequestStatus.OnHold:
                    item.BackColor = Color.LightGray;
                    break;
                case ServiceRequestStatus.Rejected:
                    item.BackColor = Color.LightCoral;
                    break;
            }

            // Bold high priority
            if (request.Priority == ServiceRequestPriority.Critical || request.Priority == ServiceRequestPriority.High)
            {
                item.Font = new Font(listView.Font, FontStyle.Bold);
            }

            listView.Items.Add(item);
        }

        private void LoadStatistics()
        {
            var stats = ServiceRequestManager.Instance.GetStatistics();
            
            lblTotalRequests.Text = $"Total: {stats.TotalRequests}";
            lblPending.Text = $"Pending: {stats.PendingCount}";
            lblInProgress.Text = $"In Progress: {stats.InProgressCount}";
            lblCompleted.Text = $"Completed: {stats.CompletedCount}";
            lblBSTHeight.Text = $"BST Height: {stats.BSTHeight}";
            lblGraphInfo.Text = $"Graph: {stats.GraphVertexCount} vertices, {stats.GraphEdgeCount} edges";
        }

        private void BtnSearchById_Click(object sender, EventArgs e)
        {
            string searchId = txtSearchId.Text.Trim();
            if (string.IsNullOrEmpty(searchId))
            {
                MessageBox.Show("Please enter a Request ID to search", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var request = ServiceRequestManager.Instance.SearchById(searchId);
            if (request == null)
            {
                MessageBox.Show($"No request found with ID: {searchId}", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowRequestDetails(request);
        }

        private void BtnShowPriority_Click(object sender, EventArgs e)
        {
            lvAllRequests.Items.Clear();
            var requests = ServiceRequestManager.Instance.GetAllSortedByPriority();
            
            foreach (var request in requests)
            {
                AddRequestToListView(lvAllRequests, request);
            }

            MessageBox.Show($"Showing {requests.Count} requests sorted by priority (using Min-Heap)", 
                "Priority Sort", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnShowBST_Click(object sender, EventArgs e)
        {
            LoadAllRequests(); // BST in-order traversal
            MessageBox.Show("Showing requests in BST in-order traversal (sorted by ID)", 
                "BST Traversal", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnShowGraph_Click(object sender, EventArgs e)
        {
            var mst = ServiceRequestManager.Instance.GetRequestRelationshipMST();
            
            string message = "Minimum Spanning Tree of Related Requests:\n\n";
            foreach (var edge in mst)
            {
                var from = ServiceRequestManager.Instance.SearchById(edge.FromId);
                var to = ServiceRequestManager.Instance.SearchById(edge.ToId);
                message += $"{from?.Title} ?? {to?.Title} (weight: {edge.Weight})\n";
            }

            MessageBox.Show(message, "Graph MST", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LvAllRequests_DoubleClick(object sender, EventArgs e)
        {
            if (lvAllRequests.SelectedItems.Count == 0) return;
            
            var request = lvAllRequests.SelectedItems[0].Tag as ServiceRequest;
            if (request != null)
            {
                ShowRequestDetails(request);
            }
        }

        private void ShowRequestDetails(ServiceRequest request)
        {
            var details = $"{request.GetStatusIcon()} Request Details\n\n" +
                         $"ID: {request.Id}\n" +
                         $"Title: {request.Title}\n" +
                         $"Description: {request.Description}\n\n" +
                         $"Status: {request.Status}\n" +
                         $"Priority: {request.Priority}\n" +
                         $"Progress: {request.ProgressPercentage}%\n\n" +
                         $"Submitted By: {request.RequestedBy}\n" +
                         $"Date Submitted: {request.DateSubmitted:yyyy-MM-dd HH:mm}\n" +
                         $"Category: {request.Category}\n" +
                         $"Location: {request.Location}\n" +
                         $"Assigned To: {request.AssignedTo}\n";

            if (request.DateCompleted.HasValue)
            {
                details += $"Completed: {request.DateCompleted.Value:yyyy-MM-dd HH:mm}\n";
            }

            // Show related requests
            var related = ServiceRequestManager.Instance.GetDirectlyRelatedRequests(request.Id);
            if (related.Count > 0)
            {
                details += $"\n?? Related Requests: {related.Count}\n";
                foreach (var rel in related)
                {
                    details += $"  • {rel.Title}\n";
                }
            }

            MessageBox.Show(details, "Service Request Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ComboBoxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxStatus.SelectedItem == null) return;

            if (comboBoxStatus.SelectedIndex == 0) // "All" selected
            {
                LoadAllRequests();
                return;
            }

            var selectedStatus = (ServiceRequestStatus)comboBoxStatus.SelectedItem;
            var filtered = ServiceRequestManager.Instance.GetRequestsByStatus(selectedStatus);

            lvAllRequests.Items.Clear();
            foreach (var request in filtered)
            {
                AddRequestToListView(lvAllRequests, request);
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadInitialData();
        }
    }
}
