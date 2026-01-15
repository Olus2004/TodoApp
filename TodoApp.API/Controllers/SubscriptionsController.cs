using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Services;
using TodoApp.Application.ViewModels;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly ISubscriptionService _subscriptionService;

    public SubscriptionsController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }

    [HttpGet("plans")]
    public async Task<IActionResult> Plans()
    {
        var plans = await _subscriptionService.GetPlansAsync();
        return Ok(plans);
    }

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromQuery] int userId, [FromBody] SubscribeRequest request)
    {
        var sub = await _subscriptionService.SubscribeAsync(userId, request);
        return Ok(sub);
    }
}

