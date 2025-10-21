using System.ComponentModel;
using Microsoft.SemanticKernel;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

/// <summary>
/// Plugin for task management operations that can be called by AI
/// </summary>
public class TaskPlugin
{
    private readonly IServiceProvider _serviceProvider;

    public TaskPlugin(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [KernelFunction, Description("Get all tasks from the task manager")]
    public async Task<string> GetAllTasks()
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var tasks = await taskService.GetAllTasksAsync();
        var taskList = tasks.Select(t => $"TaskId: {t.TaskId}, Task: {t.Task}, IsActive: {t.IsActive}, IsComplete: {t.IsComplete}, CompletedDateTime: {t.CompletedDateTime}");
        return string.Join("\n", taskList);
    }

    [KernelFunction, Description("Get a specific task by its ID")]
    public async Task<string> GetTaskById(
        [Description("The ID of the task to retrieve")] int taskId)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var task = await taskService.GetTaskByIdAsync(taskId);
        if (task == null)
        {
            return $"Task with ID {taskId} not found.";
        }
        return $"TaskId: {task.TaskId}, Task: {task.Task}, IsActive: {task.IsActive}, IsComplete: {task.IsComplete}, CompletedDateTime: {task.CompletedDateTime}";
    }

    [KernelFunction, Description("Create a new task")]
    public async Task<string> CreateTask(
        [Description("The task description")] string taskDescription,
        [Description("Whether the task is active (default: true)")] bool isActive = true)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

        var newTask = new TaskItem
        {
            Task = taskDescription,
            IsActive = isActive,
            IsComplete = false
        };

        var createdTask = await taskService.CreateTaskAsync(newTask);
        return $"Task created successfully with ID: {createdTask.TaskId}";
    }

    [KernelFunction, Description("Update an existing task")]
    public async Task<string> UpdateTask(
        [Description("The ID of the task to update")] int taskId,
        [Description("The new task description")] string taskDescription,
        [Description("Whether the task is active")] bool isActive,
        [Description("Whether the task is complete")] bool isComplete)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();

        var task = new TaskItem
        {
            TaskId = taskId,
            Task = taskDescription,
            IsActive = isActive,
            IsComplete = isComplete,
            CompletedDateTime = isComplete ? DateTime.UtcNow : null
        };

        var updatedTask = await taskService.UpdateTaskAsync(taskId, task);
        if (updatedTask == null)
        {
            return $"Task with ID {taskId} not found.";
        }
        return $"Task {taskId} updated successfully.";
    }

    [KernelFunction, Description("Delete a task by its ID")]
    public async Task<string> DeleteTask(
        [Description("The ID of the task to delete")] int taskId)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var result = await taskService.DeleteTaskAsync(taskId);
        return result ? $"Task {taskId} deleted successfully." : $"Task with ID {taskId} not found.";
    }

    [KernelFunction, Description("Mark a task as complete")]
    public async Task<string> CompleteTask(
        [Description("The ID of the task to complete")] int taskId)
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var completedTask = await taskService.CompleteTaskAsync(taskId);
        if (completedTask == null)
        {
            return $"Task with ID {taskId} not found.";
        }
        return $"Task {taskId} marked as complete at {completedTask.CompletedDateTime}.";
    }

    [KernelFunction, Description("Get all incomplete tasks")]
    public async Task<string> GetIncompleteTasks()
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var tasks = await taskService.GetAllTasksAsync();
        var incompleteTasks = tasks.Where(t => !t.IsComplete);

        if (!incompleteTasks.Any())
        {
            return "No incomplete tasks found.";
        }

        var taskList = incompleteTasks.Select(t => $"TaskId: {t.TaskId}, Task: {t.Task}, IsActive: {t.IsActive}");
        return string.Join("\n", taskList);
    }

    [KernelFunction, Description("Get all completed tasks")]
    public async Task<string> GetCompletedTasks()
    {
        using var scope = _serviceProvider.CreateScope();
        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
        var tasks = await taskService.GetAllTasksAsync();
        var completedTasks = tasks.Where(t => t.IsComplete);

        if (!completedTasks.Any())
        {
            return "No completed tasks found.";
        }

        var taskList = completedTasks.Select(t => $"TaskId: {t.TaskId}, Task: {t.Task}, CompletedDateTime: {t.CompletedDateTime}");
        return string.Join("\n", taskList);
    }
}
