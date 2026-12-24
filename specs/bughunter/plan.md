# Plano de construção do BugHunter

## Arquitetura e projetos

Construir um monólito modular local em C#/.NET 10, com limites de Clean Architecture e composição única. Os projetos de produto são:

| Projeto | Responsabilidade | Dependências permitidas |
|---|---|---|
| `BugHunter.Domain` | Entidades, value objects, regras e invariantes do domínio | Nenhum projeto externo da solução |
| `BugHunter.Application` | Casos de uso, políticas, contratos/portas e orquestração | `Domain` |
| `BugHunter.Infrastructure` | Persistência SQLite, índice vetorial Qdrant local, parsers, Ollama e integrações de repositório | `Application`, `Domain` e bibliotecas externas |
| `BugHunter.Api` | API HTTP, JWT/permissões, painel web, endpoints e SSE; ponto de composição web | `Application`, `Infrastructure` |
| `BugHunter.Worker` | Agendas, detecção de mudanças, fila e execução de varreduras; ponto de composição de background | `Application`, `Infrastructure` |
| `BugHunter.McpServer` | Ferramentas MCP locais para consultar e operar capacidades explicitamente autorizadas | `Application`, `Infrastructure` |

`Domain` não conhece os demais projetos. `Application` define as portas consumidas pelos casos de uso; `Infrastructure` as implementa. Api, Worker e McpServer são pontos de entrada e não são referenciados por camadas internas. Compartilhar um banco local não torna um projeto dependência de outro.

Adicionar projetos de teste correspondentes (Domain, Application, Infrastructure e Api), testes de integração dos fluxos completos e um projeto de evals. As dependências de teste podem apontar para o projeto sob teste, nunca devem introduzir uma dependência inversa em produção.

## Persistência e componentes locais

- **SQLite:** fonte transacional para repositórios/fontes cadastrados, agendas, execuções, achados, evidências/metadados, triagem e auditoria, aprovações, correções, evals e uso de modelos. Usar migrações versionadas e transações para estado que precisa ser consistente.
- **Qdrant local:** índice vetorial para recuperação de trechos da base de conhecimento. Cada vetor deve manter vínculo com documento, versão capturada, localizador e trecho mascarado. SQLite continua sendo fonte de verdade de metadados e estado.
- **Contador compartilhado:** um serviço de Application com porta persistente em SQLite, usado por ambas as integrações Ollama. Registrar cada tentativa/call, modelo, execução, tokens disponíveis ou estimados e resultado. Verificar limite atomicamente antes de iniciar chamada e sincronizar consumo entre Worker, API e outros pontos de entrada.
- **Cache isolado:** cachear análises e respostas com chave contendo repositório, revisão e usuário, no mínimo, e validade configurável. Nunca servir resultado de usuário ou revisão diferentes; registrar hit, miss e invalidação. O cache não substitui evidências citáveis nem pode contornar permissões.
- **Ollama:** configurar dois modelos locais com papéis separados: modelo econômico para varredura ampla e modelo mais forte para julgamento. Os nomes/modelos são configuração local, não pressupostos de rede nem dependências pagas.
- **Base de conhecimento:** armazenar dentro do BugHunter em `base-conhecimento/documentos` e `base-conhecimento/sites`. Os endereços de ambas as pastas devem ser configuráveis fora do código. Indexar os documentos pelo Qdrant local e manter seus metadados/localizadores no SQLite.
- **Documentos de exemplo:** na Fase 2, criar cenários controlados e não sensíveis para PDF, DOCX, XLSX, Markdown e site local/configurado, com conteúdo citável e resultado esperado. Os cenários devem divergir de propósito dos repositórios de validação, para validar a detecção bilateral de divergência. Não usar fontes externas não autorizadas como fixture.
- **Alvos de validação:** evals cobrem os cinco repositórios listados na especificação. A seleção de arquivos de avaliação deve rejeitar artefatos de reset das Releases antes de qualquer download ou análise.
- **Configuração e segredos:** segredos e chave de assinatura JWT ficam fora do código e dos fixtures; documentação explica configuração local segura sem publicar valores secretos.

## Fases de construção

1. **Fase 1 Especificação e fundação:** aprovar e manter SDD, criar solução/projetos, validar fronteiras, configurar SQLite/migrações e logging explícito.
2. **Fase 2 Ingestão de repositórios e base de conhecimento:** ingerir código e documentos; criar cenários controlados de PDF, DOCX, XLSX, Markdown e site que divergem de propósito dos repositórios de validação; mascarar segredos, preservar localizadores e indexar/recuperar conteúdo pela base em `base-conhecimento/documentos` e `base-conhecimento/sites`, configuradas por endereços fora do código.
3. **Fase 3 Análise com MCP e Roslyn:** implementar verificações estáticas determinísticas com Roslyn e ferramentas MCP para buscar chamadores, ler contexto ao redor de trechos e executar análise estática que confirme ou descarte suspeitas, sempre com resultado citável.
4. **Fase 4 Autenticação, guardrails e triagem:** implementar login/JWT com claims e validade curta, autorização por papel e acesso a repositórios/bases, proteção de segredos, validade da bandeira amarela, auditoria, gravidade e confiança separados e fila de revisão.
5. **Fase 5 Varredura automática e correção aprovada:** oferecer cadastro/gestão de repositórios e fontes, agenda e detecção de mudanças, histórico de execuções e fluxo de proposta/aprovação/aplicação de correção com prova de teste.
6. **Fase 6 Modelos, cache, custo e avaliação:** integrar os modelos locais econômico e julgador, cache isolado por repositório/revisão/usuário com validade configurável, contador compartilhado e evals dos cinco alvos de validação, custo, qualidade e citações.
7. **Fase 7 Painel e entrega:** concluir o painel web, streaming SSE, fila de execução, empacotamento/orquestração Docker local, exportação SARIF, evals end-to-end e documentação operacional final detalhada.

Cada fase só começa após os critérios e evidências da fase anterior serem verificados. A sequência e o escopo são orientadores fixos; decisões abertas de implementação que mudem comportamento ou segurança devem ser submetidas ao desenvolvedor com opções e consequências.
