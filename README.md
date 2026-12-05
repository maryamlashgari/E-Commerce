# E-Commerce Solution

A .NET-based e-commerce solution built with a layered architecture, focusing on maintainability, separation of concerns, and modern backend development practices.

## Rira Technical Assignment – Person Management API

This project includes the implementation of the Person CRUD operations using **gRPC and Protocol Buffers instead of REST**, as requested in the Rira technical assignment.

The implementation is added to the existing E-Commerce solution using its architectural structure.

### 1. Technologies Used

- C#
- .NET 10
- ASP.NET Core gRPC
- Protocol Buffers
- Entity Framework Core
- SQL Server
- Clean Architecture principles
- Postman for gRPC testing

### 2. Project Architecture

The implementation follows a layered architecture with clear separation of responsibilities.

| Layer | Responsibility |
|---|---|
| Domain | Contains the Person entity, domain validation, and business rules. |
| Application | Contains use cases, request/response models, handlers, and application exceptions. |
| Infrastructure | Handles database access, Entity Framework Core configurations, repositories, and queries. |
| ECommerce.Grpc | Provides the gRPC endpoints, Protocol Buffer contracts, and exception handling interceptor. |

The gRPC layer acts as an adapter between external clients and the Application layer. It maps incoming Protocol Buffer messages to Application request models and maps application results back to gRPC responses.

The Application layer does not depend on generated gRPC classes.

### 3. Person CRUD Operations

The Person model contains the following properties:

- Id
- FirstName
- LastName
- NationalCode
- BirthDate

The following operations are implemented:

| Operation | Description |
|---|---|
| CreatePerson | Creates a new person. |
| GetPersonById | Retrieves a person by ID. |
| GetAllPersons | Retrieves all persons. |
| UpdatePerson | Updates an existing person. |
| DeletePerson | Deletes a person. |

### 4. gRPC and Protocol Buffers

The service contract is defined in `Protos/person.proto`.

Protocol Buffers are used to define the service methods and request/response messages.

The gRPC service is implemented by inheriting from the generated `PersonService.PersonServiceBase` class.

The implementation uses unary RPC methods for the CRUD operations.

### 5. Design Decisions

**Domain Validation**

Business rules and entity invariants are enforced inside the Domain layer. For example, NationalCode validation is performed by the Person entity.

**Read and Write Separation**

The implementation separates entity-based operations from read operations:

- `PersonRepository` is used for operations that require loading and modifying domain entities.
- `PersonQueries` is used for read operations and returns read models.

Read queries use `AsNoTracking()` where entity tracking is unnecessary.

**NationalCode Uniqueness**

NationalCode uniqueness is enforced at the database level using a unique index. An application-level check is also performed to provide a meaningful error when a duplicate NationalCode is submitted.

**Date Handling**

BirthDate is represented as `DateOnly?` inside the application and domain layers.

At the gRPC boundary, dates are transferred as strings using the `yyyy-MM-dd` format.

### 6. Error Handling

A global gRPC interceptor is used to handle exceptions centrally.

The interceptor maps application exceptions to appropriate gRPC status codes:

| Exception | gRPC Status Code |
|---|---|
| NotFoundException | NotFound |
| BadRequestException | InvalidArgument |
| DuplicateNationalCodeException | AlreadyExists |
| Unexpected exceptions | Internal |

Unexpected exceptions are logged on the server side. Internal exception details are not exposed to the client.

This approach keeps exception handling separate from individual service methods.

### 7. Testing

The gRPC endpoints were manually tested using Postman.

The tests cover:

- Successful CRUD operations.
- Retrieving existing and non-existing persons.
- NationalCode validation.
- Duplicate NationalCode handling.
- Invalid date format handling.
- Exception handling and gRPC status codes.

Database changes were also verified using SQL Server.

### 8. Configuration and Running the Project

**Prerequisites**

- .NET 10 SDK
- SQL Server
- Postman (for gRPC testing)

**Configure the database connection**

The database connection string is stored using .NET User Secrets and is not committed to the repository.

From the solution root, initialize User Secrets for the gRPC project:

```bash
dotnet user-secrets init --project ./ECommerce.Grpc/ECommerce.Grpc.csproj
```

Set your own SQL Server connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING" --project ./ECommerce.Grpc/ECommerce.Grpc.csproj
```

Replace `YOUR_CONNECTION_STRING` with your local SQL Server connection string.

**Run the gRPC project**

```bash
dotnet run --project ./ECommerce.Grpc/ECommerce.Grpc.csproj
```

Import `ECommerce.Grpc/Protos/person.proto` into Postman, connect to the running gRPC endpoint, and invoke the available service methods.

### 9. Resources

- [gRPC Documentation](https://grpc.io/docs/)
- [Protocol Buffers Documentation](https://protobuf.dev/)
- [ASP.NET Core gRPC Services](https://learn.microsoft.com/en-us/aspnet/core/grpc/aspnetcore)
- [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets)

---

**Note:** This implementation was developed as part of the Rira technical assignment and is integrated into the existing E-Commerce solution.