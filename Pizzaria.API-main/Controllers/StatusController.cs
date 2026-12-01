using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Models;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    private readonly StatusRepository _repo;
    public StatusController(StatusRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<Status>>> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Status>> Create(Status s)
    {
        var created = await _repo.CreateAsync(s);
        return CreatedAtAction(nameof(GetAll), new { id = created.StatusId }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Status s)
    {
        s.StatusId = id;
        return await _repo.UpdateAsync(s) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _repo.DeleteAsync(id) ? NoContent() : NotFound();
}