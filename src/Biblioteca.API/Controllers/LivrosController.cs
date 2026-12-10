using Biblioteca.Application.DTOs;
using Biblioteca.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers;

[ApiController]
[Route("api/livros")]
public sealed class LivrosController : ControllerBase
{
    private readonly LivroService _service;

    public LivrosController(LivroService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<LivroDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get()
    {
        var result = await _service.ListarAsync();
        return Ok(result.Livros);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.ObterPorIdAsync(id);
        return result.Status == LivroResultStatus.Ok
            ? Ok(result.Livro)
            : NotFound();
    }

    [HttpPost]
    [ProducesResponseType(typeof(LivroDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Post([FromBody] CriarLivroDto dto)
    {
        var result = await _service.CadastrarAsync(dto);
        return result.Status switch
        {
            LivroResultStatus.Criado =>
                CreatedAtAction(nameof(GetById), new { id = result.Livro!.Id }, result.Livro),
            LivroResultStatus.ValidacaoInvalida =>
                BadRequest(new { error = result.Erro }),
            LivroResultStatus.Conflito =>
                Conflict(new { error = result.Erro }),
            _ => BadRequest()
        };
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Put(int id, [FromBody] AtualizarLivroDto dto)
    {
        var result = await _service.AtualizarAsync(id, dto);
        return result.Status switch
        {
            LivroResultStatus.Atualizado => NoContent(),
            LivroResultStatus.ValidacaoInvalida =>
                BadRequest(new { error = result.Erro }),
            LivroResultStatus.NaoEncontrado =>
                NotFound(),
            LivroResultStatus.Conflito =>
                Conflict(new { error = result.Erro }),
            _ => BadRequest()
        };
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.ExcluirAsync(id);
        return result.Status == LivroResultStatus.Ok
            ? NoContent()
            : NotFound();
    }
}
