using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Models;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AcompanhamentosController : ControllerBase
{
    private readonly AcompanhamentoRepository _repo;
    public AcompanhamentosController(AcompanhamentoRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<Acompanhamento>>> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Acompanhamento>> GetById(int id)
    {
        var a = await _repo.GetByIdAsync(id);
        return a == null ? NotFound() : Ok(a);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Acompanhamento>> Create(Acompanhamento a)
    {
        var created = await _repo.CreateAsync(a);
        return CreatedAtAction(nameof(GetById), new { id = created.ID }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Acompanhamento a)
    {
        a.ID = id;
        return await _repo.UpdateAsync(a) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _repo.DeleteAsync(id) ? NoContent() : NotFound();
}