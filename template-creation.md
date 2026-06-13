The Most Popular Option: Clean.Architecture.Solution.Template

This is the template used by many developers. It is based on the well-known Jason Taylor architecture and is actively maintained

Step 1: Install the Template

dotnet new install Clean.Architecture.Solution.Template


Note: After installation, you will see Clean Architecture Solution (short name: ca-sln) appear in your list of available templates.


Step 2: Create Your Project
Run this command to create a Web API-only solution (no Angular/React frontend):

dotnet new ca-sln -cf None -o YourProjectName


This command creates a complete solution with these folders inside src/:

YourProjectName/
├── src/
│   ├── YourProjectName.Domain/        # Entities, Value Objects, Interfaces
│   ├── YourProjectName.Application/   # Use Cases, DTOs, Handlers, Validators
│   ├── YourProjectName.Infrastructure/# DbContext, Migrations, Services
│   └── YourProjectName.WebAPI/        # Controllers, Middleware, Program.cs
├── tests/
├── YourProjectName.sln
└── README.md

The key flag -cf (or --client-framework) determines whether a frontend is created:

-cf None = API only (the option you want)

-cf React = Adds a React SPA

-cf Angular = Adds an Angular SPA


Step 3: Run Your Project

cd src/YourProjectName.WebAPI
dotnet run