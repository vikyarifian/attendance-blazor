# attendance-blazor

Internal web application for staff attendance tracking and overtime management.
This project replaces physical sign-in sheets (absensi) with a digitized self-service portal for staff, supervisors, and HR.

![Dashboard Placeholder](docs/screenshots/dashboard.png)

## Features
- Staff daily check-in and check-out status recording
- Submission form for `lembur` (overtime) hours and notes
- Manager approval portal for pending attendance corrections
- Monthly `absensi` summary report generation for HR payroll processing

## Tech Stack
- .NET 10 / C# 14
- ASP.NET Core Blazor Server
- PostgreSQL 18

## Setup and Local Development

### Prerequisites
- .NET 10 SDK
- PostgreSQL 18 instance running locally or on network

### Configuration
Update `appsettings.json` or set standard environment variables:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=attendance_db;Username=postgres;Password=yourpassword"
  }
}
```

### Running the Application
```bash
dotnet restore
dotnet run --project src/AttendanceBlazor
```
Navigate to `http://localhost:5000` or `https://localhost:5001` in your browser.

## Deployment
Deployed as a containerized ASP.NET Core Blazor Server application on our internal Linux virtual machine, connected to the enterprise PostgreSQL 18 cluster with automated daily backup scripts.