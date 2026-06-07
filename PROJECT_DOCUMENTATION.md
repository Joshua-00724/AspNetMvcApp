# AspNetMvcApp - Project Documentation

## Project Overview
- **Project Name**: AspNetMvcApp
- **Project Type**: ASP.NET Core Web App (Model-View-Controller)
- **Created Date**: May 26, 2026
- **Location**: `C:\Users\joshu\Josh_dev\dotnet_projects\AspNetMvcApp`

## Environment & Dependencies

### .NET SDK Information
- **.NET SDK Version**: 8.0.202
- **ASP.NET Core Runtime**: 8.0.2
- **Minimum Target Framework**: .NET 8.0

### System Requirements Met
✅ .NET SDK 8.0.202 installed
✅ ASP.NET Core 8.0.2 runtime available
✅ Windows OS compatible

## Project Structure

### Key Directories
```
AspNetMvcApp/
├── Controllers/          # MVC Controllers for handling requests
├── Models/              # Data models and business logic classes
├── Views/               # Razor view templates for rendering UI
│   ├── Home/           # Home controller views
│   └── Shared/         # Shared layout and partial views
├── wwwroot/            # Static files (CSS, JavaScript, images)
├── Properties/         # Project properties and settings
├── appsettings.json    # Application configuration
└── Program.cs          # Application entry point and configuration
```

### Important Files
- **Program.cs**: Application startup configuration and middleware setup
- **appsettings.json**: Configuration settings (database, logging, etc.)
- **AspNetMvcApp.csproj**: Project file with dependencies and build settings
- **Startup Views**: Home/Index view in `Views/Home/`

## Project Configuration

### Default Middleware
- ASP.NET Core MVC routing
- Static file serving (wwwroot)
- Razor view engine
- Default error handling

### Routing
- Default route: `{controller=Home}/{action=Index}/{id?}`
- Home controller serves as the default entry point

## Getting Started

### Build the Project
```powershell
dotnet build
```

### Run the Application
```powershell
dotnet run
```
The application will typically run on `https://localhost:7123` and `http://localhost:5000`

### Restore Dependencies
```powershell
dotnet restore
```

## Development Workflow

### Adding a New Controller
1. Create a new file in `Controllers/` folder
2. Inherit from `Controller` base class
3. Create action methods that return `IActionResult`
4. Create corresponding views in `Views/{ControllerName}/` folder

### Adding a New View
1. Create `.cshtml` files in the appropriate `Views/` subdirectory
2. Use Razor syntax for dynamic content binding
3. Reference shared layouts as needed

### Adding Models
1. Create model classes in the `Models/` folder
2. Define properties matching your data structure
3. Use data annotations for validation if needed

## Dependencies & NuGet Packages
Auto-installed with ASP.NET Core MVC template:
- Microsoft.AspNetCore.Mvc
- Microsoft.AspNetCore.StaticFiles
- Razor view engine
- ASP.NET Core runtime components

To add additional packages:
```powershell
dotnet add package {PackageName}
```

## Testing
No testing framework configured by default. To add tests:
```powershell
dotnet new xunit -n AspNetMvcApp.Tests
dotnet add reference AspNetMvcApp.csproj
```

## Deployment Considerations
- Ensure `appsettings.Production.json` is configured for production environments
- Set appropriate logging levels for production
- Configure database connection strings securely
- Use environment variables for sensitive configuration

## Next Steps
1. Review the default Home controller and views
2. Customize the layout in `Views/Shared/_Layout.cshtml`
3. Add your own controllers and models
4. Configure database context if needed (Entity Framework Core)
5. Implement business logic in Models

## Useful Commands
| Command | Purpose |
|---------|---------|
| `dotnet run` | Run the application |
| `dotnet build` | Build the project |
| `dotnet clean` | Remove build artifacts |
| `dotnet publish` | Prepare for deployment |
| `dotnet test` | Run unit tests (if configured) |
| `dotnet add package` | Add NuGet packages |

## Notes & Changes Log
- **Initial Setup (May 26, 2026)**: Created ASP.NET Core MVC project with .NET 8.0
- **Feature Implementation (May 26, 2026)**: 
  - Implemented Task Manager application
  - Added Entity Framework Core with SQLite
  - Created Task model with properties: Title, Description, Status, Priority, DueDate, CreatedDate, LastUpdatedDate, IsDeleted
  - Created TasksController with full CRUD operations
  - Created Views for Task management (Index, Create, Edit, Delete)
  - Database migration applied successfully
  - Task statuses: Pending, InProgress, Completed, OnHold
  - Task priorities: Low, Medium, High, Critical

## Current Feature Set - Task Manager

### Models
- **Task**: Core entity with comprehensive properties
  - Status enumeration with 4 states
  - Priority enumeration with 4 levels
  - Soft-delete support (IsDeleted flag)
  - Timestamp tracking (CreatedDate, LastUpdatedDate)

### Controllers
- **TasksController**: Manages all task operations
  - GET /Tasks - List all tasks with optional filtering
  - GET /Tasks/Create - Create form
  - POST /Tasks/Create - Save new task
  - GET /Tasks/Edit/{id} - Edit form
  - POST /Tasks/Edit/{id} - Update task
  - GET /Tasks/Delete/{id} - Delete confirmation
  - POST /Tasks/Delete/{id} - Execute soft delete
  - POST /Tasks/ChangeStatus/{id} - Quick status change

### Views
1. **Index** (`Views/Tasks/Index.cshtml`)
   - Displays all active tasks in a table
   - Shows task summary statistics
   - Color-coded status and priority badges
   - Quick action buttons for Edit/Delete
   - Responsive Bootstrap layout

2. **Create** (`Views/Tasks/Create.cshtml`)
   - Form for creating new tasks
   - Bootstrap styling with validation
   - All fields except Description are required

3. **Edit** (`Views/Tasks/Edit.cshtml`)
   - Form for editing existing tasks
   - Displays creation and update timestamps
   - Pre-populated form fields
   - Bootstrap styling

4. **Delete** (`Views/Tasks/Delete.cshtml`)
   - Confirmation page before deletion
   - Displays full task details
   - Warning message about data loss
   - Soft-delete implementation (data preserved)

### Database
- **Provider**: SQLite
- **Connection**: Local file-based (TaskManager.db)
- **Tables**: Tasks, __EFMigrationsHistory
- **Indexes**: Status, CreatedDate, IsDeleted (for query optimization)

## Technology Stack
- ASP.NET Core 8.0 MVC
- Entity Framework Core 8.0.3
- SQLite Database
- Bootstrap 5 (UI Framework)
- Razor View Engine
- Dependency Injection

---
Last Updated: May 26, 2026
