using Microsoft.Extensions.Logging;
using TaskService.Grains.Interfaces;
using TaskService.Models;

namespace TaskService.Grains.Implementations;

public class TaskGrain : Grain, ITaskGrain
{
    private readonly ILogger<TaskGrain> _logger;
    private TaskData _task = new TaskData(); // Инициализируем, чтобы избежать null

    public TaskGrain(ILogger<TaskGrain> logger)
    {
        _logger = logger;
    }

    public Task<TaskResult> CreateTask(TaskData task)
    {
        _task = task;
        _task.TaskId = this.GetPrimaryKeyString();
        _task.Status = TaskStatusEnum.Pending;
        _task.CreatedAt = DateTime.UtcNow;
        
        _logger.LogInformation("Task {TaskId} created, expires at {ExpiresAt}", 
            _task.TaskId, _task.ExpiresAt);
        
        return Task.FromResult(new TaskResult
        {
            TaskId = _task.TaskId,
            Status = _task.Status,
            CreatedAt = _task.CreatedAt,
            ExpiresAt = _task.ExpiresAt
        });
    }

    public Task<TaskResult> GetStatus()
    {
        // Проверяем TTL
        if (_task.Status == TaskStatusEnum.Pending && DateTime.UtcNow > _task.ExpiresAt)
        {
            _task.Status = TaskStatusEnum.Expired;
            _logger.LogWarning("Task {TaskId} expired at {ExpiresAt}", _task.TaskId, _task.ExpiresAt);
        }
        
        return Task.FromResult(new TaskResult
        {
            TaskId = _task.TaskId,
            Status = _task.Status,
            ResultJson = _task.ResultJson ?? "{}",
            CreatedAt = _task.CreatedAt,
            CompletedAt = _task.CompletedAt,
            ExpiresAt = _task.ExpiresAt,
            ErrorMessage = _task.ErrorMessage ?? ""
        });
    }

    public async Task<TaskResult> Execute()
    {
        // Проверяем TTL перед выполнением
        if (DateTime.UtcNow > _task.ExpiresAt)
        {
            _task.Status = TaskStatusEnum.Expired;
            _logger.LogWarning("Task {TaskId} expired before execution", _task.TaskId);
            return await GetStatus();
        }
        
        if (_task.Status != TaskStatusEnum.Pending)
            throw new InvalidOperationException($"Task is in {_task.Status} state");

        _task.Status = TaskStatusEnum.Processing;
        
        try
        {
            await Task.Delay(2000);
            
            _task.Status = TaskStatusEnum.Completed;
            _task.CompletedAt = DateTime.UtcNow;
            _task.ResultJson = "{\"message\":\"Task completed successfully\",\"taskId\":\"" + _task.TaskId + "\"}";
            
            _logger.LogInformation("Task {TaskId} completed successfully", _task.TaskId);
        }
        catch (Exception ex)
        {
            _task.Status = TaskStatusEnum.Failed;
            _task.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Task {TaskId} failed", _task.TaskId);
        }
        
        return await GetStatus();
    }
}
