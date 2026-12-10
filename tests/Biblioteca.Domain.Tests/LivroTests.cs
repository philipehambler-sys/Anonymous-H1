using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Tests;

public class LivroTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_DeveRejeitarTituloInvalido(string titulo)
    {
        Assert.Throws<ArgumentException>(() =>
            new Livro(1, titulo, "Autor", 2020, true));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_DeveRejeitarAutorInvalido(string autor)
    {
        Assert.Throws<ArgumentException>(() =>
            new Livro(1, "Titulo", autor, 2020, true));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(3000)]
    public void Constructor_DeveRejeitarAnoInvalido(int ano)
    {
        Assert.Throws<ArgumentException>(() =>
            new Livro(1, "Titulo", "Autor", ano, true));
    }

    [Fact]
    public void Atualizar_DevePreservarId()
    {
        var livro = new Livro(42, "Titulo", "Autor", 2020, true);

        livro.Atualizar("Novo", "Novo Autor", 2021, false);

        Assert.Equal(42, livro.Id);
    }
}
