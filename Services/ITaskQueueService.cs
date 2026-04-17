using TaskService.Models;

namespace TaskService.Services;

public interface ITaskQueueService
{
    void PublishTask(TaskMessage task);
    void PublishResult(TaskResultMessage result);
    TaskResultMessage? GetResult(string taskId);
    List<TaskMessage> GetPendingTasks();
    List<TaskResultMessage> GetCompletedTasks();
}
