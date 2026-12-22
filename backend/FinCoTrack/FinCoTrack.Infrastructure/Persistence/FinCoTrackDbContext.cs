using FinCoTrack.Domain.Users;
using FinCoTrack.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinCoTrack.Infrastructure.Persistence;

/// <summary>
/// Represents the application's database through Entity Framework Core.
/// Identity tables and, when added, financial data share this context and database.
/// </summary>
public sealed class FinCoTrackDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    /// <summary>
    /// Receives database provider and connection options configured by the API at startup.
    /// </summary>
    public FinCoTrackDbContext(DbContextOptions<FinCoTrackDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Applies Identity's required table mappings, then provides the place to configure
    /// relationships and constraints for FinCoTrack's financial entities as they are added.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity configures its user, role, claims, login, and token tables here.
        base.OnModelCreating(builder);

        // Add configurations for FinancialPeriod, Category, and Expense here when those
        // Domain entities exist; keeping EF mappings here avoids persistence concerns in Domain.
    }
}
