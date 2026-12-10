# Tasks: Gerenciamento de Livros

**Input**: Design documents from `/specs/001-gerenciamento-livros/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md and contracts/

**Tests**: Testes automatizados são obrigatórios para o domínio e os casos de uso.
Os projetos xUnit cobrirão validações de negócio, duplicidade, identificador,
listagem vazia e mapeamento dos resultados HTTP.

**Organization**: Tasks are grouped by user story to enable independent implementation and testing.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: The user story this task belongs to
- Include an exact file path in each task description

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Initialize the .NET 10 solution and requested projects

- [X] T001 Create `Biblioteca.sln` and the project directories
  `src/Biblioteca.API`, `src/Biblioteca.Application`,
  `src/Biblioteca.Domain`, and `src/Biblioteca.Infrastructure`
- [X] T002 Create `src/Biblioteca.Domain/Biblioteca.Domain.csproj`
- [X] T003 Create `src/Biblioteca.Application/Biblioteca.Application.csproj`
  and add a project reference to Domain
- [X] T004 Create `src/Biblioteca.Infrastructure/Biblioteca.Infrastructure.csproj`
  and add a project reference to Domain
- [X] T005 Create `src/Biblioteca.API/Biblioteca.API.csproj`, add project references
  to Application and Infrastructure, and add all projects to `Biblioteca.sln`
- [X] T006 Configure Controllers, JSON, OpenAPI and dependency injection in
  `src/Biblioteca.API/Program.cs`
- [X] T007 [P] Create `tests/Biblioteca.Domain.Tests/Biblioteca.Domain.Tests.csproj`
  as an xUnit project and add a project reference to Domain
- [X] T008 [P] Create
  `tests/Biblioteca.Application.Tests/Biblioteca.Application.Tests.csproj`
  as an xUnit project and add project references to Application and Domain
- [X] T009 Add both test projects to `Biblioteca.sln`

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Create the domain, repository contract, DTOs and in-memory store

**Warning**: No user story work may begin until this phase is complete

- [X] T010 [P] Implement `Livro` in `src/Biblioteca.Domain/Entities/Livro.cs`
  with `data-model.md#Livro.Id`, `data-model.md#Livro.Titulo`,
  `data-model.md#Livro.Autor`, `data-model.md#Livro.AnoPublicacao`,
  and `data-model.md#Livro.Disponivel`
- [X] T011 [P] Implement `ILivroRepository` in
  `src/Biblioteca.Domain/Repositories/ILivroRepository.cs`
- [X] T012 [P] Create `CriarLivroDto`, `AtualizarLivroDto`, and `LivroDto`
  under `src/Biblioteca.Application/DTOs/`
- [X] T013 Implement the singleton in-memory `LivroRepository` using `List<Livro>`
  in `src/Biblioteca.Infrastructure/Repositories/LivroRepository.cs`
- [X] T014 Register `ILivroRepository` and `LivroRepository` in
  `src/Biblioteca.API/Program.cs`
- [X] T015 Implement application result/error types and `LivroService` orchestration
  in `src/Biblioteca.Application/Services/LivroService.cs`

**Checkpoint**: Foundation ready; user story implementation can begin

---

## Phase 3: User Story 1 - Cadastrar livro (Priority: P1) MVP

**Goal**: Create a valid book with an automatic unique identifier

**Independent Test**: xUnit tests cover valid creation, title/author/year
validation, case-insensitive duplication and HTTP 201, 400 and 409

- [X] T016 [P] [US1] Add Domain xUnit tests in
  `tests/Biblioteca.Domain.Tests/LivroTests.cs` for title and author
  containing only spaces and publication year equal to zero or greater than
  the current year
- [X] T017 [P] [US1] Add Application xUnit tests in
  `tests/Biblioteca.Application.Tests/LivroServiceTests.cs` for validation
  failures mapped to 400 and case-insensitive title/author duplication
  mapped to 409
- [X] T018 [P] [US1] Add Application xUnit tests in
  `tests/Biblioteca.Application.Tests/LivroServiceTests.cs` for successful
  creation mapped to 201 and automatic generation of a unique
  `data-model.md#Livro.Id`
- [X] T019 [US1] Implement creation validation for
  `data-model.md#CriarLivroDto.Titulo`,
  `data-model.md#CriarLivroDto.Autor`,
  `data-model.md#CriarLivroDto.AnoPublicacao`, and
  `data-model.md#CriarLivroDto.Disponivel`
  in `src/Biblioteca.Application/Services/LivroService.cs`
- [X] T020 [US1] Implement automatic unique-ID assignment and case-insensitive
  title/author duplication in
  `src/Biblioteca.Infrastructure/Repositories/LivroRepository.cs`,
  constrained by `data-model.md#Livro.Id` and
  `data-model.md#Regras-de-domínio`
- [X] T021 [US1] Implement `POST /api/livros` in
  `src/Biblioteca.API/Controllers/LivrosController.cs`, mapping success to 201,
  validation errors to 400 and duplication to 409

**Checkpoint**: User Story 1 is functional and independently testable

---

## Phase 4: User Story 2 - Consultar livros (Priority: P1)

**Goal**: List all books and retrieve a book by identifier

**Independent Test**: xUnit tests cover empty listing and lookup with existing
and nonexistent identifiers, mapped to HTTP 200 and 404

- [X] T022 [P] [US2] Add Application xUnit tests in
  `tests/Biblioteca.Application.Tests/LivroServiceTests.cs` for HTTP 200
  on empty listing and for lookup of existing and nonexistent
  `data-model.md#Livro.Id`
- [X] T023 [P] [US2] Implement list and lookup operations in
  `src/Biblioteca.Application/Services/LivroService.cs`
- [X] T024 [P] [US2] Implement `GET /api/livros` in
  `src/Biblioteca.API/Controllers/LivrosController.cs`
- [X] T025 [US2] Implement `GET /api/livros/{id}` in
  `src/Biblioteca.API/Controllers/LivrosController.cs`, mapping success to 200
  and missing `data-model.md#Livro.Id` to 404

**Checkpoint**: User Stories 1 and 2 are functional and independently testable

---

## Phase 5: User Story 3 - Atualizar livro (Priority: P2)

**Goal**: Update an existing book while preserving its identifier

**Independent Test**: xUnit tests cover preserved IDs, invalid updates, duplicate
title/author pairs and nonexistent books mapped to 204, 400, 409 and 404

- [X] T026 [P] [US3] Add Domain xUnit tests in
  `tests/Biblioteca.Domain.Tests/LivroTests.cs` for preservation of
  `data-model.md#Livro.Id` during update
- [X] T027 [P] [US3] Add Application xUnit tests in
  `tests/Biblioteca.Application.Tests/LivroServiceTests.cs` for update
  validation mapped to 400, case-insensitive duplication with another book
  mapped to 409, nonexistent books mapped to 404, and success mapped to 204
- [X] T028 [US3] Implement update validation for
  `data-model.md#AtualizarLivroDto.Titulo`,
  `data-model.md#AtualizarLivroDto.Autor`,
  `data-model.md#AtualizarLivroDto.AnoPublicacao`, and
  `data-model.md#AtualizarLivroDto.Disponivel` in
  `src/Biblioteca.Application/Services/LivroService.cs`
- [X] T029 [US3] Implement immutable-ID updates and duplicate checks excluding
  the current book in
  `src/Biblioteca.Infrastructure/Repositories/LivroRepository.cs`,
  constrained by `data-model.md#Livro.Id` and
  `data-model.md#Regras-de-domínio`
- [X] T030 [US3] Implement `PUT /api/livros/{id}` in
  `src/Biblioteca.API/Controllers/LivrosController.cs`, mapping success to 204,
  invalid data to 400, missing books to 404 and conflicts to 409

**Checkpoint**: User Story 3 preserves identifiers and rejects invalid updates

---

## Phase 6: User Story 4 - Excluir livro (Priority: P3)

**Goal**: Delete an existing book or report that the identifier does not exist

**Independent Test**: xUnit tests cover deletion success mapped to 204 and
nonexistent `data-model.md#Livro.Id` mapped to 404

- [X] T031 [P] [US4] Add Application xUnit tests in
  `tests/Biblioteca.Application.Tests/LivroServiceTests.cs` for deletion
  success mapped to 204 and nonexistent
  `data-model.md#Livro.Id` mapped to 404
- [X] T032 [US4] Implement deletion of an existing
  `data-model.md#Livro.Id` and not-found behavior in
  `src/Biblioteca.Infrastructure/Repositories/LivroRepository.cs`
- [X] T033 [US4] Implement deletion orchestration in
  `src/Biblioteca.Application/Services/LivroService.cs`
- [X] T034 [US4] Implement `DELETE /api/livros/{id}` in
  `src/Biblioteca.API/Controllers/LivrosController.cs`, mapping success to 204
  and missing books to 404

**Checkpoint**: All four user stories are independently functional

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Align OpenAPI, startup configuration and final HTTP behavior

- [X] T035 [P] Configure OpenAPI documentation for all endpoints in
  `src/Biblioteca.API/Program.cs`
- [X] T036 [P] Ensure DTO and HTTP response shapes match
  `specs/001-gerenciamento-livros/contracts/openapi.yaml`
- [X] T037 [P] Keep application and domain projects free of HTTP and infrastructure
  dependencies
- [X] T038 Run `dotnet restore` and `dotnet build Biblioteca.sln`
- [X] T039 Run automated Domain tests with
  `dotnet test tests/Biblioteca.Domain.Tests/Biblioteca.Domain.Tests.csproj`
- [X] T040 Run automated Application tests with
  `dotnet test tests/Biblioteca.Application.Tests/Biblioteca.Application.Tests.csproj`
- [X] T041 Compare automated HTTP result coverage with
  `specs/001-gerenciamento-livros/contracts/openapi.yaml`

---

## Dependencies & Execution Order

### Phase Dependencies

- Setup: no dependencies
- Foundational: depends on Setup and blocks all user stories
- User stories: depend on Foundational completion
- Polish: depends on all selected user stories

### User Story Dependencies

- **US1**: Independent after Foundational
- **US2**: Independent after Foundational
- **US3**: Independent after Foundational
- **US4**: Independent after Foundational

### Within Each User Story

- Tests precede implementation
- Domain and application foundations precede Controllers
- Services precede endpoints
- Core behavior precedes HTTP status mapping
- Each story should stop at an independently validated checkpoint

---

## Parallel Execution Examples

### User Story 1

- T016, T017 and T018 can proceed in parallel; T019–T021 follow the tests

### User Story 2

- T022 can precede T023–T025

### User Story 3

- T026 and T027 can proceed in parallel; T028–T030 follow the tests

### User Story 4

- T031 precedes T032–T034

---

## Implementation Strategy

### MVP First

1. Complete Setup
2. Complete Foundational
3. Complete tests and implementation for US1
4. Stop and verify the creation flow independently

### Incremental Delivery

1. Setup and Foundational establish the architecture
2. Add US1 as the MVP
3. Add US2 for list and lookup
4. Add US3 for update
5. Add US4 for deletion
6. Finish automated test and OpenAPI validation
