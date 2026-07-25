using Application.Abstractions.Data;
using Domain.Customers;
using Domain.Todos;
using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests.Abstractions;

public sealed class TestDbContext(DbContextOptions<TestDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<TodoItem> TodoItems { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Person> Persons { get; set; }

    public DbSet<Company> Companies { get; set; }

    public DbSet<School> Schools { get; set; }

    public DbSet<Government> Governments { get; set; }
}
