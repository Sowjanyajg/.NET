using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Events;
using UserService.Messaging;
using UserService.Models;

namespace UserService.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly RabbitMqPublisher _publisher;

    public UsersController(RabbitMqPublisher publisher)
    {
        _publisher = publisher;
    }

    private static readonly List<User> Users = new()
    {
        new User(1, "Alice", "alice@example.com"),
        new User(2, "Bob", "bob@example.com")
    };

    [HttpGet]
    public IActionResult Get() => Ok(Users);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public IActionResult Add(User user)
    {
        Users.Add(user);

        var userCreatedEvent = new UserCreatedEvent(
            Guid.NewGuid(),
            user.Name,
            user.Email,
            DateTime.UtcNow);

        _publisher.PublishUserCreated(userCreatedEvent);

        return Ok(user);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updated)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
            return NotFound();

        Users.Remove(user);
        Users.Add(updated);

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);

        if (user is null)
            return NotFound();

        Users.Remove(user);

        return NoContent();
    }
}