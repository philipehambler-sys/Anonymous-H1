# Research: Gerenciamento de Livros

## Decision: .NET 10 com ASP.NET Core Controllers

**Chosen**: API Web usando .NET 10, ASP.NET Core e Controllers.

**Rationale**: Controllers atendem diretamente ao contrato solicitado e oferecem uma separação
explícita entre transporte HTTP e casos de uso. A API pode mapear erros de aplicação para
400, 404 e 409 sem expor infraestrutura ao Controller.

**Alternatives considered**: Minimal APIs; não adotadas porque Controllers foram explicitamente solicitados.

## Decision: Quatro projetos em uma solução

**Chosen**: `Biblioteca.Domain`, `Biblioteca.Application`, `Biblioteca.Infrastructure` e
`Biblioteca.API`.

**Rationale**: A divisão coincide com a arquitetura solicitada e permite verificar dependências
pela estrutura de referências dos projetos.

**Alternatives considered**: Projeto único ou biblioteca de classes adicional; rejeitados por
adicionar menos clareza ou não atender à organização solicitada.

## Decision: Repositório com lista em memória

**Chosen**: Implementar `ILivroRepository` com uma `List<Livro>` registrada como singleton.

**Rationale**: Mantém dados entre requisições na mesma instância e evita persistência externa.
O acesso deve ser sincronizado ou convertido em operação segura para evitar inconsistências sob
requisições concorrentes.

**Alternatives considered**: Banco de dados ou Entity Framework; rejeitados pelo escopo.

## Decision: Validação em duas responsabilidades

**Chosen**: O domínio valida título, autor, ano e duplicidade necessária à entidade; o serviço
de aplicação valida entrada dos DTOs e coordena consulta ao repositório. Erros previsíveis são
representados por resultados de aplicação.

**Rationale**: Evita que Controllers contenham regras de negócio e mantém o domínio independente
de HTTP.

**Alternatives considered**: Validação apenas por Data Annotations ou no Controller; rejeitadas
por não representar todas as regras do domínio e acoplar os casos de uso ao transporte.

## Decision: Erros HTTP consistentes

**Chosen**:

- `400 Bad Request` para dados inválidos;
- `404 Not Found` para entidade inexistente;
- `409 Conflict` para duplicidade;
- `201 Created`, `204 No Content` e `200 OK` nos casos especificados.

**Rationale**: Os códigos são verificáveis, explícitos e correspondem diretamente ao contrato.

**Alternatives considered**: Código único de erro ou respostas vazias sem status específico;
rejeitados por contrariar o enunciado.

## Decision: OpenAPI

**Chosen**: Expor os endpoints via OpenAPI gerado pelo ASP.NET Core e disponibilizar a interface
documental conforme suporte da aplicação .NET 10.

**Rationale**: Documenta os contratos sem depender de ferramenta externa no domínio ou aplicação.

**Alternatives considered**: Swashbuckle adicional; não necessário quando o gerador OpenAPI nativo
atende ao objetivo.
