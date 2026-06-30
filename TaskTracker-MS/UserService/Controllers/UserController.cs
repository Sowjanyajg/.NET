using Microsoft.AspNetCore.Mvc;
using UserService.Models;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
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
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public IActionResult Add(User user)
    {
        Users.Add(user);
        return Ok(user);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updated)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        Users.Remove(user);
        Users.Add(updated);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();
        Users.Remove(user);
        return NoContent();
    }
}