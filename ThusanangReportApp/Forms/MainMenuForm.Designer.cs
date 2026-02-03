namespace ThusanangReportApp.Forms
{

        partial class MainMenuForm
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
            logoPictureBox = new PictureBox();
            headerLabel = new Label();
            subtitleLabel = new Label();
            reportCardPanel = new Panel();
            btnReportIssues = new Button();
            reportDescLabel = new Label();
            reportTitleLabel = new Label();
            reportIconPictureBox = new PictureBox();
            eventsCardPanel = new Panel();
            btnEventsAnnouncements = new Button();
            eventsDescLabel = new Label();
            eventsTitleLabel = new Label();
            eventsIconPictureBox = new PictureBox();
            statusCardPanel = new Panel();
            btnServiceRequest = new Button();
            statusDescLabel = new Label();
            statusTitleLabel = new Label();
            statusIconPictureBox = new PictureBox();
            footerLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
            reportCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reportIconPictureBox).BeginInit();
            eventsCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)eventsIconPictureBox).BeginInit();
            statusCardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)statusIconPictureBox).BeginInit();
            SuspendLayout();
            // 
            // logoPictureBox
            // 
            logoPictureBox.BackColor = Color.Transparent;
            logoPictureBox.Location = new Point(18, 8);
            logoPictureBox.Margin = new Padding(3, 2, 3, 2);
            logoPictureBox.Name = "logoPictureBox";
            logoPictureBox.Size = new Size(52, 45);
            logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoPictureBox.TabIndex = 0;
            logoPictureBox.TabStop = false;
            // 
            // headerLabel
            // 
            headerLabel.AutoSize = true;
            headerLabel.BackColor = Color.Transparent;
            headerLabel.Location = new Point(83, 19);
            headerLabel.Name = "headerLabel";
            headerLabel.Size = new Size(166, 15);
            headerLabel.TabIndex = 1;
            headerLabel.Text = "Thusanang Municipal Services";
            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.BackColor = Color.Transparent;
            subtitleLabel.Location = new Point(18, 68);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(255, 15);
            subtitleLabel.TabIndex = 2;
            subtitleLabel.Text = "Connecting communities to their municipality.";
            // 
            // reportCardPanel
            // 
            reportCardPanel.Controls.Add(btnReportIssues);
            reportCardPanel.Controls.Add(reportDescLabel);
            reportCardPanel.Controls.Add(reportTitleLabel);
            reportCardPanel.Controls.Add(reportIconPictureBox);
            reportCardPanel.Location = new Point(21, 98);
            reportCardPanel.Margin = new Padding(3, 2, 3, 2);
            reportCardPanel.Name = "reportCardPanel";
            reportCardPanel.Size = new Size(228, 262);
            reportCardPanel.TabIndex = 3;
            // 
            // btnReportIssues
            // 
            btnReportIssues.Location = new Point(18, 236);
            btnReportIssues.Name = "btnReportIssues";
            btnReportIssues.Size = new Size(207, 23);
            btnReportIssues.TabIndex = 3;
            btnReportIssues.Text = "Report Issues";
            btnReportIssues.UseVisualStyleBackColor = true;
            btnReportIssues.Click += btnReportIssues_Click;
            // 
            // reportDescLabel
            // 
            reportDescLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            reportDescLabel.Location = new Point(18, 90);
            reportDescLabel.Name = "reportDescLabel";
            reportDescLabel.Size = new Size(192, 52);
            reportDescLabel.TabIndex = 2;
            reportDescLabel.Text = "Log municipal issues like water leaks, potholes, or streetlights.";
            // 
            // reportTitleLabel
            // 
            reportTitleLabel.AutoSize = true;
            reportTitleLabel.Location = new Point(18, 60);
            reportTitleLabel.Name = "reportTitleLabel";
            reportTitleLabel.Size = new Size(76, 15);
            reportTitleLabel.TabIndex = 1;
            reportTitleLabel.Text = "Report Issues";
            // 
            // reportIconPictureBox
            // 
            reportIconPictureBox.Location = new Point(18, 15);
            reportIconPictureBox.Margin = new Padding(3, 2, 3, 2);
            reportIconPictureBox.Name = "reportIconPictureBox";
            reportIconPictureBox.Size = new Size(42, 36);
            reportIconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            reportIconPictureBox.TabIndex = 0;
            reportIconPictureBox.TabStop = false;
            // 
            // eventsCardPanel
            // 
            eventsCardPanel.Controls.Add(btnEventsAnnouncements);
            eventsCardPanel.Controls.Add(eventsDescLabel);
            eventsCardPanel.Controls.Add(eventsTitleLabel);
            eventsCardPanel.Controls.Add(eventsIconPictureBox);
            eventsCardPanel.Location = new Point(266, 98);
            eventsCardPanel.Margin = new Padding(3, 2, 3, 2);
            eventsCardPanel.Name = "eventsCardPanel";
            eventsCardPanel.Size = new Size(228, 262);
            eventsCardPanel.TabIndex = 4;
            // 
            // btnEventsAnnouncements
            // 
            btnEventsAnnouncements.Location = new Point(18, 236);
            btnEventsAnnouncements.Name = "btnEventsAnnouncements";
            btnEventsAnnouncements.Size = new Size(207, 23);
            btnEventsAnnouncements.TabIndex = 3;
            btnEventsAnnouncements.Text = "Events & Announcements";
            btnEventsAnnouncements.UseVisualStyleBackColor = true;
            btnEventsAnnouncements.Click += btnEventsAnnouncements_Click;
            // 
            // eventsDescLabel
            // 
            eventsDescLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            eventsDescLabel.Location = new Point(18, 90);
            eventsDescLabel.Name = "eventsDescLabel";
            eventsDescLabel.Size = new Size(192, 52);
            eventsDescLabel.TabIndex = 2;
            eventsDescLabel.Text = "View community events, notices, and upcoming activities.";
            // 
            // eventsTitleLabel
            // 
            eventsTitleLabel.AutoSize = true;
            eventsTitleLabel.Location = new Point(18, 60);
            eventsTitleLabel.Name = "eventsTitleLabel";
            eventsTitleLabel.Size = new Size(166, 15);
            eventsTitleLabel.TabIndex = 1;
            eventsTitleLabel.Text = "Local Events & Announcements";
            // 
            // eventsIconPictureBox
            // 
            eventsIconPictureBox.Location = new Point(18, 15);
            eventsIconPictureBox.Margin = new Padding(3, 2, 3, 2);
            eventsIconPictureBox.Name = "eventsIconPictureBox";
            eventsIconPictureBox.Size = new Size(42, 36);
            eventsIconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            eventsIconPictureBox.TabIndex = 0;
            eventsIconPictureBox.TabStop = false;
            // 
            // statusCardPanel
            // 
            statusCardPanel.Controls.Add(btnServiceRequest);
            statusCardPanel.Controls.Add(statusDescLabel);
            statusCardPanel.Controls.Add(statusTitleLabel);
            statusCardPanel.Controls.Add(statusIconPictureBox);
            statusCardPanel.Location = new Point(511, 98);
            statusCardPanel.Margin = new Padding(3, 2, 3, 2);
            statusCardPanel.Name = "statusCardPanel";
            statusCardPanel.Size = new Size(228, 262);
            statusCardPanel.TabIndex = 5;
            // 
            // btnServiceRequest
            // 
            btnServiceRequest.Location = new Point(18, 236);
            btnServiceRequest.Name = "btnServiceRequest";
            btnServiceRequest.Size = new Size(207, 23);
            btnServiceRequest.TabIndex = 3;
            btnServiceRequest.Text = "Service Request";
            btnServiceRequest.UseVisualStyleBackColor = true;
            btnServiceRequest.Click += btnServiceRequest_Click;
            // 
            // statusDescLabel
            // 
            statusDescLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusDescLabel.Location = new Point(18, 90);
            statusDescLabel.Name = "statusDescLabel";
            statusDescLabel.Size = new Size(192, 52);
            statusDescLabel.TabIndex = 2;
            statusDescLabel.Text = "Track progress of your reported municipal issues. coming soon....";
            // 
            // statusTitleLabel
            // 
            statusTitleLabel.AutoSize = true;
            statusTitleLabel.Location = new Point(18, 60);
            statusTitleLabel.Name = "statusTitleLabel";
            statusTitleLabel.Size = new Size(124, 15);
            statusTitleLabel.TabIndex = 1;
            statusTitleLabel.Text = "Service Request Status";
            // 
            // statusIconPictureBox
            // 
            statusIconPictureBox.Location = new Point(18, 15);
            statusIconPictureBox.Margin = new Padding(3, 2, 3, 2);
            statusIconPictureBox.Name = "statusIconPictureBox";
            statusIconPictureBox.Size = new Size(42, 36);
            statusIconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            statusIconPictureBox.TabIndex = 0;
            statusIconPictureBox.TabStop = false;
            // 
            // footerLabel
            // 
            footerLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            footerLabel.AutoSize = true;
            footerLabel.BackColor = Color.Transparent;
            footerLabel.ForeColor = Color.DimGray;
            footerLabel.Location = new Point(18, 390);
            footerLabel.Name = "footerLabel";
            footerLabel.Size = new Size(358, 15);
            footerLabel.TabIndex = 6;
            footerLabel.Text = "© 2025 Thusanang Municipality | Designed by Rebone Motshegare";
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 415);
            Controls.Add(footerLabel);
            Controls.Add(statusCardPanel);
            Controls.Add(eventsCardPanel);
            Controls.Add(reportCardPanel);
            Controls.Add(subtitleLabel);
            Controls.Add(headerLabel);
            Controls.Add(logoPictureBox);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thusanang Report App";
            ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
            reportCardPanel.ResumeLayout(false);
            reportCardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)reportIconPictureBox).EndInit();
            eventsCardPanel.ResumeLayout(false);
            eventsCardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)eventsIconPictureBox).EndInit();
            statusCardPanel.ResumeLayout(false);
            statusCardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)statusIconPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox logoPictureBox;
            private System.Windows.Forms.Label headerLabel;
            private System.Windows.Forms.Label subtitleLabel;
            private System.Windows.Forms.Panel reportCardPanel;
            private System.Windows.Forms.Label reportDescLabel;
            private System.Windows.Forms.Label reportTitleLabel;
            private System.Windows.Forms.PictureBox reportIconPictureBox;
            private System.Windows.Forms.Panel eventsCardPanel;
            private System.Windows.Forms.Label eventsDescLabel;
            private System.Windows.Forms.Label eventsTitleLabel;
            private System.Windows.Forms.PictureBox eventsIconPictureBox;
            private System.Windows.Forms.Panel statusCardPanel;
            private System.Windows.Forms.Label statusDescLabel;
            private System.Windows.Forms.Label statusTitleLabel;
            private System.Windows.Forms.PictureBox statusIconPictureBox;
            private System.Windows.Forms.Label footerLabel;
        private Button btnReportIssues;
        private Button btnEventsAnnouncements;
        private Button btnServiceRequest;
    }
    }