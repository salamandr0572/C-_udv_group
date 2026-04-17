using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TaskService.Grains.Interfaces;
using TaskService.Models;

namespace TaskService.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly IGrainFactory _grainFactory;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IGrainFactory grainFactory, ILogger<TasksController> logger)
    {
        _grainFactory = grainFactory;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request)
    {
        try
        {
            var taskId = Guid.NewGuid().ToString();
            var grain = _grainFactory.GetGrain<ITaskGrain>(taskId);
            
            var taskData = new TaskData
            {
                TaskId = taskId,
                Description = request.Description ?? "",
                PayloadJson = JsonSerializer.Serialize(request.Payload ?? new {}),
                TimeToLive = request.TimeToLive,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.Add(request.TimeToLive),
                Status = TaskStatusEnum.Pending
            };
            
            var result = await grain.CreateTask(taskData);
            
            return Ok(new { 
                TaskId = result.TaskId, 
                Status = result.Status.ToString(), 
                ExpiresAt = result.ExpiresAt 
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task");
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpGet("{taskId}")]
    public async Task<IActionResult> GetTask(string taskId)
    {
        try
        {
            var grain = _grainFactory.GetGrain<ITaskGrain>(taskId);
            var result = await grain.GetStatus();
            
            return Ok(new
            {
                TaskId = result.TaskId,
                Status = result.Status.ToString(),
                Result = string.IsNullOrEmpty(result.ResultJson) ? null : JsonSerializer.Deserialize<object>(result.ResultJson),
                CreatedAt = result.CreatedAt,
                CompletedAt = result.CompletedAt,
                ExpiresAt = result.ExpiresAt,
                ErrorMessage = result.ErrorMessage
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting task {TaskId}", taskId);
            return StatusCode(500, new { Error = ex.Message });
        }
    }

    [HttpPost("{taskId}/execute")]
    public async Task<IActionResult> ExecuteTask(string taskId)
    {
        try
        {
            var grain = _grainFactory.GetGrain<ITaskGrain>(taskId);
            var result = await grain.Execute();
            
            return Ok(new
            {
                TaskId = result.TaskId,
                Status = result.Status.ToString(),
                Result = string.IsNullOrEmpty(result.ResultJson) ? null : JsonSerializer.Deserialize<object>(result.ResultJson),
                CompletedAt = result.CompletedAt,
                ErrorMessage = result.ErrorMessage
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing task {TaskId}", taskId);
            return StatusCode(500, new { Error = ex.Message });
        }
    }
}

public class CreateTaskRequest
{
    public string? Description { get; set; }
    public object? Payload { get; set; }
    public TimeSpan TimeToLive { get; set; } = TimeSpan.FromMinutes(5);
}
