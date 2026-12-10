# Acervo Livraria Constitution

<!--
SYNC IMPACT REPORT
Version change: template placeholder -> 1.0.0
Modified principles: none -> I Simplicidade e Responsabilidade Única
none -> II Domain-Driven Design
none -> III Repository Pattern e Injeção de Dependência
none -> IV Validação de Regras de Negócio
none -> V Padronização HTTP e Documentação
Added sections: Restrições Arquiteturais; Fluxo de Desenvolvimento e Qualidade
Removed sections: none
Follow-up TODOs: TODO(RATIFICATION_DATE): informar a data original de ratificação desta constituição.
-->

## Core Principles

### I. Simplicidade e Responsabilidade Única

O código DEVE manter a menor complexidade necessária para resolver o problema. Cada módulo,
classe ou função DEVE possuir uma responsabilidade clara e não pode combinar políticas de
camadas distintas. Abstrações DEVEM ser introduzidas somente quando houver necessidade
concreta de reutilização ou substituição. Duplicação pequena é preferível a uma abstração
prematura sem domínio comprovado.

### II. Domain-Driven Design

O domínio da livraria DEVE ser modelado com linguagem ubíqua, Entidades, Objetos de Valor,
Agregados, Serviços de Domínio e Casos de Uso conforme a necessidade. Regras próprias do
negócio DEVEM permanecer no domínio e não podem depender de HTTP, banco de dados, framework
ou infraestrutura. Entidades e Agregados DEVEM proteger seus invariantes e expor comportamentos
intencionais; o vocabulário do código DEVE refletir o vocabulário acordado do projeto.

### III. Repository Pattern e Injeção de Dependência

O acesso a dados DEVE ser isolado por interfaces de Repositório definidas no domínio ou na
camada de aplicação. Implementações concretas de persistência DEVEM permanecer na infraestrutura.
Dependências DEVEM ser fornecidas por composição e injeção de dependência, sem instanciação direta
de serviços, repositórios ou clientes externos dentro das regras de aplicação.

### IV. Validação de Regras de Negócio

Toda entrada externa DEVE ser validada na borda da aplicação antes do processamento. As validações
específicas do domínio DEVEM ser executadas pelas Entidades, Objetos de Valor, Agregados ou
Serviços de Domínio e não podem ser delegadas apenas à infraestrutura ou à API. Falhas de validação
DEVEM ser explícitas, determinísticas e impedir a execução de operações inválidas.

### V. Padronização HTTP e Documentação

APIs HTTP DEVEM usar contratos consistentes para rotas, verbos, códigos de status, formatos de
corpo e mensagens de erro. Erros previsíveis DEVEM distinguir validação, ausência de recurso,
conflito, autenticação e autorização. Contratos públicos, endpoints, parâmetros, respostas e
exemplos de uso DEVEM ser documentados e mantidos sincronizados com a implementação.

## Restrições Arquiteturais

- A separação entre apresentação, aplicação, domínio e infraestrutura DEVE ser preservada.
- Dependências do domínio DEVEM apontar para abstrações e nunca para tecnologias externas.
- Configurações e credenciais não podem ser incorporadas ao código-fonte.
- Mudanças arquiteturais que reduzam separação, testabilidade ou clareza exigem justificativa
  explícita e atualização desta constituição quando forem governadas pelo projeto.

## Fluxo de Desenvolvimento e Qualidade

- Toda implementação DEVE cobrir o requisito solicitado sem adicionar funcionalidades fora do
  escopo.
- Regras de negócio DEVEM possuir testes que demonstram o comportamento válido e os principais
  casos inválidos.
- Integrações de infraestrutura DEVEM ser isoladas por interfaces para permitir testes substitutos.
- Revisões DEVEM verificar aderência aos princípios, nomenclatura de domínio e tratamento padronizado
  de erros antes da aprovação.
- A documentação diretamente relacionada a uma mudança DEVE ser atualizada junto à implementação.

## Governance

Esta constituição define os princípios obrigatórios do projeto Acervo Livraria e prevalece sobre
práticas locais. Emendas exigem descrição da mudança, justificativa, avaliação de compatibilidade
com o domínio e atualização desta constituição.

O versionamento segue SemVer: alterações MAJOR removem ou redefinem princípios de forma incompatível;
alterações MINOR adicionam princípios ou ampliam governança; alterações PATCH corrigem clareza,
gramática ou detalhes sem mudar o significado. Todas as revisões DEVEM verificar conformidade,
complexidade justificada e impacto em contratos, domínio e integração.

**Version**: 1.0.0 | **Ratified**: TODO(RATIFICATION_DATE): informar a data original de ratificação | **Last Amended**: 2026-12-09
