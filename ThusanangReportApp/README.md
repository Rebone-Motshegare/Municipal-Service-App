# Thusanang Municipal Services Application

A comprehensive Windows Forms application for managing municipal service requests, reporting issues, and viewing local events. Built with .NET 9 and C# 13.0, featuring advanced data structures including Binary Search Trees, Min-Heaps, and Graph algorithms.

---

## ?? Table of Contents

- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [How to Run the Application](#how-to-run-the-application)
- [Application Features](#application-features)
- [Project Structure](#project-structure)
- [Technologies Used](#technologies-used)
- [Documentation](#documentation)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)

---

## ? Features

### ?? Report Issues
- Submit infrastructure and service issues
- Attach multiple files (images, documents)
- Category selection with 10+ categories
- Progress tracking with engagement feedback
- Unique reference ID generation

### ?? Local Events & Announcements
- Browse 1000+ municipal events
- Advanced filtering (category, date range, text search)
- Event recommendations based on search history
- Comprehensive statistics dashboard
- Chronological event organization

### ?? Service Request Status
- **Binary Search Tree** for O(log n) ID-based searching
- **Min-Heap** for priority queue management
- **Graph algorithms** for relationship tracking
  - Breadth-First Search (BFS)
  - Depth-First Search (DFS)
  - Prim's Minimum Spanning Tree
  - Dijkstra's Shortest Path
- Filter by status (Pending, In Progress, Completed, OnHold, Rejected)
- Sort by priority (Critical, High, Medium, Low)
- View related requests and dependencies

---

## ?? Prerequisites

Before running the application, ensure you have the following installed:

### Required Software

1. **Windows Operating System**
   - Windows 10 or Windows 11 (64-bit recommended)

2. **.NET 9 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/9.0
   - Verify installation by opening Command Prompt and running:
     ```bash
     dotnet --version
     ```
   - Should display: `9.0.x` or higher

3. **Visual Studio 2022** (Recommended) or **Visual Studio Code**
   
   **Option A: Visual Studio 2022 (Recommended)**
   - Download Community Edition (free): https://visualstudio.microsoft.com/downloads/
   - During installation, select the following workloads:
     - ? **.NET desktop development**
     - ? **Windows Forms development**
   
   **Option B: Visual Studio Code**
   - Download from: https://code.visualstudio.com/
   - Install the **C# Dev Kit** extension
   - Install the **.NET Extension Pack**

### Optional but Recommended
- **Git** for version control: https://git-scm.com/downloads

---

## ?? Installation

### Method 1: Clone from Repository (if applicable)

1. **Open Command Prompt or Terminal**
   ```bash
   cd C:\Projects
   git clone <repository-url>
   cd ThusanangReportApp
   ```

### Method 2: Download and Extract

1. **Download the project ZIP file**
2. **Extract to a folder** (e.g., `C:\Projects\ThusanangReportApp`)
3. **Open Command Prompt** and navigate to the folder:
   ```bash
   cd C:\Projects\ThusanangReportApp
   ```

### Verify Project Structure

Ensure your folder contains:
```
ThusanangReportApp/
??? ThusanangReportApp.csproj    ? Main project file
??? Program.cs
??? Domain/
??? Data/
??? Services/
??? Forms/
??? Resources/
```

---

## ?? How to Run the Application

### Option 1: Using Visual Studio 2022 (Recommended)

#### Step 1: Open the Project
1. **Launch Visual Studio 2022**
2. Click **"Open a project or solution"**
3. Navigate to your project folder
4. Select `ThusanangReportApp.csproj`
5. Click **Open**

#### Step 2: Restore Dependencies
Visual Studio will automatically restore NuGet packages. If not:
1. Right-click on the solution in **Solution Explorer**
2. Select **"Restore NuGet Packages"**

#### Step 3: Build the Project
1. Click **Build** menu ? **Build Solution** (or press `Ctrl+Shift+B`)
2. Wait for the build to complete
3. Check the **Output** window for "Build succeeded"

#### Step 4: Run the Application
**Method A: Using Debug Mode** (recommended for development)
1. Press `F5` or click the green **? Start** button
2. Application will launch with debugger attached

**Method B: Without Debug Mode**
1. Press `Ctrl+F5` or click **Debug** ? **Start Without Debugging**
2. Application will launch without debugger

#### Expected Result:
The **Main Menu** window should appear with three buttons:
- ?? Report Issues
- ?? Local Events and Announcements
- ?? Service Request Status

---

### Option 2: Using Visual Studio Code

#### Step 1: Open the Project
1. **Launch Visual Studio Code**
2. Click **File** ? **Open Folder**
3. Select the `ThusanangReportApp` folder
4. Click **Select Folder**

#### Step 2: Restore Dependencies
1. Open the **Terminal** in VS Code (`Ctrl+` ` or View ? Terminal)
2. Run:
   ```bash
   dotnet restore
   ```

#### Step 3: Build the Project
```bash
dotnet build
```

#### Step 4: Run the Application
```bash
dotnet run
```

#### Expected Result:
The application window should appear on your screen.

---

### Option 3: Using Command Line

#### Step 1: Open Command Prompt
1. Press `Win+R`, type `cmd`, press Enter
2. Navigate to the project folder:
   ```bash
   cd C:\Users\Siyabonga\Downloads\ThusanangReportApp\ThusanangReportApp
   ```

#### Step 2: Restore Dependencies
```bash
dotnet restore
```

#### Step 3: Build the Application
```bash
dotnet build
```

#### Step 4: Run the Application
```bash
dotnet run
```

#### Alternative: Run the Compiled Executable
After building, you can run the `.exe` directly:
```bash
cd bin\Debug\net9.0-windows
ThusanangReportApp.exe
```

---

## ?? Application Features

### Main Menu
Upon launching, you'll see three main options:

#### 1. ?? Report Issues
**Purpose**: Submit infrastructure and service issues to the municipality

**How to Use**:
1. Click **"Report Issues"** button
2. Fill in the form:
   - **Location**: Enter the address or location (required)
   - **Category**: Select from dropdown (Water, Roads, Electricity, etc.)
   - **Description**: Describe the issue in detail
3. **Attach files** (optional):
   - Click **"Attach Files"** button
   - Select up to 5 images/documents
   - Watch the progress bar load each file
4. Click **"Submit"** button
5. Receive confirmation with unique reference ID (e.g., `ISS-2025-001`)

**Features**:
- ? Form validation (required fields)
- ? Multiple file attachments with progress tracking
- ? Engagement feedback system
- ? Unique reference generation
- ? Data persistence

---

#### 2. ?? Local Events and Announcements
**Purpose**: Browse and search upcoming municipal events

**How to Use**:
1. Click **"Local Events and Announcements"** button
2. Browse events in the main list view
3. **Filter by Category**:
   - Use the **Category** dropdown
   - Select specific category or "All Categories"
4. **Filter by Date Range**:
   - Set **Start Date** and **End Date** using date pickers
   - Click **"Apply Date Filter"**
5. **Search by Text**:
   - Enter keywords in the **Search** box
   - Searches across event titles and descriptions
   - Results update in real-time
6. **View Recommendations**:
   - Based on your search history
   - Shows top 3 recommended events
7. **Clear Filters**:
   - Click **"Clear Filters"** to reset all filters

**Features**:
- ? 1000+ pre-loaded sample events
- ? Advanced multi-criteria filtering
- ? Real-time search
- ? Recommendation engine based on search history
- ? Statistics dashboard (total events, filtered count, categories)
- ? Recent search history (last 5 searches)

**Data Structures Used**:
- `SortedDictionary<string, List<Event>>` - Category-based organization
- `HashSet<string>` - Unique category tracking
- `Queue<Event>` - Chronological event ordering
- `Stack<string>` - Search history (LIFO)

---

#### 3. ?? Service Request Status
**Purpose**: Track service requests using advanced data structures and algorithms

**How to Use**:

##### Viewing All Requests
- Default view shows all 15 sample requests
- Displayed in BST in-order traversal (sorted by ID)

##### Search by ID
1. Enter request ID (e.g., "SR" or full ID) in **Search** box
2. Click **"Search BST"** button
3. Results display matching requests (O(log n) search)

##### Filter by Status
1. Select status from **Status Filter** dropdown:
   - All Statuses
   - Pending
   - In Progress
   - Completed
   - On Hold
   - Rejected
2. List updates automatically

##### Sort by Priority
1. Click **"Sort by Priority (Heap)"** button
2. Requests reorder by urgency:
   - ?? Critical (highest)
   - ?? High
   - ?? Medium
   - ?? Low (lowest)

##### View BST Order
1. Click **"Show BST Order"** button
2. Displays requests in BST in-order traversal (sorted by ID)

##### View Minimum Spanning Tree
1. Click **"Show Graph MST"** button
2. Displays optimal connection structure using Prim's algorithm
3. Shows relationships between related requests

##### View Request Details
1. **Double-click** any request in the list
2. Details window shows:
   - Full request information
   - Current status and progress
   - Assigned personnel
   - Related requests (via graph traversal)

##### Refresh Data
- Click **"Refresh"** to reload all requests

##### Statistics Panel
Displays real-time metrics:
- Total requests count
- Status breakdown (Pending, In Progress, Completed, OnHold, Rejected)
- BST height (tree balance indicator)
- Graph vertex count (total requests)
- Graph edge count (relationships)

**Features**:
- ? Binary Search Tree for O(log n) ID lookups
- ? Min-Heap for O(1) priority access
- ? Graph algorithms:
  - BFS (Breadth-First Search) - Find related requests
  - DFS (Depth-First Search) - Deep relationship exploration
  - Prim's MST - Optimal connection structure
  - Dijkstra's - Shortest relationship path
- ? Color-coded status indicators
- ? Bold font for high-priority requests
- ? Comprehensive statistics dashboard

**Data Structures Used**:
- `ServiceRequestBST` - Binary Search Tree
- `ServiceRequestMinHeap` - Min-Heap Priority Queue
- `ServiceRequestGraph` - Undirected Graph with adjacency list

**Algorithms Implemented**:
| Algorithm | Complexity | Purpose |
|-----------|------------|---------|
| BST Insert/Search | O(log n) | Fast ID-based lookups |
| Heap Insert/ExtractMin | O(log n) | Priority management |
| BFS Traversal | O(V + E) | Find all related requests |
| DFS Traversal | O(V + E) | Deep relationship chains |
| Prim's MST | O(E log V) | Optimal connection structure |
| Dijkstra's Shortest Path | O((V+E) log V) | Find connection distance |

---

## ?? Project Structure

```
ThusanangReportApp/
?
??? Domain/                              # Business entities
?   ??? Issue.cs                         # Issue model
?   ??? Event.cs                         # Event model
?   ??? ServiceRequest.cs                # Service request model
?
??? Data/                                # Data management layer
?   ??? IssueStore.cs                    # In-memory issue storage
?   ??? EventManager.cs                  # Event management with collections
?   ??? ServiceRequestManager.cs         # Combines BST, Heap, and Graph
?   ??? Trees/                           # Advanced data structures
?       ??? ServiceRequestBST.cs         # Binary Search Tree
?       ??? ServiceRequestMinHeap.cs     # Min-Heap (Priority Queue)
?       ??? ServiceRequestGraph.cs       # Graph with MST and shortest path
?
??? Services/                            # Business logic layer
?   ??? UIStyles.cs                      # Consistent UI styling
?   ??? RecommendationService.cs         # Event recommendation engine
?
??? Forms/                               # Presentation layer (Windows Forms)
?   ??? MainMenuForm.cs                  # Main menu interface
?   ??? ReportIssuesForm.cs              # Issue reporting form
?   ??? EventsForm.cs                    # Events browsing form
?   ??? ServiceRequestStatusForm.cs      # Service request tracking form
?   ??? *.Designer.cs                    # Auto-generated designer files
?   ??? *.resx                           # Resource files
?
??? Resources/                           # Application resources
?   ??? EventIcon.jpg                    # Event icon image
?
??? Documentation/                       # Project documentation
?   ??? README.md                        # This file
?   ??? README_Complete_Implementation.md # Complete implementation guide
?   ??? QUICK_REFERENCE.md               # Quick reference guide
?   ??? DESIGNER_GUIDE.md                # Windows Forms Designer guide
?   ??? DataStructures_Efficiency_Explanation.md # Data structures analysis
?   ??? ServiceRequest_DataStructures_Documentation.md # Technical docs
?   ??? PROGPOE-PART3_Project_Report.md  # Project completion report
?
??? Program.cs                           # Application entry point
??? ThusanangReportApp.csproj            # Project configuration file
```

---

## ??? Technologies Used

### Core Technologies
- **.NET 9.0** - Latest .NET framework
- **C# 13.0** - Modern C# language features
- **Windows Forms** - Desktop UI framework

### Data Structures Implemented
- **Binary Search Tree (BST)** - O(log n) search, insert, delete
- **Min-Heap** - O(1) priority access, O(log n) insert/extract
- **Graph (Adjacency List)** - Relationship modeling

### Algorithms Implemented
- **Tree Traversals** - In-order, Pre-order, Post-order
- **Breadth-First Search (BFS)** - Level-by-level traversal
- **Depth-First Search (DFS)** - Deep recursive exploration
- **Prim's Algorithm** - Minimum Spanning Tree
- **Dijkstra's Algorithm** - Shortest path finding

### .NET Collections Used
- `List<T>` - Dynamic arrays
- `Dictionary<TKey, TValue>` - Hash-based key-value storage
- `SortedDictionary<TKey, TValue>` - Sorted key-value pairs
- `HashSet<T>` - Unique element set
- `Queue<T>` - FIFO queue
- `Stack<T>` - LIFO stack
- `PriorityQueue<TElement, TPriority>` - Priority-based queue

---

## ?? Documentation

### Available Documentation Files

1. **README.md** (this file)
   - How to run the application
   - Feature overview
   - Installation instructions

2. **README_Complete_Implementation.md**
   - Detailed implementation guide
   - Code structure explanation
   - Development guidelines

3. **QUICK_REFERENCE.md**
   - Quick command reference
   - Common operations
   - Keyboard shortcuts

4. **DESIGNER_GUIDE.md**
   - Windows Forms Designer best practices
   - How to modify UI components
   - Troubleshooting designer issues

5. **DataStructures_Efficiency_Explanation.md**
   - Detailed data structure analysis
   - Algorithm complexity explanations
   - Performance comparisons
   - Real-world examples

6. **ServiceRequest_DataStructures_Documentation.md**
   - Technical documentation for Service Request Status feature
   - Data structure operations
   - UI component descriptions

7. **PROGPOE-PART3_Project_Report.md**
   - Project completion report
   - Challenges faced and solutions
   - Learning journey
   - Future enhancements

### Code References
All implementation files include comprehensive comments and references to:
- Microsoft .NET documentation
- GeeksforGeeks algorithm tutorials
- Data structure explanations

---

## ?? Troubleshooting

### Issue 1: Application Won't Start

**Error**: "The application failed to initialize properly"

**Solutions**:
1. **Verify .NET 9 is installed**:
   ```bash
   dotnet --version
   ```
   Should show `9.0.x` or higher

2. **Restore NuGet packages**:
   ```bash
   dotnet restore
   ```

3. **Clean and rebuild**:
   ```bash
   dotnet clean
   dotnet build
   ```

4. **Check for missing dependencies**:
   - Open `.csproj` file
   - Ensure `<TargetFramework>net9.0-windows</TargetFramework>` is present

---

### Issue 2: Build Errors

**Error**: "The type or namespace name 'X' could not be found"

**Solutions**:
1. **Restore packages**:
   ```bash
   dotnet restore
   ```

2. **Check using directives** at the top of files:
   ```csharp
   using System;
   using System.Collections.Generic;
   using ThusanangReportApp.Domain;
   using ThusanangReportApp.Data;
   ```

3. **Verify file references** in `.csproj`

---

### Issue 3: Designer Won't Open

**Error**: "The designer cannot process the code"

**Solutions**:
1. **Never manually edit `.Designer.cs` files**
2. **Right-click form** ? **View Code** to see code-behind
3. **Right-click form** ? **View Designer** to see visual designer
4. **Rebuild solution** if designer is corrupted:
   ```bash
   dotnet clean
   dotnet build
   ```

See `DESIGNER_GUIDE.md` for more details.

---

### Issue 4: Data Not Persisting

**Note**: This application uses **in-memory storage** for demonstration purposes.

**Expected Behavior**:
- Data persists during the current application session
- Data is cleared when application closes

**To Add Persistence**:
- Implement database storage (SQL Server, SQLite)
- Add file-based serialization (JSON, XML)
- See future enhancements in project report

---

### Issue 5: Performance Issues

**Symptoms**: Slow response time when filtering events or searching requests

**Solutions**:
1. **Check sample data size**:
   - Events: 1000+ items (should be fast)
   - Service Requests: 15 items (should be instant)

2. **Verify data structure usage**:
   - BST search should be O(log n)
   - Heap peek should be O(1)
   - Check BST height in statistics (should be ~log?(n))

3. **Profile the application**:
   - Use Visual Studio Performance Profiler
   - Identify bottlenecks

---

### Issue 6: Missing Files or References

**Error**: "Could not find file 'X' or assembly 'Y'"

**Solutions**:
1. **Check project structure** matches the folder layout above
2. **Verify all files are present**:
   ```bash
   dir /s *.cs
   ```
3. **Check `.csproj` file** for correct references
4. **Re-clone or re-extract** the project if files are missing

---

### Issue 7: Windows Compatibility

**Error**: Application won't run on Linux/Mac

**Explanation**: 
- Windows Forms is **Windows-only**
- Requires Windows 10 or Windows 11
- .NET 9 supports cross-platform, but Windows Forms does not

**Alternatives**:
- Use Windows machine or VM
- Consider migrating to **.NET MAUI** or **Avalonia** for cross-platform support

---

## ?? Contributing

If you'd like to contribute or extend this project:

### Suggested Enhancements
1. **Database Integration**:
   - SQL Server or SQLite for persistence
   - Entity Framework Core for ORM

2. **Authentication**:
   - User login system
   - Role-based access (Admin, Dispatcher, Citizen)

3. **Notifications**:
   - Email notifications for status updates
   - Push notifications

4. **Maps Integration**:
   - Display issue/request locations on map
   - Bing Maps or Google Maps integration

5. **Reporting**:
   - PDF report generation
   - Excel export functionality

6. **Self-Balancing Trees**:
   - Implement AVL or Red-Black tree for guaranteed O(log n)

7. **Mobile App**:
   - .NET MAUI version for iOS/Android

### Development Guidelines
1. Follow the existing layered architecture
2. Add unit tests for new features
3. Document new data structures and algorithms
4. Update relevant documentation files

---

## ?? License

This project was created as part of the **PROG6212 Programming 2B** course.

**Educational Use**: This project is for educational purposes and demonstrates:
- Advanced data structures (BST, Heap, Graph)
- Algorithm implementation (BFS, DFS, Prim's, Dijkstra's)
- Windows Forms development
- Layered architecture design

---

## ?? Support

For questions or issues:

1. **Check Documentation**:
   - Review documentation files in the project
   - See `QUICK_REFERENCE.md` for common operations

2. **Review Code Comments**:
   - All files include detailed comments
   - References to external documentation provided

3. **GeeksforGeeks References**:
   - Algorithm explanations: https://www.geeksforgeeks.org/
   - Data structure tutorials: https://www.geeksforgeeks.org/data-structures/

4. **Microsoft Documentation**:
   - .NET API browser: https://learn.microsoft.com/en-us/dotnet/api/
   - C# documentation: https://learn.microsoft.com/en-us/dotnet/csharp/

---

## ?? Academic Acknowledgment

**Project**: PROG6212 Programming 2B - POE Part 3  
**Topic**: Advanced Data Structures and Algorithms  
**Framework**: .NET 9, C# 13.0  
**IDE**: Visual Studio 2022  

### Key Learning Outcomes Demonstrated
? Implementation of Binary Search Trees  
? Implementation of Min-Heap (Priority Queue)  
? Graph representation and traversal  
? Advanced algorithms (Prim's MST, Dijkstra's shortest path)  
? Algorithm complexity analysis (Big O notation)  
? Windows Forms development  
? Layered architecture design  
? Object-oriented programming principles  

---

## ?? Quick Start Summary

**For the impatient developer:**

```bash
# 1. Navigate to project folder
cd C:\Users\Siyabonga\Downloads\ThusanangReportApp\ThusanangReportApp

# 2. Restore dependencies
dotnet restore

# 3. Build project
dotnet build

# 4. Run application
dotnet run
```

**Or in Visual Studio**: `F5` to run with debugging, `Ctrl+F5` to run without debugging.

---

**Enjoy exploring the Thusanang Municipal Services Application!** ??

For detailed implementation insights, see `PROGPOE-PART3_Project_Report.md`.
