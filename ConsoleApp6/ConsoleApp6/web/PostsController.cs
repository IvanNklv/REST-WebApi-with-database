using Microsoft.AspNetCore.Mvc;
using ConsoleApp6.Domain;
using ConsoleApp6.Application;

namespace ConsoleApp6.Web;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IRepository<Post> _repo;
    public PostsController(IRepository<Post> repo) => _repo = repo;

    [HttpGet] public Task<List<Post>> GetAll() => _repo.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Post>> Get(int id)
        => await _repo.GetByIdAsync(id) is { } p ? Ok(p) : NotFound();

    [HttpPost] public Task<Post> Create(Post p) => _repo.CreateAsync(p);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Post p)
    {
        if (id != p.Id) return BadRequest();
        await _repo.UpdateAsync(p);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}
