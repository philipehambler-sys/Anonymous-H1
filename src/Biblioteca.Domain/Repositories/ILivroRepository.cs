using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Repositories;

public interface ILivroRepository
{
    IReadOnlyCollection<Livro> Listar();
    Livro? ObterPorId(int id);
    Livro Adicionar(Livro livro);
    void Atualizar(Livro livro);
    bool Excluir(int id);
    Livro? ObterPorTituloEAutor(string titulo, string autor, int? ignorarId = null);
    int ObterProximoId();
}
