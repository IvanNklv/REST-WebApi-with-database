using Microsoft.AspNetCore.Mvc;
using ConsoleApp6.Domain;
using ConsoleApp6.Application;
using System.Runtime.InteropServices;

namespace ConsoleApp6.Web;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IRepository<User> _repo;
    public UsersController(IRepository<User> repo) => _repo = repo;

    [HttpGet] public Task<List<User>> GetAll() => _repo.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> Get(int id)
        => await _repo.GetByIdAsync(id) is { } u ? Ok(u) : NotFound();

    [HttpPost] public Task<User> Create(User user) => _repo.CreateAsync(user);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, User user)
    {
        if (id != user.Id) return BadRequest();
        await _repo.UpdateAsync(user);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}
