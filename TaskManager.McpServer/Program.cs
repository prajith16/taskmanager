using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TaskManager.Api.Data;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

// Build the host with services
var builder = Host.CreateApplicationBuilder(args);

// Configure SQLite Database
var connectionString = args.Length > 0 ? args[0] : "Data Source=taskmanager.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Register repositories and services
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// Build the host
var host = builder.Build();

// Ensure database is created
using (var scope = host.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

// Create and run MCP server
var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Starting Task Manager MCP Server...");

var mcpServer = new McpStdioServer(host.Services, logger);
await mcpServer.RunAsync();

/// <summary>
/// MCP Server using stdio protocol for communication with MCP clients
/// </summary>
public class McpStdioServer
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;

    public McpStdioServer(IServiceProvider serviceProvider, ILogger logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("MCP Server ready - listening on stdio");

        // Read from stdin and write to stdout following MCP protocol
        using var reader = new StreamReader(Console.OpenStandardInput());
        using var writer = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };

        while (true)
        {
            try
            {
                var line = await reader.ReadLineAsync();
                if (line == null) break;

                _logger.LogDebug("Received: {Line}", line);

                // Parse and handle MCP request
                var response = await HandleMcpRequestAsync(line);

                await writer.WriteLineAsync(response);
                _logger.LogDebug("Sent: {Response}", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing MCP request");
                await writer.WriteLineAsync($"{{\"error\": \"{ex.Message}\"}}");
            }
        }
    }

    private async Task<string> HandleMcpRequestAsync(string request)
    {
        // Handle MCP protocol requests
        if (request.Contains("tools/list"))
        {
            return GetToolsList();
        }
        else if (request.Contains("complete_task"))
        {
            // Extract taskId from request
            var parts = request.Split(',');
            var taskId = 0;
            foreach (var part in parts)
            {
                if (part.Contains("taskId"))
                {
                    var idPart = part.Split(':')[1].Trim().TrimEnd('}', '"');
                    int.TryParse(idPart, out taskId);
                }
            }

            return await CompleteTaskAsync(taskId);
        }
        else if (request.Contains("get_all_tasks"))
        {
            return await GetAllTasksAsync();
        }
        else if (request.Contains("get_incomplete_tasks"))
        {
            return await GetIncompleteTasksAsync();
        }

        return "{\"result\": \"Unknown command\"}";
    }

    private string GetToolsList()
    {
        return @"{
  ""tools"": [
    {
      ""name"": ""get_all_tasks"",
      ""description"": ""Get all tasks from the task manager"",
      ""inputSchema"": {
        ""type"": ""object"",
        ""properties"": {}
      }
    },
    {
      ""name"": ""get_incomplete_tasks"",
      ""description"": ""Get all incomplete tasks"",
      ""inputSchema"": {
        ""type"": ""object"",
        ""properties"": {}
      }
    },
    {
      ""name"": ""get_completed_tasks"",
      ""description"": ""Get all completed tasks"",
      ""inputSchema"": {
        ""type"": ""object"",
        ""properties"": {}
      }
    },
    {
      ""name"": ""complete_task"",
      ""description"": ""Mark a task as complete - sets IsComplete to true and updates CompletedDateTime"",
      ""inputSchema"": {
        ""type"": ""object"",
        ""properties"": {
          ""taskId"": {
            ""type"": ""number"",
            ""description"": ""The ID of the task to complete""
          }
        },
        ""required"": [""taskId""]
      }
    },
    {
      ""name"": ""create_task"",
      ""description"": ""Create a new task"",
      ""inputSchema"": {
        ""type"": ""object"",
        ""properties"": {
          ""taskDescription"": {
            ""type"": ""string"",
            ""description"": ""The task description""
          },
          ""isActive"": {
            ""type"": ""boolean"",
            ""description"": ""Whether the task is active (default: true)""
          }
        },
        ""required"": [""taskDescription""]
      }
    }
  ]
}";
    }

    private async Task<string> GetAllTasksAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var tasks = await taskService.GetAllTasksAsync();

        var taskList = tasks.Select(t => new
        {
            taskId = t.TaskId,
            task = t.Task,
            isActive = t.IsActive,
            isComplete = t.IsComplete,
            completedDateTime = t.CompletedDateTime?.ToString("o")
        });

        return System.Text.Json.JsonSerializer.Serialize(new { content = new[] { new { type = "text", text = System.Text.Json.JsonSerializer.Serialize(taskList) } } });
    }

    private async Task<string> GetIncompleteTasksAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var tasks = await taskService.GetAllTasksAsync();
        var incompleteTasks = tasks.Where(t => !t.IsComplete);

        var taskList = incompleteTasks.Select(t => new
        {
            taskId = t.TaskId,
            task = t.Task,
            isActive = t.IsActive
        });

        return System.Text.Json.JsonSerializer.Serialize(new { content = new[] { new { type = "text", text = System.Text.Json.JsonSerializer.Serialize(taskList) } } });
    }

    private async Task<string> CompleteTaskAsync(int taskId)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

        var completedTask = await taskService.CompleteTaskAsync(taskId);

        if (completedTask == null)
        {
            return System.Text.Json.JsonSerializer.Serialize(new { error = $"Task with ID {taskId} not found" });
        }

        var result = $"Task {taskId} marked as complete. IsComplete: {completedTask.IsComplete}, CompletedDateTime: {completedTask.CompletedDateTime:o}";
        return System.Text.Json.JsonSerializer.Serialize(new { content = new[] { new { type = "text", text = result } } });
    }
}
