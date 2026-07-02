using TaskService.Models;

namespace TaskService.Data;

public static class TaskStore
{
    public static List<TaskItem> Tasks { get; } = new()
    {
        new TaskItem(1, "Learn .NET 9", false),
        new TaskItem(2, "Build Microservices", false)
    };
}