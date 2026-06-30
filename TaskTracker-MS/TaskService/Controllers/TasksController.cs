using Microsoft.AspNetCore.Mvc;
using TaskService.Models;

namespace TaskService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks = new()
    {
        new TaskItem(1, "Learn .NET 9", false),
        new TaskItem(2, "Build Microservices", false)
    };

    [HttpGet]
    public IActionResult Get() => Ok(Tasks);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public IActionResult Add(TaskItem task)
    {
        Tasks.Add(task);
        return Ok(task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updated)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();
        Tasks.Remove(task);
        Tasks.Add(updated);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();
        Tasks.Remove(task);
        return NoContent();
    }
}