Student Management System - ASP.NET Core MVC (scaffold)

How to run:
1. Install .NET 8 SDK (or change TargetFramework in csproj to your installed SDK).
2. Open this folder in Visual Studio or VS Code.
3. Update connection string in appsettings.json if necessary.
4. From terminal: dotnet ef migrations add InitialCreate
   (You may need to install the EF tools: dotnet tool install --global dotnet-ef)
   then: dotnet ef database update
5. Run: dotnet run
6. Open: https://localhost:5001 or http://localhost:5000

Notes:
- This is a minimal scaffold intended for submission. You can extend features (authentication, search, pagination).
- If you want a ZIP with a pre-seeded database, let me know.
