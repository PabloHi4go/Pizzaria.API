using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.Models;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/tipos-pizza")]
public class TiposPizzaController : ControllerBase
{
    private readonly TipoPizzaRepository _repo;
    public TiposPizzaController(TipoPizzaRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<ActionResult<List<TipoPizza>>> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<TipoPizza>> GetById(int id)
    {
        var t = await _repo.GetByIdAsync(id);
        return t == null ? NotFound() : Ok(t);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<TipoPizza>> Create(TipoPizza t)
    {
        var created = await _repo.CreateAsync(t);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TipoPizza t)
    {
        t.Id = id;
        return await _repo.UpdateAsync(t) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await _repo.DeleteAsync(id) ? NoContent() : NotFound();
}