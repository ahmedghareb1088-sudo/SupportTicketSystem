// ============================================================
// Program.cs
// API startup configuration:
// 1. Register services
// 2. Configure authentication/security
// 3. Build middleware pipeline
// 4. Map endpoints
// 5. Run application
// ============================================================

using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

using Microsoft.IdentityModel.Tokens;

using System.Threading.RateLimiting;

using SupportTicket.Application;
using SupportTicket.Application.Abstractions.Notifications;

using SupportTicket.Infrastructure;
using SupportTicket.Infrastructure.Identity;
using SupportTicket.Infrastructure.Persistence;

using SupportTicket.API.Extensions;
using SupportTicket.API.Hubs;
using SupportTicket.API.Middleware;
using SupportTicket.API.Notifications;


// ============================================================
// 1. CREATE APPLICATION BUILDER
// ============================================================

// builder = configure the application before it runs
var builder = WebApplication.CreateBuilder(args);


// ============================================================
// 2. REGISTER APPLICATION + INFRASTRUCTURE
// ============================================================

// Register Application layer dependencies
builder.Services.AddApplication();

// Register Infrastructure dependencies
// Database, repositories, identity, JWT services, etc.
builder.Services.AddInfrastructure(
	builder.Configuration);

// Map notification interface to SignalR implementation
builder.Services.AddScoped<
	ITicketNotificationService,
	SignalRTicketNotificationService>();


// ============================================================
// 3. LOAD + VALIDATE JWT CONFIGURATION
// ============================================================

// Read JWT section from appsettings.json
var jwtOptions = builder.Configuration
	.GetSection(JwtOptions.SectionName)
	.Get<JwtOptions>()
	?? throw new InvalidOperationException(
		"JWT configuration is missing.");


// JWT Issuer = who created the token
if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
{
	throw new InvalidOperationException(
		"JWT Issuer is missing.");
}


// JWT Audience = who the token is intended for
if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
{
	throw new InvalidOperationException(
		"JWT Audience is missing.");
}


// Secret key must exist and be strong enough
if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) ||
	jwtOptions.SecretKey.Length < 32)
{
	throw new InvalidOperationException(
		"JWT SecretKey must be at least 32 characters.");
}


// Access token must have a valid lifetime
if (jwtOptions.AccessTokenExpirationMinutes <= 0)
{
	throw new InvalidOperationException(
		"JWT AccessTokenExpirationMinutes must be greater than zero.");
}


// Refresh token must have a valid lifetime
if (jwtOptions.RefreshTokenExpirationDays <= 0)
{
	throw new InvalidOperationException(
		"JWT RefreshTokenExpirationDays must be greater than zero.");
}


// ============================================================
// 4. CONFIGURE JWT AUTHENTICATION
// ============================================================

// Authentication = "Who are you?"
builder.Services
	.AddAuthentication(
		JwtBearerDefaults.AuthenticationScheme)

	.AddJwtBearer(options =>
	{
		// Rules used to decide whether the JWT is valid
		options.TokenValidationParameters =
			new TokenValidationParameters
			{
				// Validate who issued the token
				ValidateIssuer = true,
				ValidIssuer = jwtOptions.Issuer,

				// Validate who the token is intended for
				ValidateAudience = true,
				ValidAudience = jwtOptions.Audience,

				// Validate JWT signature
				ValidateIssuerSigningKey = true,

				IssuerSigningKey =
					new SymmetricSecurityKey(
						Encoding.UTF8.GetBytes(
							jwtOptions.SecretKey)),

				// Reject expired tokens
				ValidateLifetime = true,

				// Allow small server clock differences
				ClockSkew = TimeSpan.FromMinutes(1)
			};


		// SignalR can send JWT using:
		// /hubs/tickets?access_token=JWT
		options.Events = new JwtBearerEvents
		{
			OnMessageReceived = context =>
			{
				// Get token from query string
				var accessToken =
					context.Request.Query["access_token"];

				// Get current request path
				var path =
					context.HttpContext.Request.Path;


				// Only accept query-string JWT for SignalR Hub
				if (!string.IsNullOrEmpty(accessToken) &&
					path.StartsWithSegments("/hubs/tickets"))
				{
					context.Token = accessToken;
				}

				return Task.CompletedTask;
			}
		};
	});


// ============================================================
// 5. CONFIGURE CORS
// ============================================================

// CORS = which frontend applications can call the API
builder.Services.AddCors(options =>
{
	options.AddPolicy("ApiCors", policy =>
	{
		if (builder.Environment.IsDevelopment())
		{
			// Allow common local frontend applications
			policy
				.WithOrigins(
					"http://localhost:4200",
					"https://localhost:4200",
					"http://localhost:3000",
					"https://localhost:3000",
					"http://localhost:5173",
					"https://localhost:5173")
				.AllowAnyHeader()
				.AllowAnyMethod()
				.AllowCredentials();
		}
		else
		{
			// Production origins come from configuration
			var allowedOrigins =
				builder.Configuration
					.GetSection("Cors:AllowedOrigins")
					.Get<string[]>() ?? [];

			policy
				.WithOrigins(allowedOrigins)
				.AllowAnyHeader()
				.AllowAnyMethod()
				.AllowCredentials();
		}
	});
});


// ============================================================
// 6. CONFIGURE AUTHORIZATION
// ============================================================

// Authorization = "What are you allowed to do?"
builder.Services.AddAuthorization(options =>
{
	// Only Administrators
	options.AddPolicy("AdminOnly", policy =>
	{
		policy.RequireRole("Administrator");
	});


	// Only Support Agents
	options.AddPolicy("AgentOnly", policy =>
	{
		policy.RequireRole("SupportAgent");
	});


	// Administrator OR Support Agent
	options.AddPolicy("AdminOrAgent", policy =>
	{
		policy.RequireRole(
			"Administrator",
			"SupportAgent");
	});


	// Any logged-in user
	options.AddPolicy("AuthenticatedUser", policy =>
	{
		policy.RequireAuthenticatedUser();
	});
});


// ============================================================
// 7. CONFIGURE RATE LIMITING
// ============================================================

// Protect the API from excessive requests
builder.Services.AddRateLimiter(options =>
{
	// Rejected requests return HTTP 429
	options.RejectionStatusCode =
		StatusCodes.Status429TooManyRequests;


	// Standard response when rate limit is exceeded
	options.OnRejected = async (
		context,
		cancellationToken) =>
	{
		context.HttpContext.Response.StatusCode =
			StatusCodes.Status429TooManyRequests;

		context.HttpContext.Response.ContentType =
			"application/problem+json";

		// Tell client to retry after 60 seconds
		context.HttpContext.Response.Headers.RetryAfter =
			"60";

		await context.HttpContext.Response.WriteAsJsonAsync(
			new
			{
				type =
					"https://tools.ietf.org/html/rfc9110#section-15.5.19",

				title =
					"Too Many Requests",

				status =
					StatusCodes.Status429TooManyRequests,

				detail =
					"Too many requests. Please try again later.",

				instance =
					context.HttpContext.Request.Path,

				traceId =
					context.HttpContext.TraceIdentifier
			},
			cancellationToken);
	};


	// --------------------------------------------------------
	// General API rate limit
	// --------------------------------------------------------

	options.AddPolicy(
		"General",
		context =>
		{
			// Authenticated users → limit by username
			// Anonymous users → limit by IP
			var partitionKey =
				context.User.Identity?.IsAuthenticated == true
					? context.User.Identity.Name
						?? "authenticated-user"

					: context.Connection.RemoteIpAddress?.ToString()
						?? "unknown-client";


			return RateLimitPartition.GetFixedWindowLimiter(
				partitionKey,
				_ => new FixedWindowRateLimiterOptions
				{
					// 100 requests per minute
					PermitLimit = 100,

					Window = TimeSpan.FromMinutes(1),

					// Don't queue requests
					QueueLimit = 0
				});
		});


	// --------------------------------------------------------
	// Authentication rate limit
	// --------------------------------------------------------

	options.AddPolicy(
		"Auth",
		context =>
		{
			// Authentication endpoints are limited by IP
			var partitionKey =
				context.Connection.RemoteIpAddress?.ToString()
				?? "unknown-client";


			return RateLimitPartition.GetFixedWindowLimiter(
				partitionKey,
				_ => new FixedWindowRateLimiterOptions
				{
					// Only 5 requests per minute
					// Helps against brute-force attacks
					PermitLimit = 5,

					Window = TimeSpan.FromMinutes(1),

					QueueLimit = 0
				});
		});
});


// ============================================================
// 8. CONFIGURE PROBLEM DETAILS
// ============================================================

// Standardize API error responses
builder.Services.AddProblemDetails(options =>
{
	options.CustomizeProblemDetails = context =>
	{
		// Add requested endpoint to error response
		context.ProblemDetails.Instance =
			context.HttpContext.Request.Path;


		// Add trace ID for debugging/log correlation
		context.ProblemDetails.Extensions["traceId"] =
			context.HttpContext.TraceIdentifier;
	};
});


// ============================================================
// 9. REGISTER SIGNALR
// ============================================================

// Register SignalR services
builder.Services.AddSignalR();


// ============================================================
// 10. REGISTER CONTROLLERS + VALIDATION
// ============================================================

builder.Services.AddControllers(options =>
{
	// Don't automatically treat every non-nullable
	// reference type as [Required]
	options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes =
		true;
})

.ConfigureApiBehaviorOptions(options =>
{
	// Customize invalid model validation response
	options.InvalidModelStateResponseFactory =
		context =>
		{
			var problemDetails =
				new ValidationProblemDetails(
					context.ModelState)
				{
					Status =
						StatusCodes.Status400BadRequest,

					Title =
						"Validation Failed",

					Type =
						"https://tools.ietf.org/html/rfc9110#section-15.5.1",

					Instance =
						context.HttpContext.Request.Path
				};


			// Add trace ID for debugging
			problemDetails.Extensions["traceId"] =
				context.HttpContext.TraceIdentifier;


			return new BadRequestObjectResult(
				problemDetails)
			{
				ContentTypes =
				{
					"application/problem+json"
				}
			};
		};
});


// ============================================================
// 11. CONFIGURE OPENAPI / SWAGGER
// ============================================================

// Generate API documentation
builder.Services.AddOpenApi(options =>
{
	// Add JWT authentication information to OpenAPI
	options.AddDocumentTransformer<
		JwtBearerOpenApiTransformer>();
});


// ============================================================
// 12. BUILD APPLICATION
// ============================================================

// builder = configuration
// app     = actual running web application
var app = builder.Build();


// ============================================================
// 13. HTTP REQUEST PIPELINE
// ============================================================

// Catch unexpected exceptions
app.UseMiddleware<ExceptionHandlingMiddleware>();


// Handle status-code responses
app.UseStatusCodePages();


// Initialize database when application starts
await app.Services.InitializeDatabaseAsync();


// ============================================================
// 14. DEVELOPMENT SWAGGER
// ============================================================

if (app.Environment.IsDevelopment())
{
	// Expose OpenAPI document
	app.MapOpenApi();


	// Swagger UI
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint(
			"/openapi/v1.json",
			"SupportTicketSystem API v1");

		// Swagger UI:
		// /swagger
		options.RoutePrefix = "swagger";
	});
}


// ============================================================
// 15. MIDDLEWARE ORDER
// ============================================================

// Redirect HTTP → HTTPS
app.UseHttpsRedirection();

// Apply CORS policy
app.UseCors("ApiCors");

// Apply rate limiting
app.UseRateLimiter();

// Identify the user from JWT
// Authentication = "Who are you?"
app.UseAuthentication();

// Check roles/policies
// Authorization = "Are you allowed?"
app.UseAuthorization();


// ============================================================
// 16. MAP ENDPOINTS
// ============================================================

// REST API endpoints
app.MapControllers();

// Real-time SignalR endpoint
app.MapHub<TicketHub>("/hubs/tickets");


// ============================================================
// 17. START APPLICATION
// ============================================================

app.Run();


// Used mainly for integration testing
public partial class Program
{
}