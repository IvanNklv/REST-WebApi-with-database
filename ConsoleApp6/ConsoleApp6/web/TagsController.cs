using Microsoft.AspNetCore.Mvc;
using ConsoleApp6.Domain;
using ConsoleApp6.Application;
using System.Runtime.InteropServices;

namespace ConsoleApp6.Web;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly IRepository<Tag> _repo;
    public TagsController(IRepository<Tag> repo) => _repo = repo;

    [HttpGet] public Task<List<Tag>> GetAll() => _repo.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tag>> Get(int id)
        => await _repo.GetByIdAsync(id) is { } t ? Ok(t) : NotFound();

    [HttpPost] public Task<Tag> Create(Tag t) => _repo.CreateAsync(t);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Tag t)
    {
        if (id != t.Id) return BadRequest();
        await _repo.UpdateAsync(t);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }
}
