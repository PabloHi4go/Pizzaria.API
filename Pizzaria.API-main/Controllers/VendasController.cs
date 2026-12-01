using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pizzaria.API.DTOs;
using Pizzaria.API.Models;
using Pizzaria.API.Repositories;

namespace Pizzaria.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendasController : ControllerBase
{
    private readonly VendaRepository _repository;
    public VendasController(VendaRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<ActionResult<List<Venda>>> GetAll() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Venda>> GetById(int id)
    {
        var v = await _repository.GetByIdAsync(id);
        return v == null ? NotFound() : Ok(v);
    }

    [HttpPost]
    public async Task<ActionResult<Venda>> Create([FromBody] VendaRequest request)
    {
        if (request.UsuarioId <= 0 || request.PizzaId <= 0 || request.Quantidade <= 0)
            return BadRequest(new { mensagem = "UsuarioId, PizzaId e Quantidade (> 0) são obrigatórios." });

        var created = await _repository.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, Venda venda)
    {
        venda.Id = id;
        return await _repository.UpdateAsync(venda) ? NoContent() : NotFound();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id) =>
        await _repository.DeleteAsync(id) ? NoContent() : NotFound();
}