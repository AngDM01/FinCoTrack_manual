# Database Exception Handling Strategy

## Overview

This document explains how database connection exceptions are handled in the FinCoTrack API, specifically for `RetryLimitExceededException` and related PostgreSQL failures.

## Problem Statement

When the API encounters database connection failures (e.g., PostgreSQL unreachable), the unhandled exceptions crash the endpoint and return raw 500 errors to clients with no context.

**Example scenario:**
- User attempts registration
- PostgreSQL is unavailable or unreachable on `127.0.0.1:5432`
- Entity Framework retries 3 times (default `NpgsqlRetryingExecutionStrategy`)
- After final retry fails, `RetryLimitExceededException` is thrown
- API returns unhandled 500 error with stack trace instead of a user-friendly message

## Solution Components

### 1. Global Exception Handling Middleware

**File:** `FinCoTrack.Api/Middleware/ExceptionHandlingMiddleware.cs`

This middleware intercepts **all unhandled exceptions** and converts them to structured HTTP responses:

```csharp
public sealed class ExceptionHandlingMiddleware
{
		public async Task InvokeAsync(HttpContext context)
		{
				try
				{
						await _next(context);
				}
				catch (Exception exception)
				{
						await HandleExceptionAsync(context, exception);
				}
		}
}
```

**Handled exceptions:**
- `RetryLimitExceededException` → HTTP 503 Service Unavailable
- `NpgsqlException` → HTTP 503 Service Unavailable
- Database-related `InvalidOperationException` → HTTP 503
- `ArgumentException` → HTTP 400 Bad Request
- All others → HTTP 500 Internal Server Error

**Response format:**
```json
{
	"title": "Database Connection Error",
	"status": 503,
	"detail": "The database service is temporarily unavailable. Please try again later.",
	"instance": "/api/users/register"
}
```

### 2. Repository-Level Exception Handling

**File:** `FinCoTrack.Infrastructure/Identity/IdentityUserRepository.cs`

The repository catches database exceptions and **converts them to domain errors**:

```csharp
public async Task<IReadOnlyList<UserRepositoryError>> CreateAsync(UserRegistrationData user)
{
		try
		{
				var result = await _userManager.CreateAsync(identityUser, user.Password);
				// ... normal flow ...
		}
		catch (RetryLimitExceededException ex)
		{
				_logger.LogError(ex, "Database operation failed after retry limit exceeded");
				return [new UserRepositoryError(
						UserRepositoryErrorCode.Other, 
						"Database service temporarily unavailable")];
		}
		catch (NpgsqlException ex)
		{
				_logger.LogError(ex, "PostgreSQL connection error during user registration");
				return [new UserRepositoryError(
						UserRepositoryErrorCode.Other, 
						"Cannot connect to database")];
		}
		catch (Exception ex)
		{
				_logger.LogError(ex, "Unexpected error during user registration");
				return [new UserRepositoryError(
						UserRepositoryErrorCode.Other, 
						"An unexpected error occurred")];
		}
}
```

**Benefits:**
- Returns structured `UserRepositoryError` instead of throwing
- Application layer can handle errors uniformly
- Logging captures exception details for diagnostics
- Repository maintains single responsibility

### 3. Enhanced Error Data Model

**File:** `FinCoTrack.Application/Users/Registration/Contracts/UserRepositoryError.cs`

```csharp
public sealed record UserRepositoryError(
		UserRepositoryErrorCode Code, 
		string? Message = null);
```

The optional `Message` field allows repositories to provide context-specific diagnostics.

### 4. Middleware Registration

**File:** `FinCoTrack.Api/Program.cs`

```csharp
var app = builder.Build();

// Add exception handling as early as possible
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

**Order matters:**  
The middleware must be registered **before** routing/endpoint handlers so it can catch exceptions from all downstream middleware.

---

## Handling Flow

### Registration Endpoint Example

```
Client Request: POST /api/users/register
				↓
[ExceptionHandlingMiddleware] catches all exceptions
				↓
UsersController.Register()
				↓
UserRegistrationService.RegisterAsync()
				↓
IdentityUserRepository.CreateAsync()
				├─→ Calls _userManager.CreateAsync()
				│   └─→ Hits EF Core
				│       └─→ Connection to PostgreSQL fails
				│           └─→ Retry 3 times
				│               └─→ Throws RetryLimitExceededException
				│
				├─ CAUGHT by try-catch in repository
				│
				├─→ Logs error details
				│
				└─→ Returns UserRepositoryError[]
						{
							Code: UserRepositoryErrorCode.Other,
							Message: "Database service temporarily unavailable"
						}
						↓
Application service checks error count
						↓
				(errors.Count > 0)
						↓
Returns RegistrationOutcome.Failure()
						↓
Controller gets failure result
						↓
Returns HTTP 400 with validation errors
						↓
Client receives clear error message
```

---

## Troubleshooting

### "Database service temporarily unavailable" on every request

**Likely causes:**
1. PostgreSQL is not running
2. PostgreSQL is not listening on the configured host:port
3. Firewall is blocking the connection
4. Connection string is incorrect

**To diagnose:**
```bash
# Check if PostgreSQL is running and listening
netstat -an | findstr 5432

# Test connection manually
psql -h 127.0.0.1 -U postgres

# Check API logs for detailed exception messages
# See: Logger output in middleware and repository
```

### Why not let EF Core retry indefinitely?

By default, `NpgsqlRetryingExecutionStrategy` retries 3 times with ~100ms delays between attempts. This balances:
- **Tolerance** for brief connectivity hiccups
- **Responsiveness** to users (1-2 second max wait)
- **Resource efficiency** (don't waste connections retrying failed databases)

For production, you can customize retry behavior in `PersistenceServiceCollectionExtensions`:

```csharp
optionsBuilder
		.UseNpgsql(connectionString, 
				npgsqlOptions => npgsqlOptions
						.ExecutionStrategy(d => new NpgsqlRetryingExecutionStrategy(
								maxRetryCount: 5,  // Increase if needed
								maxRetryDelaySeconds: 30)));
```

### Why return errors instead of throwing from the repository?

**Benefits of this pattern:**

1. **Separation of Concerns**
	 - Repository handles data access errors
	 - Application service handles business logic errors
	 - API controller handles presentation errors

2. **Uniform Error Handling**
	 - All repository methods return `IReadOnlyList<UserRepositoryError>`
	 - Application layer expects this contract
	 - No surprise exceptions propagating

3. **Testability**
	 - Mock repository returns errors
	 - Easy to test application service error handling
	 - No need to mock framework exceptions

4. **Graceful Degradation**
	 - Repository catches internal exceptions
	 - Returns domain-level error codes
	 - API can respond with meaningful HTTP status codes

---

## Best Practices

1. **Log early and often**
	 - Middleware logs all exceptions
	 - Repository logs before returning errors
	 - Frontend should log 503 responses

2. **Don't expose internals**
	 - Return generic "service unavailable" to clients
	 - Log detailed exception info server-side only
	 - Never send stack traces in HTTP responses

3. **Monitor and alert**
	 - Track 503 response rates
	 - Set up alerts for database connection failures
	 - Review logs regularly for patterns

4. **Test failure scenarios**
	 - Test with PostgreSQL down
	 - Test with network delay/timeout
	 - Test with invalid connection string

5. **Configure appropriate timeouts**
	 - Command timeout (EF Core)
	 - Connection timeout (Npgsql)
	 - Request timeout (middleware if added)

---

## Related Files

- Middleware: [`FinCoTrack.Api/Middleware/ExceptionHandlingMiddleware.cs`](FinCoTrack.Api/Middleware/ExceptionHandlingMiddleware.cs)
- Repository: [`FinCoTrack.Infrastructure/Identity/IdentityUserRepository.cs`](FinCoTrack.Infrastructure/Identity/IdentityUserRepository.cs)
- Error model: [`FinCoTrack.Application/Users/Registration/Contracts/UserRepositoryError.cs`](../FinCoTrack.Application/Users/Registration/Contracts/UserRepositoryError.cs)
- API config: [`FinCoTrack.Api/Program.cs`](FinCoTrack.Api/Program.cs)
