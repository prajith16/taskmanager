using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Services;
using TaskManager.Api.Models;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class McpController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<McpController> _logger;

    public McpController(ITaskService taskService, ILogger<McpController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// List all available MCP tools
    /// </summary>
    [HttpGet("tools")]
    public IActionResult ListTools()
    {
        var tools = new
        {
            tools = new object[]
            {
                new
                {
                    name = "get_all_tasks",
                    description = "Get all tasks from the task manager",
                    inputSchema = new
                    {
                        type = "object",
                        properties = new { }
                    }
                },
                new
                {
                    name = "get_incomplete_tasks",
                    description = "Get all incomplete tasks",
                    inputSchema = new
                    {
                        type = "object",
                        properties = new { }
                    }
                },
                new
                {
                    name = "get_completed_tasks",
                    description = "Get all completed tasks",
                    inputSchema = new
                    {
                        type = "object",
                        properties = new { }
                    }
                },
                new
                {
                    name = "complete_task",
                    description = "Mark a task as complete - sets IsComplete to true and updates CompletedDateTime",
                    inputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            taskId = new
                            {
                                type = "number",
                                description = "The ID of the task to complete"
                            }
                        },
                        required = new[] { "taskId" }
                    }
                },
                new
                {
                    name = "create_task",
                    description = "Create a new task",
                    inputSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            taskDescription = new
                            {
                                type = "string",
                                description = "The task description"
                            },
                            isActive = new
                            {
                                type = "boolean",
                                description = "Whether the task is active (default: true)"
                            }
                        },
                        required = new[] { "taskDescription" }
                    }
                }
            }
        };

        return Ok(tools);
    }

    /// <summary>
    /// Call an MCP tool with arguments
    /// </summary>
    [HttpPost("call-tool")]
    public async Task<IActionResult> CallTool([FromBody] McpCallToolRequest request)
    {
        try
        {
            _logger.LogInformation("Calling MCP tool: {ToolName}", request.Name);

            return request.Name switch
            {
                "get_all_tasks" => await GetAllTasksAsync(),
                "get_incomplete_tasks" => await GetIncompleteTasksAsync(),
                "get_completed_tasks" => await GetCompletedTasksAsync(),
                "complete_task" => await CompleteTaskAsync(request.Arguments),
                "create_task" => await CreateTaskAsync(request.Arguments),
                _ => BadRequest(new { error = $"Unknown tool: {request.Name}" })
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling MCP tool: {ToolName}", request.Name);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    private async Task<IActionResult> GetAllTasksAsync()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        var taskList = tasks.Select(t => new
        {
            taskId = t.TaskId,
            task = t.Task,
            isActive = t.IsActive,
            isComplete = t.IsComplete,
            completedDateTime = t.CompletedDateTime?.ToString("o")
        });

        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = System.Text.Json.JsonSerializer.Serialize(taskList)
                }
            }
        };

        return Ok(response);
    }

    private async Task<IActionResult> GetIncompleteTasksAsync()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        var incompleteTasks = tasks.Where(t => !t.IsComplete);
        var taskList = incompleteTasks.Select(t => new
        {
            taskId = t.TaskId,
            task = t.Task,
            isActive = t.IsActive
        });

        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = System.Text.Json.JsonSerializer.Serialize(taskList)
                }
            }
        };

        return Ok(response);
    }

    private async Task<IActionResult> GetCompletedTasksAsync()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        var completedTasks = tasks.Where(t => t.IsComplete);
        var taskList = completedTasks.Select(t => new
        {
            taskId = t.TaskId,
            task = t.Task,
            isActive = t.IsActive,
            completedDateTime = t.CompletedDateTime?.ToString("o")
        });

        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = System.Text.Json.JsonSerializer.Serialize(taskList)
                }
            }
        };

        return Ok(response);
    }

    private async Task<IActionResult> CompleteTaskAsync(Dictionary<string, object> arguments)
    {
        if (!arguments.TryGetValue("taskId", out var taskIdObj))
        {
            return BadRequest(new { error = "taskId is required" });
        }

        var taskId = Convert.ToInt32(taskIdObj);
        var completedTask = await _taskService.CompleteTaskAsync(taskId);

        if (completedTask == null)
        {
            return NotFound(new { error = $"Task with ID {taskId} not found" });
        }

        var result = $"Task {taskId} marked as complete. IsComplete: {completedTask.IsComplete}, CompletedDateTime: {completedTask.CompletedDateTime:o}";
        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = result
                }
            }
        };

        return Ok(response);
    }

    private async Task<IActionResult> CreateTaskAsync(Dictionary<string, object> arguments)
    {
        if (!arguments.TryGetValue("taskDescription", out var descriptionObj))
        {
            return BadRequest(new { error = "taskDescription is required" });
        }

        var description = descriptionObj.ToString() ?? string.Empty;
        var isActive = true;

        if (arguments.TryGetValue("isActive", out var isActiveObj))
        {
            isActive = Convert.ToBoolean(isActiveObj);
        }

        var newTask = new TaskItem
        {
            Task = description,
            IsActive = isActive,
            IsComplete = false,
            CompletedDateTime = null
        };

        var createdTask = await _taskService.CreateTaskAsync(newTask);

        var result = $"Task created successfully. ID: {createdTask.TaskId}, Task: {createdTask.Task}, IsActive: {createdTask.IsActive}";
        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = result
                }
            }
        };

        return Ok(response);
    }
}

/// <summary>
/// MCP Call Tool Request DTO
/// </summary>
public class McpCallToolRequest
{
    public string Name { get; set; } = string.Empty;
    public Dictionary<string, object> Arguments { get; set; } = new();
}
