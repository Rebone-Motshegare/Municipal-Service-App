//Dotnet-Bot. (n.d.). .NET API browser. Microsoft Learn. https://learn.microsoft.com/en-us/dotnet/api/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ThusanangReportApp.Data;
using ThusanangReportApp.Domain;
using ThusanangReportApp.Services;

namespace ThusanangReportApp.Forms
{
    // Events page: search, sort, filter, recommendations, recently viewed (stack), priority queue, notifications queue
    public partial class EventsForm : Form
    {
        private TextBox txtSearch;
        private ComboBox cbCategory;
        private DateTimePicker dtpDate;
        private CheckBox chkDate;
        private ComboBox cbSort;
        private ListView lvEvents;
        private ListBox lbRecommendations;
        private ListView lvPriorityEvents;
        private TextBox txtNotifications;
        private Button btnBack;
        private Button btnSearch;
        private Button btnRefresh;
        private Panel pnlTop;
        private Panel pnlMain;
        private Panel pnlRight;
        private ListBox lbRecent;
        
        private RecommendationService recService;

        public EventsForm()
        {
            recService = new RecommendationService();
            // It's better to call InitializeComponent first
            InitializeComponent();
            InitializeCustomComponents();
            this.Size = new Size(1200, 700); // Set a good default size
            this.MinimumSize = new Size(1024, 700); // Prevent the form from becoming too small
        }

        private void InitializeCustomComponents()
        {
            UIStyles.ApplyGradientBackground(this);

            CreateTopPanel();
            CreateMainPanel();
            SetupEventHandlers();

            LoadInitialData();
        }

        private void CreateTopPanel()
        {
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10)
            };

            // Using a FlowLayoutPanel for easier arrangement of top controls
            var flowPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var lblSearch = new Label { Text = "Search:", AutoSize = true, Margin = new Padding(0, 6, 0, 0) };
            UIStyles.StyleBodyLabel(lblSearch);

            txtSearch = new TextBox { Width = 250, Margin = new Padding(5, 3, 5, 3) };

            var lblCat = new Label { Text = "Category:", AutoSize = true, Margin = new Padding(10, 6, 0, 0) };
            UIStyles.StyleBodyLabel(lblCat);

            cbCategory = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(5, 3, 5, 3) };

            chkDate = new CheckBox { Text = "Filter by date", AutoSize = true, Margin = new Padding(10, 5, 0, 0) };

            dtpDate = new DateTimePicker { Width = 120, Format = DateTimePickerFormat.Short, Enabled = false, Margin = new Padding(5, 3, 5, 3) };

            cbSort = new ComboBox { Width = 150, Margin = new Padding(20, 3, 5, 3) };
            cbSort.Items.AddRange(new object[] {
                "Sort by Date (asc)", "Sort by Date (desc)", "Sort by Name (A-Z)",
                "Sort by Category", "Sort by Priority"
            });
            cbSort.SelectedIndex = 0;

            btnSearch = new Button { Text = "Search", Size = new Size(80, 28), Margin = new Padding(10, 0, 0, 0) };
            UIStyles.StylePrimaryButton(btnSearch);

            btnRefresh = new Button { Text = "Refresh", Size = new Size(80, 28), Margin = new Padding(5, 0, 0, 0) };
            UIStyles.StyleGreyButton(btnRefresh);

            flowPanel.Controls.AddRange(new Control[] {
                lblSearch, txtSearch, lblCat, cbCategory, chkDate, dtpDate, cbSort, btnSearch, btnRefresh
            });

            pnlTop.Controls.Add(flowPanel);
            this.Controls.Add(pnlTop);
        }

        private void CreateMainPanel()
        {
            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            CreateEventsListView();
            CreateRightPanel();

            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(lvEvents);
            this.Controls.Add(pnlMain);
            pnlMain.BringToFront(); // Ensure main panel is on top of the top panel
        }


        private void CreateEventsListView()
        {
            lvEvents = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                Dock = DockStyle.Fill, // Fill the available space
            };
            lvEvents.Columns.Add("Title", 350);
            lvEvents.Columns.Add("Date", 120);
            lvEvents.Columns.Add("Category", 120);
            lvEvents.Columns.Add("Location", 150);
        }


        private void CreateRightPanel()
        {
            pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 350, // A fixed width for the right panel can work well
                Padding = new Padding(10, 0, 0, 0)
            };

            var rightTableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
            };

            // Define row styles with percentage-based heights
            rightTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F)); // Priority
            rightTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F)); // Notifications
            rightTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F)); // Recommendations
            rightTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20F)); // Recently Viewed
            rightTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F)); // Back Button

            // Create and add sections to the table layout
            rightTableLayout.Controls.Add(CreateSectionPanel(" High Priority Events", CreatePriorityEventsListView(), Color.DarkRed), 0, 0);
            rightTableLayout.Controls.Add(CreateSectionPanel(" Recent Notifications", CreateNotificationsTextBox(), Color.DarkBlue), 0, 1);
            rightTableLayout.Controls.Add(CreateSectionPanel(" Recommended Events", CreateRecommendationsListBox(), Color.DarkGreen), 0, 2);
            rightTableLayout.Controls.Add(CreateSectionPanel(" Recently Viewed (Stack)", CreateRecentlyViewedListBox(), Color.Purple), 0, 3);

            btnBack = new Button { Text = "← Back to Main Menu", Dock = DockStyle.Fill, Height = 35 };
            UIStyles.StyleGreyButton(btnBack);
            rightTableLayout.Controls.Add(btnBack, 0, 4);

            pnlRight.Controls.Add(rightTableLayout);
        }
        private Panel CreateSectionPanel(string title, Control contentControl, Color titleColor)
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            var label = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 25,
                ForeColor = titleColor,
                Font = new Font(this.Font, FontStyle.Bold)
            };
            UIStyles.StyleBodyLabel(label);

            contentControl.Dock = DockStyle.Fill;

            panel.Controls.Add(contentControl);
            panel.Controls.Add(label);
            return panel;
        }
        private ListView CreatePriorityEventsListView()
        {
            lvPriorityEvents = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
            };
            lvPriorityEvents.Columns.Add("Title", 180);
            lvPriorityEvents.Columns.Add("Date", 70);
            lvPriorityEvents.Columns.Add("Priority", 90);
            return lvPriorityEvents;
        }

        private TextBox CreateNotificationsTextBox()
        {
            txtNotifications = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.LightYellow,
            };
            return txtNotifications;
        }

        private ListBox CreateRecommendationsListBox()
        {
            lbRecommendations = new ListBox();
            return lbRecommendations;
        }

        private ListBox CreateRecentlyViewedListBox()
        {
            lbRecent = new ListBox();
            return lbRecent;
        }

        private void SetupEventHandlers()
        {
            // Simple event handlers
            chkDate.CheckedChanged += ChkDate_CheckedChanged;
            btnSearch.Click += BtnSearch_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnBack.Click += BtnBack_Click;
            
            lvEvents.DoubleClick += LvEvents_DoubleClick;
            lvPriorityEvents.DoubleClick += LvPriorityEvents_DoubleClick;
            lbRecommendations.DoubleClick += LbRecommendations_DoubleClick;
            lbRecent.DoubleClick += LbRecent_DoubleClick;
            
            txtSearch.TextChanged += Search_Changed;
            cbCategory.SelectedIndexChanged += Search_Changed;
            cbSort.SelectedIndexChanged += Search_Changed;
            dtpDate.ValueChanged += Search_Changed;
            
            this.Shown += EventsForm_Shown;
        }

        private void LoadInitialData()
        {
            LoadCategories(); // Uses HashSet for unique categories
            var upcomingEvents = EventManager.Instance.GetUpcoming(60); // Uses SortedDictionary for date organization
            LoadEvents(upcomingEvents);
            UpdateRecommendations(); // Uses LinkedList for search tracking
        }

        // Event handlers
        private void ChkDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpDate.Enabled = chkDate.Checked;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            DoSearch(); // Demonstrates Dictionary filtering and SortedDictionary queries
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll(); // Refreshes all data structures
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Search_Changed(object sender, EventArgs e)
        {
            DoSearch(); // Real-time searching using multiple data structures
        }

        private void EventsForm_Shown(object sender, EventArgs e)
        {
            PopulateRecentlyViewed(lbRecent);   // DEMONSTRATES: Stack<Event> operations (LIFO)
            LoadPriorityEvents();               // DEMONSTRATES: PriorityQueue<Event,int> operations
            LoadNotifications();                // DEMONSTRATES: Queue<string> operations (FIFO)
        }

        private void LvEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lvEvents.SelectedItems.Count == 0) return;
            var ev = lvEvents.SelectedItems[0].Tag as Event;
            if (ev == null) return;

            // DEMONSTRATES: Stack.Push() operation - adds to recently viewed
            EventManager.Instance.PushRecentlyViewed(ev);
            ShowEventDetails(ev);
            RefreshRecentlyViewed();
        }

        private void LvPriorityEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lvPriorityEvents.SelectedItems.Count == 0) return;
            var ev = lvPriorityEvents.SelectedItems[0].Tag as Event;
            if (ev == null) return;

            // DEMONSTRATES: Stack.Push() operation
            EventManager.Instance.PushRecentlyViewed(ev);
            ShowEventDetails(ev);
            RefreshRecentlyViewed();
        }

        private void LbRecommendations_DoubleClick(object sender, EventArgs e)
        {
            if (lbRecommendations.SelectedItem is Event ev)
            {
                // DEMONSTRATES: Stack.Push() operation
                EventManager.Instance.PushRecentlyViewed(ev);
                ShowEventDetails(ev);
                RefreshRecentlyViewed();
            }
        }

        private void LbRecent_DoubleClick(object sender, EventArgs e)
        {
            if (lbRecent.SelectedItem is Event evt)
            {
                ShowEventDetails(evt);
            }
        }

        // Business logic methods demonstrating data structure usage
        private void LoadCategories()
        {
            cbCategory.Items.Clear();
            cbCategory.Items.Add("All");
            
            // DEMONSTRATES: HashSet operations for unique categories
            foreach (var c in EventManager.Instance.GetCategories()) 
            {
                cbCategory.Items.Add(c);
            }
            cbCategory.SelectedIndex = 0;
        }

        private void LoadEvents(IEnumerable<Event> events)
        {
            lvEvents.Items.Clear();
            foreach (var ev in events)
            {
                var dateStr = ev.Date.ToString("yyyy-MM-dd");
                var lvi = new ListViewItem(new string[] { ev.Title, dateStr, ev.Category, ev.Location });
                lvi.Tag = ev;
                
                // Color-code by priority
                if (IsHighPriorityEvent(ev))
                {
                    lvi.BackColor = Color.LightCoral;
                    lvi.ForeColor = Color.DarkRed;
                }
                else if (ev.Date <= DateTime.Today.AddDays(3))
                {
                    lvi.BackColor = Color.LightYellow;
                }
                
                lvEvents.Items.Add(lvi);
            }
        }

        private void LoadPriorityEvents()
        {
            lvPriorityEvents.Items.Clear();
            
            // PROPER PRIORITY QUEUE USAGE - Get as Queue, not List
            var priorityQueue = EventManager.Instance.GetHighPriorityEventsQueue();
            
            // Process the queue in priority order (Queue maintains FIFO from PriorityQueue)
            while (priorityQueue.Count > 0)
            {
                var ev = priorityQueue.Dequeue(); // Proper Queue.Dequeue() operation
                
                var priority = GetPriorityText(ev);
                var title = ev.Title.Length > 20 ? ev.Title.Substring(0, 17) + "..." : ev.Title;
                var dateStr = ev.Date.ToString("MM/dd");
                
                var lvi = new ListViewItem(new string[] { title, dateStr, priority });
                lvi.Tag = ev;
                
                // Color code by priority level
                switch (priority)
                {
                    case "Critical":
                        lvi.BackColor = Color.Red;
                        lvi.ForeColor = Color.White;
                        break;
                    case "High":
                        lvi.BackColor = Color.Orange;
                        break;
                    case "Urgent":
                        lvi.BackColor = Color.Yellow;
                        break;
                }
                
                lvPriorityEvents.Items.Add(lvi);
            }
        }

        private void LoadNotifications()
        {
            // PROPER QUEUE USAGE - Get as Queue, not List
            var notificationsQueue = EventManager.Instance.GetNotificationsQueue();
            
            var notificationTexts = new List<string>();
            int count = 1;
            
            // Process the queue in FIFO order
            while (notificationsQueue.Count > 0 && count <= 3)
            {
                var notification = notificationsQueue.Dequeue(); // Proper Queue.Dequeue() operation
                notificationTexts.Add($"{count}. {notification}");
                count++;
            }
            
            string notificationText;
            if (notificationTexts.Count > 0)
            {
                notificationText = string.Join("\r\n", notificationTexts);
                
                // Show if there are more in the queue
                var remainingCount = EventManager.Instance.GetNotificationCount();
                if (remainingCount > 0)
                {
                    notificationText += $"\r\n... and {remainingCount} more in queue";
                }
            }
            else
            {
                notificationText = "No new notifications in queue.";
            }
            
            txtNotifications.Text = notificationText;
        }

        private void RefreshAll()
        {
            LoadCategories();
            DoSearch();
            UpdateRecommendations();
            LoadPriorityEvents();
            LoadNotifications();
        }

        private void DoSearch()
        {
            var q = txtSearch.Text.Trim();
            IEnumerable<Event> results;
            
            if (string.IsNullOrWhiteSpace(q))
            {
                results = EventManager.Instance.GetAllEvents();
            }
            else
            {
                results = EventManager.Instance.Search(q);
            }

            // Category filter
            if (cbCategory.SelectedItem != null && cbCategory.SelectedItem.ToString() != "All")
            {
                var cat = cbCategory.SelectedItem.ToString();
                var filteredResults = new List<Event>();
                foreach (var ev in results)
                {
                    if (string.Equals(ev.Category, cat, StringComparison.OrdinalIgnoreCase))
                    {
                        filteredResults.Add(ev);
                    }
                }
                results = filteredResults;
            }

            // Date filter
            if (chkDate.Checked)
            {
                var d = dtpDate.Value.Date;
                var filteredResults = new List<Event>();
                foreach (var ev in results)
                {
                    if (ev.Date.Date == d)
                    {
                        filteredResults.Add(ev);
                    }
                }
                results = filteredResults;
            }

            // Sorting
            var resultsList = results.ToList();
            switch (cbSort.SelectedIndex)
            {
                case 0: // Date ascending
                    resultsList.Sort((x, y) => x.Date.CompareTo(y.Date));
                    break;
                case 1: // Date descending  
                    resultsList.Sort((x, y) => y.Date.CompareTo(x.Date));
                    break;
                case 2: // Name A-Z
                    resultsList.Sort((x, y) => string.Compare(x.Title, y.Title, StringComparison.OrdinalIgnoreCase));
                    break;
                case 3: // Category
                    resultsList.Sort((x, y) => string.Compare(x.Category, y.Category, StringComparison.OrdinalIgnoreCase));
                    break;
                case 4: // Priority
                    resultsList.Sort((x, y) => {
                        int xPriority = IsHighPriorityEvent(x) ? 0 : 1;
                        int yPriority = IsHighPriorityEvent(y) ? 0 : 1;
                        int priorityCompare = xPriority.CompareTo(yPriority);
                        return priorityCompare == 0 ? x.Date.CompareTo(y.Date) : priorityCompare;
                    });
                    break;
            }

            LoadEvents(resultsList);
            
            // Record search for recommendations
            if (!string.IsNullOrWhiteSpace(q)) 
            {
                recService.AddSearch(q);
            }
            UpdateRecommendations();
        }

        private void ShowEventDetails(Event ev)
        {
            var priorityInfo = IsHighPriorityEvent(ev) ? $"\n⚠️ PRIORITY: {GetPriorityText(ev)}" : "";
            var dateStr = ev.Date.ToString("yyyy-MM-dd");
            var msg = $"{ev.Title}{priorityInfo}\n\n📅 Date: {dateStr}\n🏷️ Category: {ev.Category}\n📍 Location: {ev.Location}\n\n📝 Description:\n{ev.Description}";
            MessageBox.Show(msg, "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateRecommendations()
        {
            lbRecommendations.Items.Clear();
            
            var recentQueries = recService.GetRecent().ToList();
            var recs = new List<Event>();
            
            foreach (var query in recentQueries)
            {
                var recommendations = EventManager.Instance.Recommend(query, 3);
                foreach (var rec in recommendations)
                {
                    if (!recs.Contains(rec))
                    {
                        recs.Add(rec);
                    }
                }
            }
            
            // Limit recommendations to fit in smaller space
            var finalRecs = recs.Take(5).ToList();
            if (finalRecs.Count == 0) 
            {
                finalRecs = EventManager.Instance.GetUpcoming(5).ToList();
            }
            
            foreach (var r in finalRecs) 
            {
                lbRecommendations.Items.Add(r);
            }
        }

        private void PopulateRecentlyViewed(ListBox lbRecentTarget)
        {
            lbRecentTarget.Items.Clear();
            
            var recentlyViewedStack = EventManager.Instance.GetRecentlyViewedStack(4);
            
            // Process the stack in LIFO order
            while (recentlyViewedStack.Count > 0)
            {
                var recentEvent = recentlyViewedStack.Pop(); // Proper Stack.Pop() operation
                lbRecentTarget.Items.Add(recentEvent);
            }
        }

        private void RefreshRecentlyViewed()
        {
            PopulateRecentlyViewed(lbRecent);
        }

        private bool IsHighPriorityEvent(Event e)
        {
            string[] urgentCategories = { "Safety", "Utilities", "Roads", "Health" };
            foreach (var category in urgentCategories)
            {
                if (string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return e.Date <= DateTime.Today.AddDays(3);
        }

        private string GetPriorityText(Event ev)
        {
            if (string.Equals(ev.Category, "Safety", StringComparison.OrdinalIgnoreCase)) return "Critical";
            if (string.Equals(ev.Category, "Health", StringComparison.OrdinalIgnoreCase)) return "High";
            if (string.Equals(ev.Category, "Utilities", StringComparison.OrdinalIgnoreCase)) return "High";
            if (ev.Date <= DateTime.Today.AddDays(1)) return "Urgent";
            if (ev.Date <= DateTime.Today.AddDays(3)) return "Medium";
            return "Normal";
        }
    }
}

