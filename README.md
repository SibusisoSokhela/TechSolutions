1. Project Overview
TechSolutions Secure Data Management System is a web-based application built using ASP.NET Core MVC and SQL Server Express.
The system allows users to securely manage customer information through a simple and intuitive user interface, supporting full CRUD (Create, Read, Update, Delete) operations.
The application was designed with a focus on security, clean architecture, and maintainability, following industry best practices.

2. Design Decisions
2.1 Technology Stack
ASP.NET Core MVC
Chosen for its clear separation of concerns (Model, View, Controller)
Widely used in enterprise environments
Supports built-in validation and security features
SQL Server Express
Free Microsoft-supported database
Fully satisfies the requirement to use SQL Server
Suitable for development and small-scale applications
Entity Framework Core
Provides secure, parameterized database access
Prevents SQL injection by default
Simplifies data access through strongly-typed models
JavaScript
Used for client-side validation
Enhances user experience with confirmation prompts and form checks

2.2 Database Design
The database consists of a primary Customers table designed to store customer information securely.
Key design choices:
Primary Key (CustomerId) for unique identification
Unique constraint on Email to prevent duplicate records
NOT NULL constraints to ensure data integrity
CreatedDate column for basic auditing
The schema is intentionally simple and extensible, allowing additional tables and relationships (e.g., Orders, Addresses) to be added in the future if required.

2.3 Application Architecture
Models represent database entities
Controllers handle business logic and HTTP requests
Views provide the user interface using Razor syntax
DbContext manages database connections and operations via dependency injection
This architecture ensures:
Clean separation of concerns
Testability
Maintainability

2.4 Security Considerations
Windows Authentication used for local SQL Server access
No credentials hard-coded in source code
Database connection strings stored in configuration files
Input validation implemented on both client-side (JavaScript) and server-side (Data Annotations)
Entity Framework Core used to prevent SQL injection attacks

3. Setup and Run Instructions
3.1 Prerequisites
Ensure the following are installed:
Visual Studio 2022
.NET 6 or .NET 7 SDK
SQL Server Express
SQL Server Management Studio (SSMS)

3.2 Database Setup
Open SQL Server Management Studio
Connect using Windows Authentication
Run the provided SQL script:
CreateDatabase.sql
This script will:
Create the TechSolutionsDB database
Create the Customers table

3.3 Application Setup
Open the solution in Visual Studio
Update the connection string in appsettings.json if required:
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=TechSolutionsDB;Trusted_Connection=True;TrustServerCertificate=True"
}
Restore NuGet packages
Build the solution
Run the application (F5)

3.4 Running the Application
Home Page:
https://localhost:<port>/
Customer Management:
https://localhost:<port>/Customers

4. Version Control (GitHub)
The project was developed using Git for version control
All changes were committed incrementally to track progress
The complete source code is available in the GitHub repository:
https://github.com/SibusisoSokhela/TechSolutions

5. Submission Contents
The submitted ZIP file contains:
✅ ASP.NET Core MVC source code
✅ SQL Server database scripts
✅ README documentation
✅ JavaScript and frontend assets

6. Conclusion
This solution demonstrates:
Proper database design
Secure data access
Clean MVC architecture
Use of JavaScript for client-side validation
Professional development practices
The application meets all the requirements outlined in the assignment.

