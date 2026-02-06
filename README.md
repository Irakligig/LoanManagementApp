# LoanManagementApp

A simple **Loan Management System** built with **ASP.NET Core Web API**
as a learning and portfolio project. The application models basic loan
processing workflows such as creating applications, viewing them, and
updating their status.

------------------------------------------------------------------------

## 🎯 Purpose

This project was built to:

-   Practice building REST APIs with **ASP.NET Core**
-   Learn structured backend architecture in .NET\
-   Work with real-world style domain concepts (clients, loans,
    statuses)
-   Prepare for more advanced .NET backend projects

> This is an educational project, not a production banking system.

------------------------------------------------------------------------

## ✅ Core Features

-   Create loan applications\
-   Retrieve all loan applications\
-   Retrieve a single loan by ID\
-   Update loan status (Pending → Approved / Rejected)\
-   Basic client and loan data modeling

------------------------------------------------------------------------

## 🛠️ Tech Stack

-   **Backend:** ASP.NET Core Web API\
-   **Language:** C#\
-   **Database:** SQL Server (or LocalDB)\
-   **Data Access:** Dapper (planned / intended)\
-   **Architecture:** Layered (Controllers + Services)

------------------------------------------------------------------------

## 📁 Project Structure (High-Level)

    LoanManagementApp/
    │
    ├── Controllers/
    │   └── LoanController.cs
    │
    ├── Models/
    │   ├── Client.cs
    │   └── LoanApplication.cs
    │
    ├── Services/
    │   └── LoanService.cs
    │
    ├── appsettings.json
    ├── Program.cs
    └── LoanManagementApp.sln

*(Adjust names if your actual folders differ.)*

------------------------------------------------------------------------

## ▶️ How to Run Locally

### Prerequisites

-   .NET SDK installed\
-   SQL Server or LocalDB installed\
-   Visual Studio or VS Code

### Steps

1.  Clone the repository:

``` bash
git clone https://github.com/Irakligig/LoanManagementApp.git
cd LoanManagementApp
```

2.  Restore dependencies:

``` bash
dotnet restore
```

3.  (Optional) Configure your connection string in `appsettings.json`.

4.  Run the project:

``` bash
dotnet run
```

The API should be available at:

    https://localhost:5001

If Swagger is enabled:

    https://localhost:5001/swagger

------------------------------------------------------------------------

## 📡 Example API Endpoints

  Method   Endpoint            Description
  -------- ------------------- --------------------
  GET      `/api/loans`        Get all loans
  GET      `/api/loans/{id}`   Get loan by ID
  POST     `/api/loans`        Create a loan
  PUT      `/api/loans/{id}`   Update loan status
  DELETE   `/api/loans/{id}`   Delete a loan

*(Update routes if your actual API differs.)*

------------------------------------------------------------------------

## 📚 What I Learned

Working on this project helped me practice:

-   REST API design\
-   ASP.NET Core project structure\
-   Layered architecture\
-   Working with `.sln` and multi-file projects\
-   Preparing backend code for future scaling

------------------------------------------------------------------------

## 🚧 Future Improvements

-   Add real database persistence\
-   Implement authentication\
-   Improve validation and error handling\
-   Add logging\
-   Connect a frontend (MVC or React)\
-   Fully implement Repository Pattern with Dapper

------------------------------------------------------------------------

## ✍️ Author

**Irakli Giguashvili**\
GitHub: https://github.com/Irakligig
