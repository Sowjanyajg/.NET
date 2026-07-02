using Microsoft.AspNetCore.Mvc;
using TaskService.Data;
using TaskService.Models;

namespace TaskService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(TaskStore.Tasks);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            return NotFound();

        return Ok(task);
    }

    [HttpPost]
    public IActionResult Add(TaskItem task)
    {
        TaskStore.Tasks.Add(task);
        return Ok(task);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updated)
    {
        var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            return NotFound();

        TaskStore.Tasks.Remove(task);
        TaskStore.Tasks.Add(updated);

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

        if (task is null)
            return NotFound();

        TaskStore.Tasks.Remove(task);

        return NoContent();
    }
}