namespace Biblioteca.Domain.Entities;

public sealed class Livro
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int AnoPublicacao { get; private set; }
    public bool Disponivel { get; private set; }

    public Livro(int id, string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        ValidarId(id);
        ValidarTitulo(titulo);
        ValidarAutor(autor);
        ValidarAno(anoPublicacao);

        Id = id;
        Titulo = titulo.Trim();
        Autor = autor.Trim();
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public void Atualizar(string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        ValidarTitulo(titulo);
        ValidarAutor(autor);
        ValidarAno(anoPublicacao);

        Titulo = titulo.Trim();
        Autor = autor.Trim();
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    private static void ValidarId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("O identificador deve ser positivo.", nameof(id));
    }

    private static void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório.", nameof(titulo));
    }

    private static void ValidarAutor(string autor)
    {
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("O autor é obrigatório.", nameof(autor));
    }

    private static void ValidarAno(int ano)
    {
        if (ano <= 0 || ano > DateTime.UtcNow.Year)
            throw new ArgumentException("O ano de publicação é inválido.", nameof(ano));
    }
}
