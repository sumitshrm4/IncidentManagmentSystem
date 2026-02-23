# IncidentManagmentSystem

# Incident Management System

A minimal ASP.NET Core Web API for incident management. This README was generated from the project's `Program.cs` and `IncidentApi.csproj`. It includes quick setup, runtime and developer notes inferred from available files. For a more complete README I can scan the full repository and include controllers, models, sample requests, and screenshots — grant access or paste additional files.

## Key details (inferred)
- Target framework: .NET 10 (`net10.0`)
- Web API using minimal hosting model (`Program.cs`)
- Entity Framework Core with SQL Server (`Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`)
- Swagger / OpenAPI support via `Swashbuckle.AspNetCore`
- Azure Blob Storage client (`Azure.Storage.Blobs`)
- Azure Key Vault configuration provider (`Microsoft.Extensions.Configuration.AzureKeyVault`)
- Services registered:
  - `IncidentsDbContext` (EF Core DbContext)
  - `IBlobService` (registered as singleton)
  - `INotificationService` (registered as scoped)
- Swagger UI is configured to be served at the app root ("/") so it opens on app start.

## Prerequisites
- .NET 10 SDK (install from https://dotnet.microsoft.com)
- SQL Server accessible by the connection string in `appsettings.json`
- (Optional) Azure resources for Blob storage or Key Vault if you use those features

## Setup

1. Clone the repository (if not already):
