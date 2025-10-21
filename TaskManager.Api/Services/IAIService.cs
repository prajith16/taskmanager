namespace TaskManager.Api.Services;

public interface IAIService
{
    Task<string> ChatAsync(string userMessage);
    Task<string> ChatWithToolsAsync(string userMessage);
}
