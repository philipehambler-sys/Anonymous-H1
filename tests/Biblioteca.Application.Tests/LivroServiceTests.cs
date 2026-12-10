using Biblioteca.Application.DTOs;
using Biblioteca.Application.Services;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Application.Tests;

public class LivroServiceTests
{
    [Fact]
    public async Task Cadastrar_DeveRetornarCriado()
    {
        var repository = new InMemoryRepository();
        var service = new LivroService(repository);

        var result = await service.CadastrarAsync(
            new CriarLivroDto("Titulo", "Autor", 2020, true));

        Assert.Equal(LivroResultStatus.Criado, result.Status);
        Assert.NotEqual(0, result.Livro!.Id);
    }

    [Fact]
    public async Task Cadastrar_DeveDetectarDuplicidadeSemDiferenciarCaixa()
    {
        var repository = new InMemoryRepository();
        var service = new LivroService(repository);
        await service.CadastrarAsync(new CriarLivroDto("Titulo", "Autor", 2020, true));

        var result = await service.CadastrarAsync(
            new CriarLivroDto("titulo", "autor", 2021, false));

        Assert.Equal(LivroResultStatus.Conflito, result.Status);
    }

    [Fact]
    public async Task ConsultarListaVazia_DeveRetornarOk()
    {
        var service = new LivroService(new InMemoryRepository());

        var result = await service.ListarAsync();

        Assert.Equal(LivroResultStatus.Ok, result.Status);
        Assert.NotNull(result.Livros);
        Assert.Empty(result.Livros!);
    }

    [Fact]
    public async Task ConsultarInexistente_DeveRetornarNaoEncontrado()
    {
        var service = new LivroService(new InMemoryRepository());

        var result = await service.ObterPorIdAsync(999);

        Assert.Equal(LivroResultStatus.NaoEncontrado, result.Status);
    }

    [Fact]
    public async Task Atualizar_DevePreservarId()
    {
        var repository = new InMemoryRepository();
        var service = new LivroService(repository);
        var created = await service.CadastrarAsync(
            new CriarLivroDto("Titulo", "Autor", 2020, true));

        var result = await service.AtualizarAsync(created.Livro!.Id,
            new AtualizarLivroDto("Novo", "Novo Autor", 2021, false));

        Assert.Equal(LivroResultStatus.Atualizado, result.Status);
        Assert.Equal(created.Livro.Id, result.Livro!.Id);
    }

    [Fact]
    public async Task AtualizarDuplicado_DeveRetornarConflito()
    {
        var repository = new InMemoryRepository();
        var service = new LivroService(repository);
        await service.CadastrarAsync(new CriarLivroDto("Um", "Autor", 2020, true));
        var second = await service.CadastrarAsync(
            new CriarLivroDto("Dois", "Autor", 2020, true));

        var result = await service.AtualizarAsync(second.Livro!.Id,
            new AtualizarLivroDto("um", "autor", 2021, true));

        Assert.Equal(LivroResultStatus.Conflito, result.Status);
    }

    [Fact]
    public async Task ExcluirInexistente_DeveRetornarNaoEncontrado()
    {
        var service = new LivroService(new InMemoryRepository());

        var result = await service.ExcluirAsync(999);

        Assert.Equal(LivroResultStatus.NaoEncontrado, result.Status);
    }

    private sealed class InMemoryRepository : ILivroRepository
    {
        private readonly List<Livro> _livros = [];
        private int _nextId = 1;

        public IReadOnlyCollection<Livro> Listar() => _livros.ToArray();

        public Livro? ObterPorId(int id) =>
            _livros.FirstOrDefault(livro => livro.Id == id);

        public Livro Adicionar(Livro livro)
        {
            _livros.Add(livro);
            return livro;
        }

        public void Atualizar(Livro livro) { }

        public bool Excluir(int id)
        {
            var livro = ObterPorId(id);
            return livro is not null && _livros.Remove(livro);
        }

        public Livro? ObterPorTituloEAutor(string titulo, string autor, int? ignorarId = null)
        {
            return _livros.FirstOrDefault(livro =>
                livro.Id != ignorarId &&
                string.Equals(livro.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(livro.Autor, autor, StringComparison.OrdinalIgnoreCase));
        }

        public int ObterProximoId()
        {
            var id = _nextId;
            _nextId++;
            return id;
        }
    }
}
