using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("generate-task")]
    public async Task<IActionResult> GenerateTask([FromBody] GenerateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserInput))
        {
            return BadRequest(new { error = "UserInput is required" });
        }

        try
        {
            var result = await _aiService.GenerateTaskDescriptionAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Error generating task: {ex.Message}" });
        }
    }

    [HttpGet("suggestions/{userId:int}")]
    public async Task<IActionResult> GetSuggestions(int userId)
    {
        try
        {
            var suggestions = await _aiService.GetTaskSuggestionsAsync(userId);
            return Ok(suggestions);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Error getting suggestions: {ex.Message}" });
        }
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message is required" });
        }

        try
        {
            var response = await _aiService.ChatAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Error in chat: {ex.Message}" });
        }
    }

    [HttpGet("analyze-project/{projectId:int}")]
    public async Task<IActionResult> AnalyzeProject(int projectId)
    {
        try
        {
            var insights = await _aiService.AnalyzeProjectAsync(projectId);
            return Ok(insights);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = $"Error analyzing project: {ex.Message}" });
        }
    }
}


