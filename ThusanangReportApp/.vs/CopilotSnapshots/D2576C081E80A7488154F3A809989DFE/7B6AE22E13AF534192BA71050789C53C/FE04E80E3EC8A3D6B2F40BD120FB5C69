//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThusanangReportApp.Services;

namespace ThusanangReportApp.Forms
{
    public partial class MainMenuForm : Form // Ensure 'partial' keyword is present
    {
        public MainMenuForm()
        {
            // This method is defined in MainMenuForm.Designer.cs
            // It creates all the controls you see in the designer.
            InitializeComponent();

            // Now, we apply our custom logic and styles to the controls
            // that the designer has already created.
            ApplyCustomStylesAndLogic();

        }

        /// <summary>
        /// Handles custom styling, image loading, and event wiring
        /// after the components have been initialized by the designer.
        /// </summary>
        private void ApplyCustomStylesAndLogic()
        {
            // Apply gradient background
            //UIStyles.ApplyGradientBackground(this);

            // Apply custom styles to labels
            UIStyles.StyleHeaderLabel(this.headerLabel);
            UIStyles.StyleBodyLabel(this.subtitleLabel);
            this.footerLabel.Font = UIStyles.ItalicFont;

            // Load images safely
            string resPath = Path.Combine(Application.StartupPath, "Resources");
            this.logoPictureBox.Image = LoadImageSafely(Path.Combine(Application.StartupPath, "Resources", "SmallSquareLogo.jpg"));
            this.reportIconPictureBox.Image = LoadImageSafely(Path.Combine(resPath, "ReportIcon.png"));
            this.eventsIconPictureBox.Image = LoadImageSafely(Path.Combine(resPath, "EventIcon.jpg"));
            this.statusIconPictureBox.Image = LoadImageSafely(Path.Combine(resPath, "StatusIcon.png"));

            // Style the cards
            StyleCard(reportCardPanel, reportTitleLabel, reportDescLabel, ColorTranslator.FromHtml("#1E88E5"));
            StyleCard(eventsCardPanel, eventsTitleLabel, eventsDescLabel, ColorTranslator.FromHtml("#43A047"));
            StyleCard(statusCardPanel, statusTitleLabel, statusDescLabel, ColorTranslator.FromHtml("#E53935"));

            // --- Wire up Event Handlers ---

            // Report Card Clicks
            reportCardPanel.Click += ReportCard_Click;
            reportIconPictureBox.Click += ReportCard_Click; // Ensure clicking icon works
            reportTitleLabel.Click += ReportCard_Click;   // Ensure clicking title works
            reportDescLabel.Click += ReportCard_Click;    // Ensure clicking description works

            // Events Card Clicks & Hover
            eventsCardPanel.Click += EventsCard_Click;
            eventsIconPictureBox.Click += EventsCard_Click;
            eventsTitleLabel.Click += EventsCard_Click;
            eventsDescLabel.Click += EventsCard_Click;
            AddHoverEffect(eventsCardPanel); // Add hover effect

            // Status Card Clicks
            statusCardPanel.Click += StatusCard_Click;
            statusIconPictureBox.Click += StatusCard_Click;
            statusTitleLabel.Click += StatusCard_Click;
            statusDescLabel.Click += StatusCard_Click;
        }

        #region Card Styling and Effects

        /// <summary>
        /// Applies consistent styling to a card panel and its contents.
        /// </summary>
        private void StyleCard(Panel panel, Label title, Label description, Color accentColor)
        {
            panel.BackColor = UIStyles.CardBackground;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Cursor = Cursors.Hand;

            // A simple way to create the accent border
            Panel accentStrip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accentColor };
            panel.Controls.Add(accentStrip);

            title.Font = UIStyles.TitleFont;
            title.ForeColor = UIStyles.FontDark;
            description.Font = UIStyles.BodyFont;
            description.ForeColor = UIStyles.FontDark;
        }

        /// <summary>
        /// Adds a visual hover effect to a control.
        /// </summary>
        private void AddHoverEffect(Control control)
        {
            control.MouseEnter += (s, e) => control.BackColor = Color.FromArgb(248, 255, 248);
            control.MouseLeave += (s, e) => control.BackColor = UIStyles.CardBackground;
        }

        #endregion

        #region Event Handlers

        private void ReportCard_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Navigate to Report Issues page.", "Coming Soon");
        }

        private void EventsCard_Click(object sender, EventArgs e)
        {
            OpenEventsForm();
        }

        private void StatusCard_Click(object sender, EventArgs e)
        {
            OpenServiceRequestForm();
        }

        private void OpenEventsForm()
        {
            try
            {
                var eventsForm = new EventsForm();
                eventsForm.ShowDialog(this); // Show as modal dialog
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Events page: {ex.Message}\n\nDetails: {ex.GetType().Name}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                // Log the full exception for debugging
                System.Diagnostics.Debug.WriteLine($"Full exception: {ex}");
            }
        }

        private void OpenServiceRequestForm()
        {
            try
            {
                var serviceRequestForm = new ServiceRequestStatusForm();
                serviceRequestForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Service Request Status page: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine($"Full exception: {ex}");
            }
        }

        #endregion

        #region Image Loading Utilities

        private Image LoadImageSafely(string path)
        {
            try
            {
                return File.Exists(path) ? Image.FromFile(path) : CreatePlaceholderImage();
            }
            catch
            {
                return CreatePlaceholderImage();
            }
        }

        private Image CreatePlaceholderImage()
        {
            var bitmap = new Bitmap(48, 48);
            using (var g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.LightGray);
                g.DrawString("?", new Font("Arial", 20), Brushes.DarkGray, new PointF(15, 10));
            }
            return bitmap;
        }

        #endregion

        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Navigate to Report Issues page.", "Coming Soon");
        }

        private void btnEventsAnnouncements_Click(object sender, EventArgs e)
        {
            OpenEventsForm();
        }

        private void btnServiceRequest_Click(object sender, EventArgs e)
        {
            OpenServiceRequestForm();
        }
    }
}
