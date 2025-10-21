using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IAIService? _aiService;
    private readonly ILogger<AIController> _logger;

    public AIController(ILogger<AIController> logger, IAIService? aiService = null)
    {
        _aiService = aiService;
        _logger = logger;
    }

    /// <summary>
    /// Simple chat endpoint without function calling
    /// </summary>
    [HttpPost("chat")]
    public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
    {
        try
        {
            if (_aiService == null)
            {
                return StatusCode(503, "AI service is not configured. Please set up OpenAI API key.");
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var response = await _aiService.ChatAsync(request.Message);
            return Ok(new ChatResponse { Response = response });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Chat endpoint");
            return StatusCode(500, "Internal server error");
        }
    }

    /// <summary>
    /// Chat endpoint with automatic function calling for task management
    /// </summary>
    [HttpPost("chat-with-tools")]
    public async Task<ActionResult<ChatResponse>> ChatWithTools([FromBody] ChatRequest request)
    {
        try
        {
            if (_aiService == null)
            {
                return StatusCode(503, "AI service is not configured. Please set up OpenAI API key.");
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var response = await _aiService.ChatWithToolsAsync(request.Message);
            return Ok(new ChatResponse { Response = response });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ChatWithTools endpoint");
            return StatusCode(500, "Internal server error");
        }
    }
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
}

public class ChatResponse
{
    public string Response { get; set; } = string.Empty;
}
