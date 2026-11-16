# ⚙️ RMART WMS - Backend Web API

High-performance REST API powering the RMART Warehouse Management ecosystem, handling inventory transactions, barcode processing, and SAP HANA ERP synchronization.

## 🚀 Key Capabilities
- **SAP HANA Integration**: Real-time ODBC-driven database procedures and inventory queries.
- **Secure Authentication**: JWT Bearer token authentication with configurable expiration.
- **Logging & Diagnostics**: Structured daily rolling file and console logging via Serilog.
- **Barcode & Label Printing**: Direct PRN label spooling and dispatch validation.

## 🛠️ Tech Stack
- **Framework**: ASP.NET Core (.NET 8 Web API)
- **Database Access**: SAP HANA ODBC Driver & Dapper
- **Authentication**: JWT Bearer Tokens (Microsoft.AspNetCore.Authentication.JwtBearer)
- **API Documentation**: Swagger / OpenAPI (Swashbuckle)
- **Logging**: Serilog

## ⚙️ Quick Start
```bash
# 1. Restore dependencies
dotnet restore

# 2. Run API locally
dotnet run
```

## 🔗 Repository
- **GitHub**: [Techative-Solutions/RMART_WMS_API](https://github.com/Techative-Solutions/RMART_WMS_API.git)
