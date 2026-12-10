namespace Biblioteca.Application.DTOs;

public sealed record CriarLivroDto(
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);

public sealed record AtualizarLivroDto(
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);

public sealed record LivroDto(
    int Id,
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);
