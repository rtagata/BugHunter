# Constituição do BugHunter

Estas leis são invioláveis. Requisitos, implementação, testes e operação devem obedecê-las.

1. **Achado exige citação.** Nenhum achado pode ser apresentado como confirmado sem evidência citável da linha ou trecho de código analisado. Divergências contra conhecimento também exigem citação verificável tanto do código quanto da fonte documental; sem ambos, não entram como divergência.
2. **Correção exige aprovação e prova.** O sistema nunca aplica uma correção sem aprovação explícita do desenvolvedor. Após a alteração, a correção só pode ser considerada válida se a prova de teste definida para ela for executada e passar. A aprovação, o diff e o resultado dos testes devem ser rastreáveis.
3. **Segredos ficam protegidos.** Segredos nunca são enviados a modelos nem indexados na base de conhecimento. Detecte e masque valores sensíveis antes de qualquer persistência, indexação ou chamada de modelo; não registre o valor original em logs, prompts, citações ou relatórios.
4. **Chave JWT fora do código.** A chave usada para assinar tokens JWT deve ser fornecida por configuração segura fora do código-fonte e não pode ser versionada, embutida em valores padrão ou incluída em logs.
5. **Bandeiras pertencem ao desenvolvedor.** Somente o desenvolvedor pode definir ou alterar a bandeira vermelho/amarelo/verde de um achado. Modelos e automações podem sugerir contexto, mas não podem mudar a bandeira.
6. **Arquivos de reset são excluídos.** O zip de reset publicado nas Releases dos repositórios-alvo nunca pode ser baixado para análise, descompactado, indexado ou varrido. A exclusão deve ser aplicada pela identidade do artefato, não apenas por uma suposição de extensão.
7. **Dependências apontam para dentro.** O domínio não depende de camadas externas; Application depende somente de Domain; Infrastructure implementa portas definidas para dentro; Api, Worker e McpServer são pontos de entrada e não são dependências de Domain ou Application. Nenhuma dependência de código atravessa a arquitetura em direção externa.

