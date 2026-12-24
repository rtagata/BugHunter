# Especificação do BugHunter

## Objetivo e convenções

O BugHunter é um revisor local de código com IA, implementado em C#/.NET 10. Ele monitora repositórios cadastrados, identifica bugs e divergências contra conhecimento configurado pelo desenvolvedor, apresenta achados com evidência, e só propõe/aplica correções sob controle humano. Os requisitos abaixo são verificáveis por testes automatizados ou demonstração reproduzível.

Os termos **deve** e **não deve** são normativos. A triagem usa as bandeiras vermelho, amarelo e verde. Elas representam a decisão do desenvolvedor e não uma classificação autônoma do modelo.

## Requisitos funcionais

### Cadastro e varredura

- **RF-01 — Cadastro:** o desenvolvedor deve poder cadastrar, consultar, atualizar, pausar e remover repositórios monitorados. Cada cadastro deve registrar uma origem, configuração de agenda e estado de monitoramento.
- **RF-02 — Varredura por agenda:** para cada repositório ativo, o Worker deve iniciar varreduras conforme a agenda configurada e registrar início, término, estado e identificador da execução.
- **RF-03 — Varredura por mudança:** o sistema deve iniciar uma varredura quando detectar uma mudança elegível no repositório, sem exigir aguardar a próxima execução agendada. Mudanças simultâneas devem ser deduplicadas ou serializadas por repositório.
- **RF-04 — Segurança da origem:** a varredura deve operar apenas sobre uma origem cadastrada e autorizada. Falhas de acesso devem ser registradas como falha da execução, sem produzir resultado com aparência de sucesso.
- **RF-05 — Exclusão dos alvos de avaliação:** os cinco repositórios públicos de validação abaixo devem poder ser cadastrados como alvos de avaliação. O zip de reset de qualquer Release desses alvos nunca será baixado, descompactado, analisado ou indexado; a suíte deve verificar essa exclusão.
  - `BugHunter-Alvo-DotNet-Pagamentos`
  - `BugHunter-Alvo-DotNet-CalculoFinanceiro`
  - `BugHunter-Alvo-DotNet-ApiSeguranca`
  - `BugHunter-Alvo-Python-Pagamentos`
  - `BugHunter-Alvo-Python-ApiSeguranca`

### Ingestão de código e conhecimento

- **RF-06 — Ingestão de código:** cada execução deve coletar arquivos de código suportados e metadados suficientes para citar caminho, revisão e linhas/trechos. Arquivos binários, artefatos gerados, segredos e itens explicitamente excluídos não devem ser enviados ao modelo nem indexados.
- **RF-07 — Fontes de conhecimento:** a base de conhecimento deve ficar armazenada dentro do BugHunter em `base-conhecimento/documentos` e `base-conhecimento/sites`. O desenvolvedor deve poder configurar os endereços dessas pastas fora do código e adicionar/remover fontes locais ou sites configurados. Os formatos aceitos são PDF, DOCX, XLSX e Markdown, além de páginas de sites. Na Fase 2, a suíte deve criar cenários controlados e citáveis de cada formato; o conteúdo deve divergir de propósito dos repositórios de validação para avaliar detecção de divergência, sem conter segredos reais.
- **RF-08 — Ingestão rastreável:** para cada trecho indexado, o sistema deve preservar origem e localização citável (arquivo e página, planilha e célula/intervalo, seção/linha Markdown, ou URL e seção da página, conforme aplicável). Conteúdo sem origem rastreável não pode fundamentar achados.
- **RF-09 — Máscara de segredos:** antes de persistir, indexar ou enviar conteúdo a qualquer modelo, o sistema deve detectar e mascarar segredos compatíveis com os detectores configurados. Testes com valores-canário devem provar que o valor original não aparece em banco, índice, prompt, log ou resultado.
- **RF-10 — Sites:** a ingestão de páginas deve se limitar a URLs configuradas e a tipos de conteúdo suportados, registrar URL e data de captura, e falhar explicitamente quando uma fonte não puder ser lida. Não deve seguir para hosts não autorizados por redirecionamento.

### Análise e fundamentação

- **RF-11 — Verificações determinísticas:** a varredura deve executar verificações determinísticas disponíveis para as linguagens suportadas, incluindo regras estáticas e verificações de consistência reproduzíveis. Cada resultado deve identificar regra, localização e evidência.
- **RF-12 — Modelo de varredura:** um modelo local econômico via Ollama deve revisar o código elegível e sugerir possíveis bugs com localização e evidência. A execução deve registrar modelo/configuração utilizados e distinguir sugestão de achado confirmado.
- **RF-13 — Modelo de julgamento:** um segundo modelo local, mais forte, via Ollama deve julgar as sugestões e sua evidência antes de apresentá-las como achados. Não pode transformar hipótese sem prova em achado confirmado nem inventar citações.
- **RF-14 — Divergência documental:** o sistema deve comparar comportamento relevante do código com o conhecimento indexado e reportar divergência somente quando apresentar citação do código e citação da fonte documental, com o raciocínio que conecta os dois trechos.
- **RF-15 — Citações verificáveis:** toda conclusão apresentada deve permitir abrir ou localizar a evidência citada no snapshot analisado e, quando aplicável, na versão capturada da fonte de conhecimento. Citações inexistentes ou fora do conteúdo capturado invalidam o resultado.
- **RF-16 — Deduplicação e estado:** cada achado deve possuir impressão digital estável, derivada de propriedades que identifiquem o mesmo problema sem depender da execução. Varreduras repetidas devem reutilizar essa identidade e atualizar histórico/evidências, sem criar duplicatas do mesmo achado; evidências de execuções anteriores não podem ser apagadas.

### Triagem, identidade e painel

- **RF-17 — Bandeiras humanas:** o desenvolvedor deve poder atribuir ou alterar a bandeira vermelho, amarelo ou verde. A bandeira deve permanecer inalterada por nova varredura, modelo, ingestão ou automação, salvo ação explícita do desenvolvedor.
- **RF-18 — Bandeira amarela:** amarelo exige motivo e prazo de validade informados pelo desenvolvedor. Ao expirar, o achado deve voltar à fila de revisão, sem automação mudar a decisão para vermelho ou verde. Cada alteração de bandeira deve registrar autor autenticado, valor anterior, novo valor, motivo quando aplicável, prazo e horário.
- **RF-19 — Login e JWT:** um endpoint de login deve conferir a credencial apresentada e emitir JWT assinado pelo BugHunter com claims de identidade, papel e acesso permitido a repositórios e bases de conhecimento. O token deve ter validade curta e a chave de assinatura deve ser configurada fora do código. Credenciais inválidas, tokens inválidos/expirados ou acesso não autorizado devem ser rejeitados.
- **RF-20 — Permissões:** endpoints e ações devem exigir permissões explícitas. A autorização deve ser testada para leitura, configuração/gestão de fontes e repositórios, triagem e aprovação de correção; ausência de permissão nunca deve resultar em sucesso.
- **RF-21 — Painel web:** o desenvolvedor deve poder consultar repositórios, execuções, achados, evidências, bandeiras e histórico no painel servido pela API.
- **RF-22 — Streaming SSE:** o painel web deve receber progresso e resultados de uma execução em andamento por Server-Sent Events. Eventos devem incluir identificador da execução e tipo; encerramento e falha devem ser explícitos, e clientes desconectados não devem alterar o estado da execução.

### Correção, custo e exportação

- **RF-23 — Correção aprovada:** para um achado selecionado, o sistema pode preparar uma proposta de correção isolada e apresentar seu diff. Não pode modificar a origem antes de uma aprovação explícita vinculada à proposta.
- **RF-24 — Prova da correção:** depois da aprovação e aplicação, o sistema deve executar a prova de teste configurada, guardar comando/resultado e marcar a correção como comprovada somente se os testes passarem. Falha ou prova não executada deve ser apresentada como tal.
- **RF-25 — Contador de uso:** todas as chamadas aos dois modelos devem debitar um contador compartilhado, persistente e consistente, com execução, modelo, quantidade conhecida/estimada de tokens e status. Limites configurados devem interromper chamadas adicionais antes de exceder o orçamento local definido; contagens desconhecidas devem ser identificadas como estimativas.
- **RF-26 — SARIF:** o desenvolvedor deve poder exportar achados em SARIF válido, preservando regra, severidade técnica quando disponível, localização, mensagem e referências/evidências. Bandeira humana deve ser representada sem confundi-la com severidade automática.
- **RF-27 — Transparência de custo:** a interface e os registros de execução devem mostrar consumo e estimativas por varredura e por modelo. Nenhum dado deve ser transmitido para faturamento ou telemetria de terceiros.

### Avaliação

- **RF-28 — Evals dos alvos de validação:** a suíte de avaliação deve exercitar os cinco repositórios nomeados em RF-05 e verificar defeitos conhecidos inseridos para validação, localização/citações, falsos positivos relevantes, isolamento entre linguagens e não análise do zip de reset.
- **RF-29 — Evals de conhecimento:** a suíte deve cobrir fontes PDF, DOCX, XLSX, Markdown e site, incluindo recuperação de trechos e citação da origem correta.
- **RF-30 — Evals de segurança e fluxo:** a suíte deve provar máscara de segredos, rejeição de JWT/permissões inválidas, imutabilidade automática das bandeiras e bloqueio de correção sem aprovação ou sem prova aprovada.
- **RF-31 — Reprodutibilidade:** cada eval deve registrar entradas/snapshots, configuração e modelo local utilizados, resultado esperado/obtido e critério de aprovação, de modo que possa ser repetida localmente.
- **RF-32 — Ferramentas MCP de investigação:** antes do julgamento de uma suspeita, o sistema deve disponibilizar ferramentas MCP para buscar quem chama um método, ler o contexto ao redor de um trecho e executar análise estática para confirmar ou descartar a suspeita. Cada resultado deve incluir revisão, caminho, localização e evidência citável; falha ou ausência de resultado não pode ser apresentada como confirmação.
- **RF-33 — Cache isolado:** o sistema deve cachear análises e respostas usando chave que inclua, no mínimo, repositório, revisão e usuário, com validade configurável. É proibido servir resultado de outro usuário ou de revisão diferente, inclusive em caso de colisão de chave, cache vencido ou fallback. Cache hit/miss, invalidação e chamadas evitadas devem ser observáveis e contabilizados.
- **RF-34 — Gravidade, confiança e fila:** cada achado deve manter gravidade e confiança como valores separados, com escalas explicitadas. A fila de revisão deve ser ordenada em ordem decrescente de gravidade e, em empate, de confiança, sem substituir a bandeira humana por esses valores.

## Requisitos não funcionais

- **RNF-01:** execução e armazenamento devem funcionar localmente, sem serviços pagos ou dependência obrigatória de nuvem.
- **RNF-02:** a arquitetura deve ser um monólito modular em Clean Architecture; dependências de código devem apontar para dentro conforme `docs/constitution.md`.
- **RNF-03:** estado operacional, configurações e contador compartilhado devem sobreviver à reinicialização local. A consistência de atualizações concorrentes deve ser coberta por testes.
- **RNF-04:** falhas de repositório, parsing, modelo, índice, banco e streaming devem ser observáveis e não devem ser convertidas silenciosamente em resultados bem-sucedidos.
- **RNF-05:** versões capturadas de código e documentos devem ser identificáveis para que evidências e avaliações possam ser reproduzidas.

## Fora de escopo explícito

- Correção automática, aplicação de patch sem aprovação, merge, push ou abertura/publicação automática de pull request.
- Envio de código, documentos, segredos, prompts ou telemetria a modelos ou serviços externos; os modelos são locais via Ollama.
- Cobrança, integração com provedores de modelos pagos ou execução de SaaS.
- Substituir a decisão do desenvolvedor sobre bandeiras por classificação automática.
- Analisar o zip de reset das Releases dos repositórios de validação, ainda que seja público ou pareça ser uma fonte conveniente.
- Garantia de encontrar todos os bugs ou de provar ausência de bugs.
- Suporte a formatos de documentos que não sejam PDF, DOCX, XLSX, Markdown e páginas de sites configuradas.
- Gerenciamento de identidade empresarial, federação SSO ou publicação multi-tenant na nuvem.
