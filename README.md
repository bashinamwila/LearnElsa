# Learn Elsa 3.0 + CSLA .NET 10.0 Integration

This repository provides a professional-grade Proof of Concept (POC) demonstrating how to integrate **Elsa Workflows 3.6.0** with the **CSLA .NET 10.0** business object framework. It specifically addresses real-world architectural challenges like **Automated Multitenancy**, **JWT-based Identity**, and **Persistence-Safe Workflow Joins**.

## 🚀 Key Architectural Features

### 1. Automated Multitenancy (DAL Resolution)
Most developers struggle with leaking Tenant IDs into their business logic. This project implements a **Zero-ID leakage** pattern:
- **Tenant Transparency**: Business objects like `WorkLocation` or `BankAccount` do not have a `TenantId` property. They focus purely on business rules.
- **DAL Internal Resolution**: The Data Access Layer (DAL) implementation injects an `ITenantResolver`. It automatically resolves the current `TenantId` from the security context during every `Insert`, `Update`, or `Fetch` operation.
- **EF Core Global Filters**: The `LearnElsaDbContext` uses EF Core Global Query Filters to ensure that data is strictly isolated between tenants at the database level, even when performing generic queries.

### 2. CSLA-Driven Elsa Multitenancy
Elsa 3's multitenancy is bridged with CSLA via a custom `ITenantResolver`:
- **Dynamic Activation**: The `LoginController` ensures that a tenant is automatically registered in Elsa's `ITenantStore` the moment a user signs up or logs in.
- **Unified Context**: Elsa's workflow instances and bookmarks are automatically scoped to the user's tenant, derived from the JWT `TenantId` claim.

### 3. JWT Security & Identity
- **Secured Endpoints**: The workflow controllers are protected by JWT authentication.
- **Mobile Security Pattern**: Following CSLA's `ProjectTracker` pattern, the user's `Principal` is serialized and propagated through the workflow context, allowing business logic to execute with full identity awareness.

### 4. Robust Join Patterns (Fork vs. Parallel)
A common pitfall in Elsa 3 is the `Fork` activity's `WaitAll` mode, which can fail to resume correctly in persistent environments (SQLite/PostgreSQL) due to `HashSet` deserialization issues. 
- **The Fix**: This project uses the **`Parallel`** activity, which utilizes a robust integer-based counter. This ensures the workflow correctly reaches the `Finished` state even after multiple suspension/resumption cycles (User Tasks).

## 🛠 Project Structure

- **LearnElsa.Api**: The ASP.NET Core host, JWT configuration, and secured controllers.
- **LearnElsa.BusinessLibrary**: CSLA .NET business objects (`User`, `WorkLocation`, `TenantInfo`).
- **LearnElsa.Workflows**: Elsa 3 workflow definitions and custom activities.
- **LearnElsa.DalSqlite**: EF Core implementation of the DAL with multitenant query filters.
- **ElsaLessons.Dal**: Clean DTOs and DAL interfaces.

## 🚦 Getting Started

1. **Build the solution**: `dotnet build`
2. **Run the API**: `dotnet run --project LearnElsa.Api`
3. **Authentication**: 
   - Login via `POST /api/login` with `admin1` / `password123` (Tenant: ORG-001).
   - Use the returned token in the `Authorization: Bearer` header for all other calls.
4. **Workflow Testing**:
   - Use the `LearnElsa.Api.http` file to test the full lifecycle: `Start` -> `Status` -> `Resume Tasks` -> `Complete Onboarding`.

## 📚 Resources
- [Elsa Workflows Documentation](https://elsaworkflows.io/docs)
- [CSLA .NET Documentation](https://cslanet.com/)

---
*Created as part of the "Elsa: Zero to Hero" series.*
