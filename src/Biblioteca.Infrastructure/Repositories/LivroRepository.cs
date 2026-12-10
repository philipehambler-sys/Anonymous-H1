using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Infrastructure.Repositories;

public sealed class LivroRepository : ILivroRepository
{
    private readonly object _sync = new();
    private readonly List<Livro> _livros = [];
    private int _proximoId = 1;

    public IReadOnlyCollection<Livro> Listar()
    {
        lock (_sync)
            return _livros.ToArray();
    }

    public Livro? ObterPorId(int id)
    {
        lock (_sync)
            return _livros.FirstOrDefault(livro => livro.Id == id);
    }

    public Livro Adicionar(Livro livro)
    {
        lock (_sync)
        {
            _livros.Add(livro);
            return livro;
        }
    }

    public void Atualizar(Livro livro)
    {
        lock (_sync)
        {
            var existente = _livros.FirstOrDefault(item => item.Id == livro.Id);
            if (existente is null)
                throw new InvalidOperationException("Livro não encontrado.");
        }
    }

    public bool Excluir(int id)
    {
        lock (_sync)
        {
            var livro = _livros.FirstOrDefault(item => item.Id == id);
            return livro is not null && _livros.Remove(livro);
        }
    }

    public Livro? ObterPorTituloEAutor(string titulo, string autor, int? ignorarId = null)
    {
        lock (_sync)
        {
            return _livros.FirstOrDefault(livro =>
                (!ignorarId.HasValue || livro.Id != ignorarId.Value) &&
                string.Equals(livro.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(livro.Autor, autor, StringComparison.OrdinalIgnoreCase));
        }
    }

    public int ObterProximoId()
    {
        lock (_sync)
        {
            var id = _proximoId;
            _proximoId++;
            return id;
        }
    }
}
