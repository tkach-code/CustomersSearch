using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class ReplicaDbContext(DbContextOptions<ReplicaDbContext> options) : DbContext(options);
