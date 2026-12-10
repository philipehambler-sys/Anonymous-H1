# Quickstart: Gerenciamento de Livros

## Pré-requisitos

- .NET 10 SDK instalado
- Terminal na raiz da solução

## Executar a API

1. Criar a solução e os quatro projetos conforme o plano.
2. Restaurar dependências com `dotnet restore`.
3. Compilar com `dotnet build`.
4. Executar `dotnet run --project src/Biblioteca.API`.
5. Consultar a documentação OpenAPI e iniciar no endereço informado pelo terminal.

## Cenários de validação

### Cadastro válido

Enviar `POST /api/livros` com título, autor, ano válido e disponibilidade.
Esperado: `201 Created`, identificador gerado e dados do livro.

### Listagem vazia

Antes do primeiro cadastro, enviar `GET /api/livros`.
Esperado: `200 OK` com `[]`.

### Consulta existente e inexistente

- Consultar o identificador retornado pelo cadastro.
- Esperado: `200 OK`.
- Consultar um identificador não cadastrado.
- Esperado: `404 Not Found`.

### Atualização

- Atualizar o livro por seu identificador sem alterar `Id`.
- Esperado: `204 No Content`.
- Reenviar o mesmo identificador em uma atualização duplicada.
- Esperado: `409 Conflict` quando o título e autor coincidirem com outro livro.

### Exclusão

- Excluir o identificador existente.
- Esperado: `204 No Content`.
- Consultar o mesmo identificador após a exclusão.
- Esperado: `404 Not Found`.
- Tentar excluir novamente.
- Esperado: `404 Not Found`.

### Validação negativa

Testar separadamente:

- título ou autor vazio ou composto somente por espaços;
- ano menor ou igual a zero;
- ano futuro;
- título e autor duplicados em caixa diferente;
- atualização que transfira dados para outro livro existente.

Esperado: `400 Bad Request` para dados inválidos e `409 Conflict` para duplicidade.
