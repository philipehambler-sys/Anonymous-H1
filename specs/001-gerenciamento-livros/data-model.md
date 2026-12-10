# Data Model: Gerenciamento de Livros

## Entidade Livro

Representa um registro do acervo da biblioteca.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---:|---|
| Id | int | Sim | Gerado pelo sistema; único; não pode ser alterado |
| Titulo | string | Sim | Não pode ser vazio ou conter somente espaços |
| Autor | string | Sim | Não pode ser vazio ou conter somente espaços |
| AnoPublicacao | int | Sim | Maior que zero e não superior ao ano atual |
| Disponivel | bool | Sim | Sem regra adicional nesta especificação |

## Regras de domínio

- O identificador é atribuído uma única vez no cadastro.
- Atualização não pode substituir o identificador.
- Título e autor são obrigatórios e não podem conter somente espaços.
- O ano de publicação deve estar entre `1` e o ano atual.
- A combinação título/autor é única, considerando diferenças de maiúsculas e minúsculas.
- Na atualização, o próprio livro é excluído da comparação de duplicidade.
- Operações sobre identificador inexistente produzem ausência de recurso.

## DTOs de aplicação

### CriarLivroDto

- `Titulo`: string
- `Autor`: string
- `AnoPublicacao`: int
- `Disponivel`: bool

### AtualizarLivroDto

- `Titulo`: string
- `Autor`: string
- `AnoPublicacao`: int
- `Disponivel`: bool

O identificador não pertence aos DTOs de entrada e não pode ser informado para alteração.

### LivroDto

- `Id`: int
- `Titulo`: string
- `Autor`: string
- `AnoPublicacao`: int
- `Disponivel`: bool

## Interface de repositório

`ILivroRepository` deve fornecer operações mínimas para:

- adicionar um livro;
- listar todos os livros;
- obter por identificador;
- atualizar um livro existente;
- excluir por identificador;
- localizar conflito pela combinação título/autor ignorando caixa.
