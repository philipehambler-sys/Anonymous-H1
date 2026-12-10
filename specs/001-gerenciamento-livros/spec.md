# Feature Specification: Gerenciamento de Livros

**Feature Branch**: `001-gerenciamento-livros`

**Created**: 2026-12-09

**Status**: Draft

**Input**: User description: "Desenvolva um sistema de gerenciamento de livros de uma biblioteca. Considere todos os atributos, operações e regras de negócio abaixo. Defina requisitos funcionais, histórias de usuário e critérios de aceitação. Não inclua empréstimos, usuários ou autenticação."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cadastrar livro (Priority: P1)

Como responsável pela biblioteca, quero cadastrar um livro para que ele passe a integrar o acervo.

**Why this priority**: Sem livros cadastrados, as demais operações não possuem dados sobre os quais atuar.

**Independent Test**: Pode ser testado cadastrando um livro válido e verificando os dados retornados e armazenados.

**Acceptance Scenarios**:

1. **Given** que não existe livro com o mesmo título e autor, **When** um livro válido é cadastrado, **Then** o sistema retorna 201 Created e gera um identificador numérico único.
2. **Given** que já existe livro com o mesmo título e autor, ignorando diferenças de maiúsculas e minúsculas, **When** um novo livro é cadastrado, **Then** o sistema retorna 409 Conflict e não cria registro.
3. **Given** que o título ou autor contém somente espaços, **When** o cadastro é solicitado, **Then** o sistema retorna 400 Bad Request e não cria registro.
4. **Given** que o ano de publicação é menor ou igual a zero ou maior que o ano atual, **When** o cadastro é solicitado, **Then** o sistema retorna 400 Bad Request e não cria registro.

---

### User Story 2 - Consultar livros (Priority: P1)

Como responsável pela biblioteca, quero listar todos os livros e consultar um livro pelo identificador para localizar informações do acervo.

**Why this priority**: Consulta e listagem permitem verificar rapidamente o conteúdo disponível da biblioteca.

**Independent Test**: Pode ser testado com acervo vazio, acervo populado e identificadores existentes ou inexistentes.

**Acceptance Scenarios**:

1. **Given** que existem livros cadastrados, **When** a listagem é solicitada, **Then** o sistema retorna 200 OK com todos os livros.
2. **Given** que não existem livros cadastrados, **When** a listagem é solicitada, **Then** o sistema retorna 200 OK com uma lista vazia.
3. **Given** que existe um livro com o identificador informado, **When** a consulta é solicitada, **Then** o sistema retorna 200 OK com os dados do livro.
4. **Given** que não existe livro com o identificador informado, **When** a consulta é solicitada, **Then** o sistema retorna 404 Not Found.

---

### User Story 3 - Atualizar livro (Priority: P2)

Como responsável pela biblioteca, quero atualizar os dados de um livro existente sem alterar seu identificador.

**Why this priority**: Permite corrigir ou complementar os dados do acervo conforme necessário.

**Independent Test**: Pode ser testado atualizando um livro válido e exercitando cada regra de validação e duplicidade.

**Acceptance Scenarios**:

1. **Given** que existe um livro com dados válidos e sem conflito de título e autor, **When** a atualização é solicitada, **Then** o sistema retorna 204 No Content e mantém o identificador original.
2. **Given** que o identificador informado não existe, **When** a atualização é solicitada, **Then** o sistema retorna 404 Not Found.
3. **Given** que a atualização usa título ou autor composto somente por espaços, **When** a solicitação é processada, **Then** o sistema retorna 400 Bad Request e mantém os dados anteriores.
4. **Given** que o ano atualizado é inválido, **When** a solicitação é processada, **Then** o sistema retorna 400 Bad Request e mantém os dados anteriores.
5. **Given** que a atualização coincide com outro livro pelo título e autor, ignorando diferenças de maiúsculas e minúsculas, **When** a solicitação é processada, **Then** o sistema retorna 409 Conflict e mantém os dados anteriores.

---

### User Story 4 - Excluir livro (Priority: P3)

Como responsável pela biblioteca, quero excluir um livro existente para remover registros incorretos ou desatualizados.

**Why this priority**: Completa o ciclo de manutenção do acervo, embora dependa dos dados já cadastrados.

**Independent Test**: Pode ser testado excluindo um livro existente e tentando consultá-lo novamente.

**Acceptance Scenarios**:

1. **Given** que existe um livro com o identificador informado, **When** a exclusão é solicitada, **Then** o sistema retorna 204 No Content e o livro não pode mais ser consultado.
2. **Given** que não existe livro com o identificador informado, **When** a exclusão é solicitada, **Then** o sistema retorna 404 Not Found.

---

### Edge Cases

- Cadastro ou atualização com título ou autor contendo espaços no início, no final ou entre palavras somente de espaço.
- Cadastro ou atualização com ano zero, ano negativo ou ano futuro.
- Tentativa de atualizar um livro existente para combinar com o título e autor de outro livro, independentemente de caixa.
- Consulta, atualização ou exclusão com identificador inexistente.
- Comparação de duplicidade em atualização: o próprio livro não deve ser considerado duplicado.
- Identificador enviado na atualização não deve substituir ou modificar o identificador existente.
- Listagem sem livros cadastrados.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema DEVE cadastrar livros contendo título, autor, ano de publicação e disponibilidade.
- **FR-002**: O sistema DEVE gerar automaticamente o identificador inteiro único de cada livro no cadastro.
- **FR-003**: O sistema DEVE preservar o identificador de um livro durante toda atualização.
- **FR-004**: O sistema DEVE impedir que uma atualização altere o identificador original.
- **FR-005**: O sistema DEVE rejeitar cadastro ou atualização em que título ou autor seja vazio ou contenha somente espaços.
- **FR-006**: O sistema DEVE rejeitar cadastro ou atualização em que o ano de publicação seja menor ou igual a zero.
- **FR-007**: O sistema DEVE rejeitar cadastro ou atualização em que o ano de publicação seja superior ao ano corrente.
- **FR-008**: O sistema DEVE considerar título e autor como duplicados quando forem iguais ignorando maiúsculas e minúsculas.
- **FR-009**: O sistema DEVE impedir cadastro de título e autor já existentes em conjunto.
- **FR-010**: O sistema DEVE impedir atualização que produza combinação de título e autor já existente em outro livro.
- **FR-011**: O sistema DEVE listar todos os livros cadastrados e retornar uma lista vazia quando não houver registros.
- **FR-012**: O sistema DEVE consultar um livro pelo identificador.
- **FR-013**: O sistema DEVE atualizar todos os dados informados de um livro existente, exceto seu identificador.
- **FR-014**: O sistema DEVE excluir um livro pelo identificador.
- **FR-015**: O sistema DEVE retornar 400 Bad Request para dados inválidos.
- **FR-016**: O sistema DEVE retornar 404 Not Found quando consulta, atualização ou exclusão apontar para livro inexistente.
- **FR-017**: O sistema DEVE retornar 409 Conflict para tentativa de duplicidade.
- **FR-018**: O sistema DEVE retornar 201 Created no cadastro bem-sucedido.
- **FR-019**: O sistema DEVE retornar 204 No Content em atualização ou exclusão bem-sucedida.
- **FR-020**: O sistema DEVE retornar 200 OK na listagem e na consulta bem-sucedidas.

### Key Entities *(include if feature involves data)*

- **Livro**: Registro do acervo. Possui Id inteiro e único, Titulo obrigatório, Autor obrigatório, AnoPublicacao válido e Disponivel booleano.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos cadastros válidos criam exatamente um registro com identificador único.
- **SC-002**: 100% das tentativas inválidas são rejeitadas por dados inválidos, duplicidade ou inexistência no status HTTP previsto.
- **SC-003**: 100% das atualizações preservam o identificador original do livro.
- **SC-004**: Uma listagem vazia é apresentada como resultado bem-sucedido com lista vazia em todos os cenários sem registros.
- **SC-005**: Pelo menos uma execução bem-sucedida de cada operação cobre seu respectivo cenário de uso do cadastro até a exclusão.
- **SC-006**: A comparação de duplicidade distingue corretamente título e autor com diferenças apenas de maiúsculas e minúsculas.

## Assumptions

- O campo Disponivel é informado ou mantido conforme o modelo do livro; a especificação não define uma regra adicional além do atributo booleano.
- O ano atual é obtido do calendário vigente no momento da operação.
- O sistema não inclui empréstimos, usuários, perfis, autorização ou autenticação.
- A persistência dos livros dura conforme o ambiente de execução da solução e não inclui regras de migração ou retenção.
- Espaços presentes no início ou fim de título e autor podem ser considerados desnecessários, mas os dados exatos de apresentação não foram definidos.
