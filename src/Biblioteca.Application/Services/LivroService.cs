using Biblioteca.Application.DTOs;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Application.Services;

public enum LivroResultStatus
{
    Ok,
    Criado,
    Atualizado,
    ValidacaoInvalida,
    NaoEncontrado,
    Conflito
}

public sealed record LivroResult(
    LivroResultStatus Status,
    LivroDto? Livro = null,
    IReadOnlyCollection<LivroDto>? Livros = null,
    string? Erro = null);

public sealed class LivroService
{
    private readonly ILivroRepository _repository;

    public LivroService(ILivroRepository repository)
    {
        _repository = repository;
    }

    public Task<LivroResult> CadastrarAsync(CriarLivroDto dto)
    {
        try
        {
            var livro = new Livro(
                _repository.ObterProximoId(),
                dto.Titulo,
                dto.Autor,
                dto.AnoPublicacao,
                dto.Disponivel);

            var existente = _repository.ObterPorTituloEAutor(livro.Titulo, livro.Autor);
            if (existente is not null)
                return Task.FromResult(new LivroResult(
                    LivroResultStatus.Conflito,
                    Erro: "Já existe um livro com o mesmo título e autor."));

            var criado = _repository.Adicionar(livro);
            return Task.FromResult(new LivroResult(
                LivroResultStatus.Criado,
                Livro: Mapear(criado)));
        }
        catch (ArgumentException exception)
        {
            return Task.FromResult(new LivroResult(
                LivroResultStatus.ValidacaoInvalida,
                Erro: exception.Message));
        }
    }

    public Task<LivroResult> ListarAsync()
    {
        var livros = _repository.Listar().Select(Mapear).ToArray();
        return Task.FromResult(new LivroResult(
            LivroResultStatus.Ok,
            Livros: livros));
    }

    public Task<LivroResult> ObterPorIdAsync(int id)
    {
        var livro = _repository.ObterPorId(id);
        return Task.FromResult(livro is null
            ? new LivroResult(LivroResultStatus.NaoEncontrado)
            : new LivroResult(LivroResultStatus.Ok, Livro: Mapear(livro)));
    }

    public Task<LivroResult> AtualizarAsync(int id, AtualizarLivroDto dto)
    {
        var existente = _repository.ObterPorId(id);
        if (existente is null)
            return Task.FromResult(new LivroResult(LivroResultStatus.NaoEncontrado));

        try
        {
            var atualizado = new Livro(
                existente.Id,
                dto.Titulo,
                dto.Autor,
                dto.AnoPublicacao,
                dto.Disponivel);

            var conflito = _repository.ObterPorTituloEAutor(
                atualizado.Titulo,
                atualizado.Autor,
                id);
            if (conflito is not null)
            {
                return Task.FromResult(new LivroResult(
                    LivroResultStatus.Conflito,
                    Erro: "Já existe um livro com o mesmo título e autor."));
            }

            existente.Atualizar(
                atualizado.Titulo,
                atualizado.Autor,
                atualizado.AnoPublicacao,
                atualizado.Disponivel);
        }
        catch (ArgumentException exception)
        {
            return Task.FromResult(new LivroResult(
                LivroResultStatus.ValidacaoInvalida,
                Erro: exception.Message));
        }

        _repository.Atualizar(existente);
        return Task.FromResult(new LivroResult(
            LivroResultStatus.Atualizado,
            Livro: Mapear(existente)));
    }

    public Task<LivroResult> ExcluirAsync(int id)
    {
        if (_repository.ObterPorId(id) is null)
            return Task.FromResult(new LivroResult(LivroResultStatus.NaoEncontrado));

        _repository.Excluir(id);
        return Task.FromResult(new LivroResult(LivroResultStatus.Ok));
    }

    private static LivroDto Mapear(Livro livro) =>
        new(livro.Id, livro.Titulo, livro.Autor, livro.AnoPublicacao, livro.Disponivel);
}
