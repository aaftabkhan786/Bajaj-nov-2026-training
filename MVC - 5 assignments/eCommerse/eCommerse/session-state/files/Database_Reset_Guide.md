# Database Reset and Migration Guide

## Problem
The database already contains the 'Categories' table, but EF Core migrations are trying to create it again, causing a conflict.

## Solution: Reset Database and Apply Migrations Fresh

### Steps to Execute in Visual Studio Package Manager Console

**Prerequisites:**
- Ensure your connection string in `appsettings.json` is correct (should be fixed now)
- Open Package Manager Console in Visual Studio

**Step 1: Remove Existing Migrations**
```powershell
Remove-Migration -Force
Remove-Migration -Force
```
Run this command twice to remove both the "addFluentApi" and "InitialMigration" migrations.

**Step 2: Drop the Existing Database**
```powershell
Drop-Database -Confirm:$false
```
This will delete the eCommerceDb database completely.

**Step 3: Create Fresh Migrations**
```powershell
Add-Migration -Name InitialMigration
```
This creates a new migration based on your current DbContext.

**Step 4: Apply the Migration to Create Database**
```powershell
Update-Database
```
This creates a fresh database and applies the migration.

## Expected Output
After `Update-Database`, you should see:
```
Build started...
Build succeeded.
Applying migration '20261124XXXXXX_InitialMigration'.
Done. Successful!
```

## Verification
After completing these steps:
1. The database will be freshly created with all tables
2. The `__EFMigrationsHistory` table will track your migration
3. Your application should connect successfully without the "Categories already exists" error

## Alternative: If Drop-Database Doesn't Work
If you don't have permissions to drop the database, you can manually:
1. Connect to SQL Server Management Studio (or SQL Server Express)
2. Right-click on `eCommerceDb` and select "Delete"
3. Confirm the deletion
4. Then proceed with Steps 3-4 above

## Additional Notes
- The connection string in `appsettings.json` should now be:
  ```json
  "eCommConStr": "Server=(localdb)\\MSSQLLocalDB;Database=eCommerceDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  ```
- LocalDB will automatically recreate the database on the next connection if it doesn't exist
