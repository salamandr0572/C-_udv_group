using Microsoft.Extensions.Logging;
using TaskService.Models;
using System.Collections.Concurrent;

namespace TaskService.Services;

public class InMemoryTaskQueueService : ITaskQueueService
{
    private readonly ILogger<InMemoryTaskQueueService> _logger;
    private readonly ConcurrentDictionary<string, TaskMessage> _pendingTasks = new();
    private readonly ConcurrentDictionary<string, TaskResultMessage> _completedTasks = new();

    public InMemoryTaskQueueService(ILogger<InMemoryTaskQueueService> logger)
    {
        _logger = logger;
    }

    public void PublishTask(TaskMessage task)
    {
        _pendingTasks[task.TaskId] = task;
        _logger.LogInformation("Task {TaskId} published to in-memory queue", task.TaskId);
    }

    public void PublishResult(TaskResultMessage result)
    {
        _completedTasks[result.TaskId] = result;
        _pendingTasks.TryRemove(result.TaskId, out _);
        _logger.LogInformation("Result for task {TaskId} stored", result.TaskId);
    }

    public TaskResultMessage? GetResult(string taskId)
    {
        _completedTasks.TryGetValue(taskId, out var result);
        return result;
    }

    public List<TaskMessage> GetPendingTasks()
    {
        return _pendingTasks.Values.ToList();
    }

    public List<TaskResultMessage> GetCompletedTasks()
    {
        return _completedTasks.Values.ToList();
    }
}
