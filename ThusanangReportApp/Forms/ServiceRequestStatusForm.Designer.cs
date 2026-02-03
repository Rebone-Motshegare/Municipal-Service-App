namespace ThusanangReportApp.Forms
{
    partial class ServiceRequestStatusForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnShowGraph = new System.Windows.Forms.Button();
            this.btnShowBST = new System.Windows.Forms.Button();
            this.btnShowPriority = new System.Windows.Forms.Button();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearchById = new System.Windows.Forms.Button();
            this.txtSearchId = new System.Windows.Forms.TextBox();
            this.lblSearchId = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblGraphInfo = new System.Windows.Forms.Label();
            this.lblBSTHeight = new System.Windows.Forms.Label();
            this.lblCompleted = new System.Windows.Forms.Label();
            this.lblInProgress = new System.Windows.Forms.Label();
            this.lblPending = new System.Windows.Forms.Label();
            this.lblTotalRequests = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lvAllRequests = new System.Windows.Forms.ListView();
            this.columnHeaderId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderTitle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderPriority = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderProgress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderRequestedBy = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnBack = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(310, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Service Request Status";
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.btnRefresh);
            this.panelSearch.Controls.Add(this.btnShowGraph);
            this.panelSearch.Controls.Add(this.btnShowBST);
            this.panelSearch.Controls.Add(this.btnShowPriority);
            this.panelSearch.Controls.Add(this.comboBoxStatus);
            this.panelSearch.Controls.Add(this.label1);
            this.panelSearch.Controls.Add(this.btnSearchById);
            this.panelSearch.Controls.Add(this.txtSearchId);
            this.panelSearch.Controls.Add(this.lblSearchId);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 60);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1200, 80);
            this.panelSearch.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1080, 45);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 28);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "Refresh All";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnShowGraph
            // 
            this.btnShowGraph.Location = new System.Drawing.Point(950, 45);
            this.btnShowGraph.Name = "btnShowGraph";
            this.btnShowGraph.Size = new System.Drawing.Size(120, 28);
            this.btnShowGraph.TabIndex = 7;
            this.btnShowGraph.Text = "Show Graph MST";
            this.btnShowGraph.UseVisualStyleBackColor = true;
            this.btnShowGraph.Click += new System.EventHandler(this.BtnShowGraph_Click);
            // 
            // btnShowBST
            // 
            this.btnShowBST.Location = new System.Drawing.Point(810, 45);
            this.btnShowBST.Name = "btnShowBST";
            this.btnShowBST.Size = new System.Drawing.Size(130, 28);
            this.btnShowBST.TabIndex = 6;
            this.btnShowBST.Text = "Show BST Order";
            this.btnShowBST.UseVisualStyleBackColor = true;
            this.btnShowBST.Click += new System.EventHandler(this.BtnShowBST_Click);
            // 
            // btnShowPriority
            // 
            this.btnShowPriority.Location = new System.Drawing.Point(640, 45);
            this.btnShowPriority.Name = "btnShowPriority";
            this.btnShowPriority.Size = new System.Drawing.Size(160, 28);
            this.btnShowPriority.TabIndex = 5;
            this.btnShowPriority.Text = "Sort by Priority (Heap)";
            this.btnShowPriority.UseVisualStyleBackColor = true;
            this.btnShowPriority.Click += new System.EventHandler(this.BtnShowPriority_Click);
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(470, 15);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(160, 23);
            this.comboBoxStatus.TabIndex = 4;
            this.comboBoxStatus.SelectedIndexChanged += new System.EventHandler(this.ComboBoxStatus_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(370, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Filter by Status:";
            // 
            // btnSearchById
            // 
            this.btnSearchById.Location = new System.Drawing.Point(270, 13);
            this.btnSearchById.Name = "btnSearchById";
            this.btnSearchById.Size = new System.Drawing.Size(90, 28);
            this.btnSearchById.TabIndex = 2;
            this.btnSearchById.Text = "Search BST";
            this.btnSearchById.UseVisualStyleBackColor = true;
            this.btnSearchById.Click += new System.EventHandler(this.BtnSearchById_Click);
            // 
            // txtSearchId
            // 
            this.txtSearchId.Location = new System.Drawing.Point(110, 15);
            this.txtSearchId.Name = "txtSearchId";
            this.txtSearchId.Size = new System.Drawing.Size(150, 23);
            this.txtSearchId.TabIndex = 1;
            // 
            // lblSearchId
            // 
            this.lblSearchId.AutoSize = true;
            this.lblSearchId.Location = new System.Drawing.Point(20, 18);
            this.lblSearchId.Name = "lblSearchId";
            this.lblSearchId.Size = new System.Drawing.Size(84, 15);
            this.lblSearchId.TabIndex = 0;
            this.lblSearchId.Text = "Search by ID:";
            // 
            // panelStats
            // 
            this.panelStats.Controls.Add(this.lblGraphInfo);
            this.panelStats.Controls.Add(this.lblBSTHeight);
            this.panelStats.Controls.Add(this.lblCompleted);
            this.panelStats.Controls.Add(this.lblInProgress);
            this.panelStats.Controls.Add(this.lblPending);
            this.panelStats.Controls.Add(this.lblTotalRequests);
            this.panelStats.Controls.Add(this.label2);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStats.Location = new System.Drawing.Point(0, 650);
            this.panelStats.Name = "panelStats";
            this.panelStats.Size = new System.Drawing.Size(1200, 50);
            this.panelStats.TabIndex = 2;
            // 
            // lblGraphInfo
            // 
            this.lblGraphInfo.AutoSize = true;
            this.lblGraphInfo.Location = new System.Drawing.Point(920, 18);
            this.lblGraphInfo.Name = "lblGraphInfo";
            this.lblGraphInfo.Size = new System.Drawing.Size(150, 15);
            this.lblGraphInfo.TabIndex = 6;
            this.lblGraphInfo.Text = "Graph: 0 vertices, 0 edges";
            // 
            // lblBSTHeight
            // 
            this.lblBSTHeight.AutoSize = true;
            this.lblBSTHeight.Location = new System.Drawing.Point(810, 18);
            this.lblBSTHeight.Name = "lblBSTHeight";
            this.lblBSTHeight.Size = new System.Drawing.Size(80, 15);
            this.lblBSTHeight.TabIndex = 5;
            this.lblBSTHeight.Text = "BST Height: 0";
            // 
            // lblCompleted
            // 
            this.lblCompleted.AutoSize = true;
            this.lblCompleted.Location = new System.Drawing.Point(700, 18);
            this.lblCompleted.Name = "lblCompleted";
            this.lblCompleted.Size = new System.Drawing.Size(80, 15);
            this.lblCompleted.TabIndex = 4;
            this.lblCompleted.Text = "Completed: 0";
            // 
            // lblInProgress
            // 
            this.lblInProgress.AutoSize = true;
            this.lblInProgress.Location = new System.Drawing.Point(580, 18);
            this.lblInProgress.Name = "lblInProgress";
            this.lblInProgress.Size = new System.Drawing.Size(85, 15);
            this.lblInProgress.TabIndex = 3;
            this.lblInProgress.Text = "In Progress: 0";
            // 
            // lblPending
            // 
            this.lblPending.AutoSize = true;
            this.lblPending.Location = new System.Drawing.Point(480, 18);
            this.lblPending.Name = "lblPending";
            this.lblPending.Size = new System.Drawing.Size(65, 15);
            this.lblPending.TabIndex = 2;
            this.lblPending.Text = "Pending: 0";
            // 
            // lblTotalRequests
            // 
            this.lblTotalRequests.AutoSize = true;
            this.lblTotalRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalRequests.Location = new System.Drawing.Point(380, 18);
            this.lblTotalRequests.Name = "lblTotalRequests";
            this.lblTotalRequests.Size = new System.Drawing.Size(50, 15);
            this.lblTotalRequests.TabIndex = 1;
            this.lblTotalRequests.Text = "Total: 0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(20, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(330, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "?? Statistics (BST, Heap, Graph data structures active):";
            // 
            // lvAllRequests
            // 
            this.lvAllRequests.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderId,
            this.columnHeaderTitle,
            this.columnHeaderStatus,
            this.columnHeaderPriority,
            this.columnHeaderProgress,
            this.columnHeaderDate,
            this.columnHeaderRequestedBy});
            this.lvAllRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvAllRequests.FullRowSelect = true;
            this.lvAllRequests.GridLines = true;
            this.lvAllRequests.Location = new System.Drawing.Point(0, 140);
            this.lvAllRequests.Name = "lvAllRequests";
            this.lvAllRequests.Size = new System.Drawing.Size(1200, 460);
            this.lvAllRequests.TabIndex = 3;
            this.lvAllRequests.UseCompatibleStateImageBehavior = false;
            this.lvAllRequests.View = System.Windows.Forms.View.Details;
            this.lvAllRequests.DoubleClick += new System.EventHandler(this.LvAllRequests_DoubleClick);
            // 
            // columnHeaderId
            // 
            this.columnHeaderId.Text = "ID";
            this.columnHeaderId.Width = 100;
            // 
            // columnHeaderTitle
            // 
            this.columnHeaderTitle.Text = "Title";
            this.columnHeaderTitle.Width = 300;
            // 
            // columnHeaderStatus
            // 
            this.columnHeaderStatus.Text = "Status";
            this.columnHeaderStatus.Width = 120;
            // 
            // columnHeaderPriority
            // 
            this.columnHeaderPriority.Text = "Priority";
            this.columnHeaderPriority.Width = 100;
            // 
            // columnHeaderProgress
            // 
            this.columnHeaderProgress.Text = "Progress";
            this.columnHeaderProgress.Width = 80;
            // 
            // columnHeaderDate
            // 
            this.columnHeaderDate.Text = "Date Submitted";
            this.columnHeaderDate.Width = 120;
            // 
            // columnHeaderRequestedBy
            // 
            this.columnHeaderRequestedBy.Text = "Requested By";
            this.columnHeaderRequestedBy.Width = 150;
            // 
            // btnBack
            // 
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnBack.Location = new System.Drawing.Point(0, 600);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(1200, 50);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "? Back to Main Menu";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            // 
            // ServiceRequestStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.lvAllRequests);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelTop);
            this.Name = "ServiceRequestStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Service Request Status";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Button btnSearchById;
        private System.Windows.Forms.TextBox txtSearchId;
        private System.Windows.Forms.Label lblSearchId;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label lblTotalRequests;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView lvAllRequests;
        private System.Windows.Forms.ColumnHeader columnHeaderId;
        private System.Windows.Forms.ColumnHeader columnHeaderTitle;
        private System.Windows.Forms.ColumnHeader columnHeaderStatus;
        private System.Windows.Forms.ColumnHeader columnHeaderPriority;
        private System.Windows.Forms.ColumnHeader columnHeaderProgress;
        private System.Windows.Forms.ColumnHeader columnHeaderDate;
        private System.Windows.Forms.ColumnHeader columnHeaderRequestedBy;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblPending;
        private System.Windows.Forms.Label lblInProgress;
        private System.Windows.Forms.Label lblCompleted;
        private System.Windows.Forms.Label lblBSTHeight;
        private System.Windows.Forms.Label lblGraphInfo;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnShowPriority;
        private System.Windows.Forms.Button btnShowBST;
        private System.Windows.Forms.Button btnShowGraph;
        private System.Windows.Forms.Button btnRefresh;
    }
}
