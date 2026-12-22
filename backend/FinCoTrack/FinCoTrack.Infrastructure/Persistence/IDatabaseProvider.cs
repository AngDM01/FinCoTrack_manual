using Microsoft.EntityFrameworkCore;

namespace FinCoTrack.Infrastructure.Persistence;

public interface IDatabaseProvider
{
    void Configure(DbContextOptionsBuilder options, string connectionString);
}
