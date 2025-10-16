using Microsoft.AspNetCore.Mvc;
using ConsoleApp6.Domain;
using ConsoleApp6.Application;
using System.Runtime.InteropServices;

namespace ConsoleApp6.Web;

[ApiController]
[Route("api/[controller]")]
public class ProfilesController : ControllerBase
{
    private readonly IRepository<Profile> _repo;
    public ProfilesController(IRepository<Profile> repo) => _repo = repo;

    [HttpGet] public Task<List<Profile>> GetAll() => _repo.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Profile>> Get(int id)
        => await _repo.GetByIdAsync(id) is { } p ? Ok(p) : NotFound();

    [HttpPost] public Task<Profile> Create(Profile p) => _repo.CreateAsync(p);

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Profile p)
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

