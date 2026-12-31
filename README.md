# BugHunter

Revisor de código com IA que varre repositórios cadastrados, encontra
defeitos, confere o código contra a documentação e só corrige com
aprovação humana e prova de teste.

## O que ele faz

- Cadastra repositórios por URL e varre automaticamente por agenda.
- Lê o código sozinho, quebra em trechos e indexa por significado
  com embeddings locais (`bge-m3`) no Qdrant.
- Mantém base de conhecimento configurável em
  `base-conhecimento/documentos` e `base-conhecimento/sites`
  (PDF, DOCX, XLSX, Markdown e HTML).
- Caça defeitos em três camadas: regras determinísticas com Roslyn
  (catálogo de 15 regras), modelo local varrendo em volume e modelo
  julgador confirmando suspeitas, e conferência contra a documentação
  citando código e regra.
- Ferramentas MCP de investigação: busca semântica, leitura numerada
  e análise determinística, somente leitura.
- Achados com bandeira: vermelho não analisado, amarelo warning com
  motivo e prazo, verde corrigido somente com prova.
- Login JWT com claims de identidade, papel e repositórios permitidos.
- Guardrails: segredo mascarado antes de indexar ou chamar modelo e
  filtro de permissão na busca.
- Correção somente com aprovação do desenvolvedor; teste reprovado
  mantém o achado vermelho.
- Cache isolado por repositório, revisão e usuário; contador de
  custo por chamada de modelo; avaliação de precisão e cobertura
  contra gabarito de defeitos conhecidos.
- Painel web com fila por bandeira e análise ao vivo via SSE.
- Exportação SARIF 2.1.0 para GitHub e Azure DevOps.

## Arquitetura

Monólito modular com Clean Architecture, C# e .NET 10:

- `src/BugHunter.Domain` — regras puras: achado, bandeiras, ficha de
  repositório vigiado e trechos.
- `src/BugHunter.Application` — casos de uso e portas.
- `src/BugHunter.Infrastructure` — adaptadores por capacidade:
  persistência SQLite/EF Core, ingestão, vetores, análise,
  investigação, segurança, varredura, correção, custo, avaliação
  e entrega.
- `src/BugHunter.Api` — painel web e streaming SSE.
- `src/BugHunter.Worker` — ronda automática em segundo plano.
- `src/BugHunter.McpServer` — ferramentas MCP de investigação.
- `tests/` — testes espelhando a estrutura de produção.

Dependências apontam somente para dentro, guardadas por teste de
arquitetura. SQLite é a fonte transacional; Qdrant guarda vetores.

## Pré-requisitos

- .NET 10 SDK
- Ollama local com `phi3:mini` e `bge-m3`
- Qdrant local na porta 6333
- Docker, opcional, para empacotar a API

Tudo gratuito e local. Modelo pago é apenas configuração opcional do
papel julgador, com chave em variável de ambiente, nunca no código.

## Como rodar

```powershell
dotnet build BugHunter.sln
dotnet test BugHunter.sln
dotnet run --project src\BugHunter.Api