# Smart Attendance Tracker
### ASP.NET Core Razor Pages — C# Web Application

## How to Run Locally

### Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed on your PC

### Steps

1. **Open a terminal / command prompt**

2. **Navigate to the project folder:**
   ```
   cd SmartAttendanceTracker
   ```

3. **Run the project:**
   ```
   dotnet run
   ```

4. **Open your browser and go to:**
   ```
   https://localhost:5001
   ```
   or
   ```
   http://localhost:5000
   ```

---

## Project Structure

```
SmartAttendanceTracker/
├── SmartAttendanceTracker.csproj   ← Project file
├── Program.cs                       ← App startup
├── Models/
│   └── Student.cs                   ← Student class (Id, Name, IsPresent)
├── Pages/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Shared/
│   │   └── _Layout.cshtml           ← Shared HTML layout
│   ├── Index.cshtml                 ← Main UI page
│   └── Index.cshtml.cs              ← C# logic (PageModel)
└── wwwroot/
    └── css/
        └── site.css                 ← Styles
```

## Features
- Add students by name (duplicates allowed, unique IDs auto-generated)
- Mark each student as Present or Absent
- Live attendance summary (Total, Present, Absent)
- Validation: empty names are rejected with an error message
- In-memory storage using a static List<Student>
