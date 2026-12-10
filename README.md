# Anonymous-H1


Questão 1

O Spec-Driven Development é um conceito universal, que independe da tecnologia, onde o objetivo é orientar por meio de especificações a inteligência artificial, ou agente de ia, o programa/sistema. Diferente do vibe coding, onde nele é só escrever um "prompt", por exemplo, "Faça uma tela de login", no SDD, escreve o que o sistema deve fazer, suas regras de negócio, entradas, saídas, contratos de API (ex.: OpenAPI/Swagger), modelos de dados e casos de borda,.
Duas vantagens desse método, é o poder de diminuir as alucinações da IA, onde quando não colocar regras bem definidas, a ia cria do próprio jeito dela, e também a Documentação e o entendimento claro do código criado, sem aquela de "A a criou, logo está certo.",ou, "Não sei o que a ia criou,o que o programa faz mas se funciona, tá ai.", já que foi tudo documentado e as tecnologias foram integradas desde o princípio do planejamento.

Questão 2

Constitution (/speckit-constitution): Define as regras inegociáveis do projeto (padrões de código, segurança, exigência de testes, restrições arquiteturais). Costuma ser criada uma vez por projeto e serve como guarda-chuva de governança para todas as etapas seguintes.   
Specify (/speckit-specify): Descreve o que construir e por que (histórias de usuário, requisitos funcionais, regras de negócio e critérios de aceitação), sem prender a discussão a frameworks ou bancos de dados. (No fluxo do Spec Kit, etapas intermediárias como clarificação e validação de checklist/consistência costumam apoiar o refinamento antes do plano.)   
Plan (/speckit-plan): Define como a especificação será atendida tecnicamente — stack, arquitetura, modelos de dados, integrações e contratos — respeitando tanto a especificação quanto a Constitution. 
Tasks (/speckit-tasks): Quebra o plano técnico em uma lista ordenada de tarefas acionáveis e com dependências explícitas (por exemplo: modelos antes de serviços, serviços antes de endpoints), permitindo avançar em incrementos pequenos e verificáveis.   
Implement (/speckit-implement): Executa as tarefas da lista em ordem de dependência, gerando código, integrando componentes e marcando o progresso com base no plano e na especificação aprovados.  

Por que definir princípios, requisitos e planejamento antes de gerar código?

Evita retrabalho e "deriva" arquitetural: Agentes de IA tendem a escolher padrões genéricos ou improvisar soluções se não houver limites claros. Corrigir uma decisão errada num documento de Plan ou Spec é muito mais barato do que refatorar dezenas de arquivos já gerados.  
Separa o problema da solução: Misturar requisitos de negócio com escolhas técnicas cedo demais costuma enviesar o produto. Definir o quê antes de como construir mantém o foco no valor entregue ao usuário e facilita o alinhamento com produto e QA.  
Reduz ambiguidades antes da execução: Lacunas nos requisitos viram suposições no código. Explicitar regras, exceções e critérios de aceitação antes da implementação torna o resultado mais previsível e testável.  
Garante consistência e rastreabilidade: Quando Constitution, Spec, Plan e Tasks estão alinhados, cada trecho de código gerado tem uma justificativa clara e pode ser conferido contra os princípios e requisitos originais.   

Questão 3

Responsabilidades de cada camada
Domínio: Contém as entidades, objetos de valor, regras de negócio centrais, invariantes e interfaces de repositório. Não depende de HTTP, banco de dados, filas ou frameworks externos.

Aplicação: Orquestra casos de uso e fluxos da aplicação. Coordena transações, valida permissões ou comandos de entrada, chama interfaces de repositório e serviços de domínio, e retorna resultados sem embutir regras de negócio profundas ou detalhes de transporte HTTP.

Infraestrutura: Implementa os detalhes técnicos e externos: bancos de dados, ORMs, implementação concreta dos repositórios, clientes HTTP de terceiros, mensageria, cache e autenticação externa. Depende do domínio para implementar suas interfaces/contratos.

Apresentação (API): Recebe requisições externas (REST, GraphQL, gRPC ou eventos), valida formatos de payload, traduz DTOs de entrada para comandos/queries da aplicação e converte respostas ou erros em status e formatos da API.

Como o SDD ajuda a IA a respeitar a arquitetura e o Repository Pattern

Regras arquiteturais na constituição / diretrizes: Você registra na especificação global do projeto que o domínio não importa frameworks ou bancos, que a API fala apenas com casos de uso da aplicação e que o acesso a dados passa por interfaces de repositório.

Contratos explícitos antes do código: Na etapa de especificação e plano técnico, você define as interfaces de repositório (métodos, parâmetros e tipos de retorno em termos do domínio) e separa onde fica a implementação concreta (infraestrutura).

Decomposição de tarefas por camada: Ao quebrar o trabalho em tarefas ordenadas, a IA cria primeiro modelos e interfaces do domínio, depois casos de uso da aplicação, em seguida implementações de repositório na infraestrutura e, por último, os endpoints da API.

Critérios de verificação e testes isolados: A especificação facilita exigir testes unitários para regras de domínio e testes de integração/mock para repositórios, impedindo que o código gerado acople lógica de negócio ao banco de dados.

# Biblioteca API

API REST para gerenciar livros de uma biblioteca (.NET 10, DDD simplificado, Repository Pattern).

## Pré-requisitos
- .NET 10 SDK

## Executar
dotnet build
dotnet run --project src/Biblioteca.API

A API fica em http://localhost:5207 e o contrato OpenAPI em /openapi/v1.json.

## Testes
dotnet test

## Endpoints
GET/POST /api/livros, GET/PUT/DELETE /api/livros/{id}

## Observações
Os dados ficam em memória e são perdidos ao reiniciar a aplicação.
