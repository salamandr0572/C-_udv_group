using Orleans;

namespace TaskService.Models;

[GenerateSerializer]
public enum TaskStatusEnum
{
    Pending,
    Processing,
    Completed,
    Failed,
    Expired,
    Cancelled
}

[GenerateSerializer]
public enum TaskPriorityEnum
{
    Low,
    Normal,
    High,
    Critical
}

[GenerateSerializer]
public class TaskMessage
{
    [Id(0)] public string TaskId { get; set; } = "";
    [Id(1)] public string Type { get; set; } = "";
    [Id(2)] public string Description { get; set; } = "";
    [Id(3)] public string PayloadJson { get; set; } = "{}";
    [Id(4)] public TimeSpan TimeToLive { get; set; }
    [Id(5)] public TaskPriorityEnum Priority { get; set; }
    [Id(6)] public DateTime CreatedAt { get; set; }
    [Id(7)] public string CallbackUrl { get; set; } = "";
}

[GenerateSerializer]
public class TaskResultMessage
{
    [Id(0)] public string TaskId { get; set; } = "";
    [Id(1)] public TaskStatusEnum Status { get; set; }
    [Id(2)] public string ResultJson { get; set; } = "{}";
    [Id(3)] public DateTime CreatedAt { get; set; }
    [Id(4)] public DateTime? StartedAt { get; set; }
    [Id(5)] public DateTime? CompletedAt { get; set; }
    [Id(6)] public DateTime? ExpiresAt { get; set; }
    [Id(7)] public string ErrorMessage { get; set; } = "";
    [Id(8)] public string WorkerId { get; set; } = "";
}

[GenerateSerializer]
public class TaskData
{
    [Id(0)] public string TaskId { get; set; } = "";
    [Id(1)] public string Description { get; set; } = "";
    [Id(2)] public string PayloadJson { get; set; } = "{}";
    [Id(3)] public TimeSpan TimeToLive { get; set; }
    [Id(4)] public DateTime CreatedAt { get; set; }
    [Id(5)] public DateTime ExpiresAt { get; set; }
    [Id(6)] public TaskStatusEnum Status { get; set; }
    [Id(7)] public string ResultJson { get; set; } = "{}";
    [Id(8)] public DateTime? CompletedAt { get; set; }
    [Id(9)] public string ErrorMessage { get; set; } = "";
}

[GenerateSerializer]
public class TaskResult
{
    [Id(0)] public string TaskId { get; set; } = "";
    [Id(1)] public TaskStatusEnum Status { get; set; }
    [Id(2)] public string ResultJson { get; set; } = "{}";
    [Id(3)] public DateTime CreatedAt { get; set; }
    [Id(4)] public DateTime? CompletedAt { get; set; }
    [Id(5)] public DateTime? ExpiresAt { get; set; }
    [Id(6)] public string ErrorMessage { get; set; } = "";
}
