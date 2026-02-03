using System;
using System.Windows.Forms;
using ThusanangReportApp.Forms;
using ThusanangReportApp.Data;

namespace ThusanangReportApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize(); // .NET 6+ Windows Forms default
            
            // Initialize data managers (singleton pattern - seeds sample data)
            var issueStore = new IssueStore();
            var _ = EventManager.Instance; // Ensure events are seeded
            var __ = ServiceRequestManager.Instance; // Ensure service requests are seeded
            
            Application.Run(new MainMenuForm());
        }
    }
}
