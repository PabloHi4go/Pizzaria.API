using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Models;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BordasController : ControllerBase
{
    private readonly BordaPizzaRepository _repo;
    public BordasController(BordaPizzaRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<BordaPizza>>> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<BordaPizza>> GetById(int id)
    {
        var b = await _repo.GetByIdAsync(id);
        return b == null ? NotFound() : Ok(b);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<BordaPizza>> Create(BordaPizza b)
    {
        var created = await _repo.CreateAsync(b);
        return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BordaPizza b)
    {
        b.ID = id;
        return await _repo.UpdateAsync(b) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _repo.DeleteAsync(id) ? NoContent() : NotFound();
}