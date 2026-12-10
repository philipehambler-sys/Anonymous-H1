# Implementation Plan: Gerenciamento de Livros

**Branch**: `001-gerenciamento-livros` | **Date**: 2026-12-09 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-gerenciamento-livros/spec.md`

## Summary

Implementar uma API HTTP para cadastrar, listar, consultar, atualizar e excluir livros.
A solução utilizará quatro projetos .NET 10: API, Application, Domain e Infrastructure,
com regras no domínio, casos de uso na aplicação, repositório em memória na infraestrutura
e Controllers na API. Os dados serão mantidos em uma instância singleton de `List<Livro>`
durante o tempo de vida da aplicação.

## Technical Context

**Language/Version**: C# com .NET 10

**Primary Dependencies**: ASP.NET Core, Controllers e OpenAPI do ASP.NET Core

**Storage**: `List<Livro>` em memória; sem banco de dados

**Testing**: xUnit para Domain e Application, com inclusão dos projetos
`tests/Biblioteca.Domain.Tests` e `tests/Biblioteca.Application.Tests` na solução

**Target Platform**: Servidor web HTTP local ou hospedado

**Project Type**: Web API

**Performance Goals**: Operações CRUD de baixa latência para uso local

**Constraints**: Sem banco de dados, Entity Framework, autenticação, interface gráfica ou empréstimos

**Scale/Scope**: Acervo pequeno em memória para uma única instância da aplicação

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

- **Simplicidade**: PASSA. Quatro projetos correspondem às responsabilidades solicitadas.
- **DDD simplificado**: PASSA. A entidade `Livro` protegerá seus invariantes no domínio.
- **Repository Pattern**: PASSA. `ILivroRepository` pertence ao Domain.
- **Injeção de dependência**: PASSA. A API configura a implementação da Infrastructure.
- **Validação**: PASSA. Regras de entrada e domínio terão responsabilidades distintas.
- **HTTP padronizado**: PASSA. Controllers e OpenAPI definirão contratos e status.
- **Documentação**: PASSA. Plano, modelo, contrato e quickstart serão mantidos.
- **Dependências**: PASSA. Domain não referencia outros projetos.

## Project Structure

### Documentation (this feature)

```text
specs/001-gerenciamento-livros/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── openapi.yaml
└── tasks.md
```

### Source Code (repository root)

```text
Biblioteca.sln
src/
├── Biblioteca.API/
│   ├── Controllers/
│   ├── Program.cs
│   └── Biblioteca.API.csproj
├── Biblioteca.Application/
│   ├── DTOs/
│   ├── Services/
│   └── Biblioteca.Application.csproj
├── Biblioteca.Domain/
│   ├── Entities/
│   ├── Repositories/
│   └── Biblioteca.Domain.csproj
└── Biblioteca.Infrastructure/
    ├── Repositories/
    └── Biblioteca.Infrastructure.csproj
tests/
├── Biblioteca.Domain.Tests/
│   └── Biblioteca.Domain.Tests.csproj
└── Biblioteca.Application.Tests/
    └── Biblioteca.Application.Tests.csproj
```

**Structure Decision**: Solução web em quatro projetos, conforme solicitado.
A API referencia Application e Infrastructure; Application referencia Domain;
Infrastructure referencia Domain; Domain não possui referências a outros projetos.

## Complexity Tracking

Nenhuma violação de constituição requer justificativa.
