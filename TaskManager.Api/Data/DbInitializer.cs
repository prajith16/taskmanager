using TaskManager.Api.Models;

namespace TaskManager.Api.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        // Check if database already has data
        if (context.Tasks.Any())
        {
            return; // Database has been seeded
        }

        var tasks = new TaskItem[]
        {
            new TaskItem
            {
                Task = "Complete project documentation",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            },
            new TaskItem
            {
                Task = "Review pull requests",
                IsActive = true,
                IsComplete = true,
                CompletedDateTime = DateTime.UtcNow.AddDays(-2)
            },
            new TaskItem
            {
                Task = "Update API endpoints",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            },
            new TaskItem
            {
                Task = "Fix login bug",
                IsActive = true,
                IsComplete = true,
                CompletedDateTime = DateTime.UtcNow.AddDays(-1)
            },
            new TaskItem
            {
                Task = "Implement unit tests",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            },
            new TaskItem
            {
                Task = "Deploy to staging environment",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            },
            new TaskItem
            {
                Task = "Update database schema",
                IsActive = false,
                IsComplete = true,
                CompletedDateTime = DateTime.UtcNow.AddDays(-5)
            },
            new TaskItem
            {
                Task = "Prepare presentation slides",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            },
            new TaskItem
            {
                Task = "Code review session",
                IsActive = true,
                IsComplete = true,
                CompletedDateTime = DateTime.UtcNow.AddHours(-3)
            },
            new TaskItem
            {
                Task = "Optimize database queries",
                IsActive = true,
                IsComplete = false,
                CompletedDateTime = null
            }
        };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}
