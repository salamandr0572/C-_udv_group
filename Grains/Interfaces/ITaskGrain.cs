using Orleans;
using TaskService.Models;

namespace TaskService.Grains.Interfaces;

public interface ITaskGrain : IGrainWithStringKey
{
    Task<TaskResult> CreateTask(TaskData task);
    Task<TaskResult> GetStatus();
    Task<TaskResult> Execute();
}
