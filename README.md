# Platform Demo - Service Plan & Timesheet Management

A professional ASP.NET Core 8 web application for managing service plans and tracking work timesheets, built with Entity Framework Core and SQL Server Express.

## Project Overview

This solution demonstrates a complete .NET implementation with a separation of concerns architecture:
- **PlatformDemo.Core** - .NET 8 Class Library containing data models, Entity Framework context, and business logic
- **PlatformDemo** - ASP.NET Core 8 Web App with Razor Pages UI

## Features

### Core Functionality
- **Service Plans Management** - Track client service plans with purchase dates
- **Timesheet Tracking** - Log work performed under each service plan (start/end times, descriptions)
- **Data Relationships** - One-to-many relationship between service plans and timesheets (0-5 sheets per plan)
- **Sample Data Seeding** - Automatic database population with 12 service plans on app startup

### User Interface
- Clean, responsive Razor Pages interface displaying all service plans in tabular format
- **Plan ID** - Unique identifier for each service plan
- **Purchase Date** - Date when the service plan was purchased
- **Timesheets Logged** - Count of associated timesheet entries
- **Status Badge** - Visual indicator showing plan status (Active/Pending)

## Project Structure

```
PlatformDemo.sln
├── PlatformDemo.Core/
│   ├── Models/
│   │   ├── ServicePlan.cs      # Service plan entity
│   │   └── Timesheet.cs        # Timesheet entry entity
│   ├── Service/
│   │   └── PlanService.cs      # Business logic for plan operations
│   ├── Interface/
│   │   └── IPlanService.cs     # Service contract
│   ├── Migrations/
│   │   └── *_InitialCreate.cs  # Database schema migration
│   └── PlatformDbContext.cs    # Entity Framework DbContext
│
└── PlatformDemo/
    ├── Pages/
    │   ├── Index.cshtml        # Main service plans display page
    │   ├── Index.cshtml.cs     # Page logic and data binding
    │   └── Shared/
    │       └── _Layout.cshtml  # Master page layout
    ├── Program.cs              # Application startup configuration
    └── Properties/
        └── launchSettings.json # Debug configuration
```

## Technology Stack

- **Framework**: ASP.NET Core 8 & .NET 8
- **Database**: SQL Server Express (MSI\SQLEXPRESS01)
- **ORM**: Entity Framework Core 9.0.6
- **Database Provider**: Microsoft.EntityFrameworkCore.SqlServer
- **UI**: Razor Pages with Bootstrap CSS framework

## Data Models

### ServicePlan
```csharp
public class ServicePlan
{
    public int Id { get; set; }                                    // Primary Key
    public DateTime PurchaseDate { get; set; }                    // Plan purchase date
    public ICollection<Timesheet> Timesheets { get; set; }        // Related timesheets
}
```

### Timesheet
```csharp
public class Timesheet
{
    public int Id { get; set; }                                    // Primary Key
    public int ServicePlanId { get; set; }                        // Foreign Key
    public DateTime StartTime { get; set; }                       // Work start time
    public DateTime EndTime { get; set; }                         // Work end time
    public string? Description { get; set; }                      // Work description
    public ServicePlan? ServicePlan { get; set; }                 // Navigation property
}
```

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server Express or LocalDB
- Visual Studio 2022 or Visual Studio Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/platform_demo_024.git
   cd PlatformDemo
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Update database** (applies migrations and seeds data)
   ```bash
   dotnet ef database update --startup-project PlatformDemo --project PlatformDemo.Core
   ```

4. **Run the application**
   ```bash
   dotnet run --project PlatformDemo
   ```
   The app will be available at `https://localhost:5001`

## Database Configuration

The application uses Entity Framework Core with SQL Server Express:

- **Server**: MSI\SQLEXPRESS01
- **Database**: PlatformDemoDB
- **Authentication**: Windows Authentication
- **SSL**: Trusted (self-signed certificate)

Connection string can be configured in `PlatformDbContext.cs`:
```csharp
options.UseSqlServer(@"Server=MSI\SQLEXPRESS01;Database=PlatformDemoDB;Trusted_Connection=true;Trust Server Certificate=true;");
```

## Database Seeding

The application automatically seeds the database on first run with:
- **12 Service Plans** with purchase dates distributed over ~120 days
- **0-5 Timesheets per plan** randomly generated
- Sample descriptions for each timesheet entry

Seeding occurs in `Program.cs` during application startup:
```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PlatformDbContext>();
    dbContext.Database.EnsureCreated();
    dbContext.SeedData();
}
```


## Enhanced Features

### Status Indicator
The application displays a **Status badge** for each service plan:
- **Active** (green) - Plans with timesheets logged
- **Pending** (gray) - Plans with no timesheets yet

This provides quick visual feedback on plan utilization and work progress.

### Design Philosophy

This implementation emphasizes:
1. **Maintainability** - Clear code organization and comprehensive documentation
2. **Scalability** - Async operations and efficient query patterns
3. **Professionalism** - Enterprise-level error handling and logging
4. **User Experience** - Clean, intuitive interface with visual status indicators

## Entity Relationships

```
┌─────────────────────┐              ┌──────────────────┐
│   ServicePlan       │              │   Timesheet      │
├─────────────────────┤              ├──────────────────┤
│ Id (PK)             │ 1 ────── ∞  │ Id (PK)          │
│ PurchaseDate        │              │ ServicePlanId(FK)│
│ Timesheets (Nav)    │              │ StartTime        │
│                     │              │ EndTime          │
│                     │              │ Description      │
│                     │              │ ServicePlan(Nav) │
└─────────────────────┘              └──────────────────┘
```

## Migration Information

Migrations are stored in `PlatformDemo.Core/Migrations/`:
- `20260122123215_InitialCreate.cs` - Creates ServicePlans and Timesheets tables with proper relationships

To add new migrations:
```bash
dotnet ef migrations add MigrationName --project PlatformDemo.Core
```

## Troubleshooting

### Database Connection Errors
- Ensure SQL Server Express is running
- Verify connection string in `PlatformDbContext.cs`
- Check Windows Authentication is enabled

### Migration Issues
```bash
# Remove last migration
dotnet ef migrations remove --project PlatformDemo.Core

# Reset database (WARNING: Deletes data)
dotnet ef database drop --project PlatformDemo.Core
dotnet ef database update --project PlatformDemo.Core
```

## Author

Created as a demonstration of .NET 8 full-stack development capabilities.

## License

This project is provided as-is for demonstration purposes.

---

