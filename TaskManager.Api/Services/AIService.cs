using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace TaskManager.Api.Services;

public class AIService : IAIService
{
    private readonly Kernel _kernel;
    private readonly IChatCompletionService _chatCompletionService;
    private readonly ILogger<AIService> _logger;

    public AIService(
        Kernel kernel,
        IChatCompletionService chatCompletionService,
        ILogger<AIService> logger)
    {
        _kernel = kernel;
        _chatCompletionService = chatCompletionService;
        _logger = logger;
    }

    /// <summary>
    /// Simple chat without function calling
    /// </summary>
    public async Task<string> ChatAsync(string userMessage)
    {
        try
        {
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage("You are a helpful task management assistant.");
            chatHistory.AddUserMessage(userMessage);

            var result = await _chatCompletionService.GetChatMessageContentAsync(chatHistory);
            return result.Content ?? "No response received.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ChatAsync");
            return $"Error: {ex.Message}";
        }
    }

    /// <summary>
    /// Chat with automatic function calling enabled
    /// </summary>
    public async Task<string> ChatWithToolsAsync(string userMessage)
    {
        try
        {
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage(
                "You are a helpful task management assistant. " +
                "You can help users manage their tasks by creating, updating, completing, deleting, and retrieving tasks. " +
                "Use the available functions to perform task operations when requested."
            );
            chatHistory.AddUserMessage(userMessage);

            // Configure OpenAI settings for automatic function calling
            var executionSettings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
                Temperature = 0.7,
                MaxTokens = 1000
            };

            var result = await _chatCompletionService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings: executionSettings,
                kernel: _kernel
            );

            return result.Content ?? "No response received.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ChatWithToolsAsync");
            return $"Error: {ex.Message}";
        }
    }
}
