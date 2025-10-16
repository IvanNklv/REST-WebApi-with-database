using Microsoft.AspNetCore.Mvc;
using ConsoleApp6.Domain;
using ConsoleApp6.Application;
using System.Runtime.InteropServices;

namespace ConsoleApp6.Web;

[ApiController]
[Route("api/[controller]")]
public class PostTagsController : ControllerBase
{
    private readonly IRepository<PostTag> _repo;
    public PostTagsController(IRepository<PostTag> repo) => _repo = repo;

    [HttpGet] public Task<List<PostTag>> GetAll() => _repo.GetAllAsync();

    [HttpGet("{postId:int}/{tagId:int}")]
    public async Task<ActionResult<PostTag>> Get(int postId, int tagId)
        => await _repo.GetByIdAsync(postId, tagId) is { } pt ? Ok(pt) : NotFound();

    [HttpPost]
    public Task<PostTag> Create(PostTag pt) => _repo.CreateAsync(pt);

    [HttpDelete("{postId:int}/{tagId:int}")]
    public async Task<IActionResult> Delete(int postId, int tagId)
    {
        await _repo.DeleteAsync(postId, tagId);
        return NoContent();
    }
}
