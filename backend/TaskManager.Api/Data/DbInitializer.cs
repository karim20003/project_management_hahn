using TaskManager.Api.Models.Entities;

namespace TaskManager.Api.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        // Check if we already have a test user
        if (context.Users.Any(u => u.Email == "test@example.com"))
        {
            return;
        }

        // Create test user
        var testUser = new User
        {
            Email = "test@example.com",
            Password = BCrypt.Net.BCrypt.HashPassword("password123"),
            Username = "Test User",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(testUser);
        context.SaveChanges();

        Console.WriteLine("Test user created: test@example.com / password123");
    }
}