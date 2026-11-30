# Practical 8 - Inventory Management Module

**Student:** Vansh Lalwani  
**Enrollment No.:** 92410103154  
**Subject:** 01CE1523 - .NET Technologies  
**Experiment 8:** Develop Inventory Management Module using ADO.NET & CRUD Operations.

## Technology
- ASP.NET Core MVC (.NET 8)
- ADO.NET with Microsoft.Data.SqlClient
- SQL Server / LocalDB
- Bootstrap 5.3

## Features
- Create, read, update and delete inventory products.
- Search by product name, category or supplier.
- Data Annotation validation for product fields.
- Stock-level indicators and stock-value summary.
- SQL scripts for database setup, sample records and CRUD/report queries.

## Run locally
1. Install the .NET 8 SDK and SQL Server LocalDB (or another SQL Server instance).
2. Run `1_Database/01_CreateDatabase.sql`, then `1_Database/02_CreateTables.sql` in SQL Server Management Studio.
3. Update `ConnectionStrings:DefaultConnection` in `appsettings.json` for your SQL Server instance.
4. From this project directory, run:
   ```bash
   dotnet restore
   dotnet run
   ```
5. Open the local URL printed by ASP.NET Core. Use **Add Product**, **Edit**, **Delete**, and search to exercise CRUD operations.

## Database notes
- `02_CreateTables.sql` drops and recreates `dbo.Products` before inserting sample records. Back up existing data before running it again.
- `03_TableQueries.sql` contains independent examples for insert, select, update, delete, low-stock reporting and category summaries.
- Replace placeholder database credentials with secure settings before running outside a local development environment.
