using FinCoTrack.Api.Middleware;
using FinCoTrack.Application.Users.Registration.Abstractions;
using FinCoTrack.Application.Users.Registration.Services;
using FinCoTrack.Domain.Users;
using FinCoTrack.Infrastructure.Identity;
using FinCoTrack.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Swagger UI
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "FinCoTrack API",
        Version = "v1"
    });
});

// Database connection
var connectionName = builder.Environment.IsDevelopment()
    ? "FinCoTrack_Dev"
    : "FinCoTrack_Prod";

builder.Services.AddFinCoTrackPersistence(builder.Configuration, connectionName);

// Register ASP.NET Core Identity with the custom user and the EF Core store.
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<FinCoTrackDbContext>()
    .AddDefaultTokenProviders();

// Browser authentication uses an HttpOnly, HTTPS-only cookie by default.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// The browser obtains a request token and sends it in this header on state-changing requests.
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-Token";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddScoped<IUserRepository, IdentityUserRepository>();
builder.Services.AddScoped<IUserRegistrationService, UserRegistrationService>();
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
