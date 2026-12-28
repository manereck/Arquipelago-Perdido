# Arquipélago Perdido — Architecture Guide

**Documento:** `ARCHITECTURE.md`  
**Versão do documento:** `1.5`
**Estado:** Diretriz de arquitetura em evolução  
**Base de referência:** estrutura reorganizada, oito mapas da Costa Verde em Tiled, sprites PNG externos e validação das versões 0.12.0 e 0.13.0 informada pelo responsável em 28/12/2026

---

## 1. Objetivo deste documento

Este documento define os princípios técnicos e a organização pretendida para o desenvolvimento de **Arquipélago Perdido**.

Ele serve como referência para:

- Manter o código organizado e compreensível.
- Evitar que sistemas diferentes assumam responsabilidades uns dos outros.
- Permitir que o projeto cresça sem exigir reescritas constantes.
- Orientar o trabalho de pessoas e ferramentas de IA que contribuam com o projeto.
- Registrar decisões já tomadas e distinguir essas decisões de propostas ainda não aprovadas.

Este documento é uma diretriz de trabalho. Ele não significa que toda a arquitetura descrita já esteja implementada.

## 2. Como vamos trabalhar

O desenvolvimento é uma colaboração entre o responsável pelo projeto e o assistente técnico.

### Responsabilidades do responsável pelo projeto

- Definir a visão e as prioridades do jogo.
- Aprovar ou rejeitar propostas técnicas e de design.
- Decidir a ordem das próximas etapas.
- Testar o jogo e avaliar a experiência real.
- Informar quais sistemas e comportamentos já foram testados e aprovados.

### Responsabilidades do assistente técnico

- Inspecionar o projeto e explicar o estado técnico encontrado.
- Identificar riscos, inconsistências e oportunidades de melhoria.
- Apresentar alternativas e recomendar um caminho com justificativa.
- Planejar mudanças em etapas pequenas e verificáveis.
- Revisar propostas, alterações e resultados produzidos por outras ferramentas ou pessoas.
- Atualizar e manter a documentação conforme as decisões aprovadas.
- Não substituir decisões do responsável pelo projeto por preferências próprias.
- Não escrever, gerar ou modificar código do jogo, nem editar arquivos de implementação.
- Não executar alterações no repositório; apresentar recomendações e alterações documentais para aprovação do responsável.

### Regra de aprovação

Uma recomendação não se torna uma decisão automaticamente. Mudanças estruturais, alterações de mecânicas e substituições de tecnologia devem ser explicadas e aprovadas antes de serem tratadas como definitivas.

Quando houver dúvida, preservar o comportamento existente é preferível a fazer uma alteração ampla sem validação.

## 3. Estado conhecido do projeto V9

A V9 enviada contém:

- Projeto C# com `TargetFramework` configurado como `net10.0`.
- `Nullable` e `ImplicitUsings` habilitados.
- Dependência `Raylib-cs` na versão `6.1.1`.
- Namespace principal observado: `Arquipelago`.
- Código organizado atualmente em arquivos como `Game.cs`, `GameExtra.cs`, `Areas.cs`, `Area.cs`, `Combat.cs`, `Inventory.cs`, `Art.cs`, `Audio.cs`, `Menu.cs`, `Polish.cs` e `Delivery4.cs`.

A V9 já possui sistemas de jogo implementados e testados pelo responsável pelo projeto. A reorganização não deve ser interpretada como motivo para descartar esses sistemas.

### Sistemas considerados aprovados pelo responsável até o momento

- Progressão atual da Costa Verde.
- Movimentação do personagem.
- Combate.
- Ajuste atual de dificuldade.
- Colisões e interações testadas pelo responsável.

Esses sistemas devem ser preservados durante a reorganização, salvo quando uma mudança for discutida e aprovada.

### Estado atualizado da V10 e da integração Tiled

A versão de referência mais recente contém oito setores da Costa Verde carregados a partir de mapas Tiled. A integração inicial de sete setores foi registrada em `v0.11.0`; o Bosque das Cerejeiras (CV08) foi adicionado posteriormente em `v0.12.0`. O responsável informou que testou as novidades das versões `0.12.0` e `0.13.0` e confirmou seu funcionamento.

A estrutura atual inclui, entre outros elementos, `src/World/Tilemap/MapLoader.cs`, `MapRenderer.cs` e `TileMap.cs`, além dos mapas `.tmj` em `content/Maps/CostaVerde` e dos tilesets em `content/Tilesets`.

A validação funcional acima é registrada com base no teste informado pelo responsável; não equivale a uma certificação independente de todos os casos de uso ou de ausência de bugs.

### Limite da inspeção

A lista acima registra o que foi identificado nos arquivos recebidos e o que foi informado pelo responsável. Não representa uma auditoria completa de todos os comportamentos internos ou uma garantia de ausência de bugs.

### Estado funcional atualizado — 28/12/2026

O conjunto atual da Costa Verde contém oito mapas independentes:

- CV01 — Acampamento
- CV02 — Praia
- CV03 — Floresta Baixa
- CV04 — Floresta Profunda
- CV05 — Ruínas
- CV06 — Caverna
- CV07 — Mirante
- CV08 — Bosque das Cerejeiras

As novidades registradas no changelog das versões `0.12.0` e `0.13.0` — sprites PNG externos com fallback, CV08, cerejas e poção de cereja, Picareta de Ferro, minério, abertura do caminho leste, dragões, gato do acampamento, ajustes de interface, dash e mapa-múndi — foram testadas pelo responsável, conforme informado em 28/12/2026.

Este registro representa validação pelo responsável do projeto; não é uma certificação independente de todos os casos de uso possíveis.

## 4. Decisões técnicas e artísticas aprovadas

| Tema | Decisão |
|---|---|
| Linguagem | C# |
| Biblioteca de jogo | Raylib-cs |
| Versão observada da biblioteca na V9 | 6.1.1 |
| Framework alvo observado | .NET 10 (`net10.0`) |
| Editor de mapas | Tiled (implementado e em uso) |
| Formato dos mapas | JSON do Tiled (`.tmj`), com camadas tile em arrays JSON |
| Orientação do mapa | Orthogonal / top-down |
| Tile base | 16 × 16 pixels |
| Dimensão dos objetos | Variável; não precisa ser múltipla de 16 |
| Direção visual | Pixel art clássico + estilizado; contornos seletivos, cores vibrantes equilibradas e sombras simples |
| Estratégia de migração | Reorganização completa da estrutura antes de continuar a expansão de conteúdo |
| Preservação | Manter os sistemas já aprovados e migrá-los com validação |

### Observação sobre tiles e sprites

O tile de 16 × 16 pixels é a unidade básica do terreno, não uma restrição para todos os elementos.

Exemplos possíveis:

- Arbusto: 16 × 16.
- Pedra: 16 × 16 ou 32 × 32.
- Árvore: 32 × 48 ou maior.
- Personagem: dimensões próprias, definidas pelo desenho e pela animação.
- Construções: dimensões adequadas à sua escala no cenário.

As dimensões finais dos sprites serão definidas durante a produção visual, mantendo consistência de escala e alinhamento.

## 5. Política de versionamento

O projeto utilizará versionamento separado para o jogo, para a documentação e para os registros do Git. Esses números têm finalidades diferentes e não devem ser confundidos.

### 5.1 Versão do jogo

Adotar o formato `MAJOR.MINOR.PATCH`, mantendo o projeto em `0.x.x` enquanto estiver em desenvolvimento.

- **MAJOR:** mudança ampla que marque uma nova etapa de produto ou uma quebra importante de compatibilidade. A versão `1.0.0` será reservada para a primeira versão estável definida pelo responsável pelo projeto.
- **MINOR:** etapa relevante, novo conjunto de funcionalidades ou marco de desenvolvimento compatível com a direção existente.
- **PATCH:** correções e ajustes pequenos que não representem uma nova etapa de funcionalidades.

Exemplos ilustrativos:

| Versão | Uso possível |
|---|---|
| `0.10.0` | Marco de reorganização estrutural validado |
| `0.10.1` | Correção pequena após esse marco |
| `0.11.0` | Próxima etapa relevante de desenvolvimento |
| `1.0.0` | Primeira versão estável, quando aprovada |

Os exemplos não registram automaticamente versões já lançadas. A numeração inicial e cada incremento devem ser confirmados pelo responsável pelo projeto. Uma versão só será marcada como estável depois de compilada, executada e testada pelo responsável.

### 5.2 Versão da documentação

Os documentos terão numeração própria, independente da versão do jogo. Este `ARCHITECTURE.md` passa a ser a versão `1.3`.

Incrementar a versão do documento quando houver alteração relevante em decisões, regras ou estrutura documental. Correções de digitação ou formatação podem ser feitas sem incremento, a critério do responsável pelo projeto.

### 5.3 Git, commits e tags

O Git será utilizado para manter o histórico das alterações e permitir recuperar estados anteriores do projeto.

- Criar commits pequenos, com mensagens que expliquem a alteração realizada.
- Criar uma tag Git para cada versão do jogo considerada estável, usando o mesmo número, por exemplo `v0.10.0`.
- Não criar tags de versão estável antes da validação pelo responsável.
- Manter versões anteriores recuperáveis; não sobrescrever um marco aprovado sem preservar seu histórico.
- Antes de uma reorganização ou mudança estrutural ampla, registrar um commit de referência e confirmar que existe uma cópia de segurança recuperável.

### 5.4 Registro de cada versão

O histórico de mudanças do projeto será mantido em `CHANGELOG.md`, na raiz do repositório. O `ARCHITECTURE.md` registra as regras e decisões de arquitetura; o `CHANGELOG.md` registra o que mudou em cada versão.

Para cada entrada relevante, registrar:

- Versão do jogo ou da documentação afetada.
- Data da alteração.
- Resumo do que mudou.
- Motivo da mudança, quando relevante.
- Estado: planejado, implementado ou testado.
- Responsável pela validação/aprovação, quando aplicável.

Não registrar como implementado algo que esteja apenas planejado, nem como testado algo que não tenha sido executado e verificado.

## 6. Princípios de arquitetura

### 6.1 Separação de responsabilidades

Cada módulo deve ter uma função clara. Por exemplo:

- O mapa descreve onde estão os elementos.
- O sistema de interação define como o jogador interage com eles.
- O sistema de colisão determina quais áreas bloqueiam movimento.
- As entidades representam personagens, inimigos e objetos com comportamento.
- A interface apresenta informações ao jogador.

Evitar concentrar construção de mapas, regras de combate, inventário e interface em uma única classe.

### 6.2 Modularidade sem complexidade desnecessária

A arquitetura deve ser modular, mas simples de entender. Não implementar ECS, abstrações genéricas ou sistemas sofisticados sem uma necessidade concreta.

Preferir classes e componentes pequenos, com interfaces claras, antes de introduzir padrões mais complexos.

### 6.3 Dados separados do comportamento

Sempre que fizer sentido, conteúdo que muda frequentemente deve ficar em arquivos de dados, não codificado diretamente em C#.

Exemplos:

- Posição de objetos no mapa.
- Identificadores de áreas e pontos de entrada.
- Propriedades de objetos colocados no cenário.
- Dados de itens, inimigos e recursos.

As regras de funcionamento continuam no código.

### 6.4 Mudanças verificáveis

Cada etapa de reorganização deve terminar com compilação e teste. Evitar combinar uma grande refatoração com novas mecânicas ou alterações de balanceamento.

### 6.5 Fonte de verdade

- O código e os arquivos atuais do repositório são a fonte de verdade sobre o que está implementado.
- Este documento registra as diretrizes e decisões de arquitetura.
- O responsável pelo projeto tem a palavra final sobre prioridades e decisões.
- Se o código divergir deste documento, registrar a divergência e decidir se o código deve ser atualizado ou se a diretriz deve mudar.

## 7. Estrutura de pastas pretendida

A estrutura abaixo é o destino proposto para a reorganização. Os nomes podem ser ajustados durante a migração, desde que as responsabilidades permaneçam claras.

```text
ArquipelagoPerdido/
│
├── ArquipelagoPerdido.csproj
│
├── src/
│   ├── Core/
│   │   ├── Game.cs
│   │   ├── GameState.cs
│   │   ├── SceneManager.cs
│   │   └── AssetManager.cs
│   │
│   ├── World/
│   │   ├── MapLoader.cs
│   │   ├── MapRenderer.cs
│   │   ├── MapManager.cs
│   │   ├── Tilemap/
│   │   └── Transitions/
│   │
│   ├── Entities/
│   │   ├── Player/
│   │   ├── Enemies/
│   │   ├── NPCs/
│   │   └── Objects/
│   │
│   ├── Systems/
│   │   ├── Combat/
│   │   ├── Collision/
│   │   ├── Interaction/
│   │   ├── Inventory/
│   │   ├── Quest/
│   │   ├── Audio/
│   │   └── Save/
│   │
│   ├── UI/
│   └── Program.cs
│
├── content/
│   ├── Maps/
│   │   └── CostaVerde/
│   ├── Tilesets/
│   ├── Sprites/
│   ├── Characters/
│   ├── Enemies/
│   ├── Objects/
│   ├── Audio/
│   └── Fonts/
│
├── docs/
│   ├── ARCHITECTURE.md
│   ├── ART_GUIDE.md
│   ├── MAP_GUIDE.md
│   └── GAME_DESIGN.md
│
└── tools/
```

### Responsabilidade das áreas principais

| Pasta | Responsabilidade |
|---|---|
| `Core` | Inicialização, ciclo principal, estados e recursos compartilhados |
| `World` | Carregamento, renderização e gerenciamento dos mapas |
| `Entities` | Jogador, inimigos, NPCs e objetos com identidade/comportamento |
| `Systems` | Regras de combate, colisão, interação, inventário, missões, áudio e salvamento |
| `UI` | Menus, HUD, inventário visual e demais interfaces |
| `content` | Mapas, imagens, tilesets, áudio e demais recursos |
| `docs` | Documentação e decisões do projeto |
| `tools` | Ferramentas auxiliares de produção |

### Estrutura observada na V10 e estrutura pretendida

A árvore apresentada acima representa o destino arquitetural planejado, não uma descrição literal de tudo que já existe na V10.

Na V10 inspecionada, já existem áreas como `Core`, `World`, `Systems` e `UI`, além de diretórios preparados para expansão. Algumas subdivisões e responsabilidades ainda estão incompletas ou são apenas espaços reservados. A presença de uma pasta não significa que o respectivo sistema esteja implementado.

Ao avaliar o estado atual, distinguir sempre:

- **Existente:** arquivo, pasta ou funcionalidade encontrada no repositório.
- **Parcial:** estrutura iniciada, mas ainda sem responsabilidade ou implementação completa.
- **Planejado:** destino descrito neste documento, ainda não implementado.

A situação deve ser atualizada após cada etapa de reorganização, com base no conteúdo real do repositório. Não marcar uma área como concluída apenas porque sua pasta foi criada.

## 8. Organização dos mapas com Tiled

### 8.1 Padrão geral

- Editor: Tiled.
- Orientação: Orthogonal.
- Tile base: 16 × 16 pixels.
- Arquivos de mapa: JSON do Tiled (`.tmj`).
- Camadas de tiles: arrays JSON, sem exportação CSV.
- Os oito setores da Costa Verde já estão criados e carregados pelo jogo; o responsável informou que testou as novidades das versões 0.12.0 e 0.13.0.
- Cada setor será um mapa/arquivo independente.
- Os mapas terão identificadores estáveis para transições e salvamento.

Os setores continuam separados, conforme a decisão de projeto para a Costa Verde.

### 8.2 Camadas recomendadas

A configuração inicial de camadas será:

1. `Ground` — grama, areia, terra, água e superfícies principais.
2. `TerrainDetails` — variações e detalhes integrados ao terreno.
3. `Decoration` — flores, folhas, pequenas pedras e detalhes sem comportamento.
4. `Objects` — árvores, rochas, construções e objetos posicionados no mundo.
5. `Collision` — formas de colisão invisíveis.
6. `Interactions` — áreas e pontos de interação.
7. `AbovePlayer` — partes de cenário que devem aparecer à frente do personagem.

Pontos de entrada, saída e transição podem ser representados por objetos em um grupo próprio, por exemplo `Transitions`, ou por objetos com tipo/propriedades bem definidos. A implementação final será escolhida ao construir o carregador.

### 8.3 Tiles, objetos e entidades

Não colocar tudo no mesmo tile layer.

- **Tiles de terreno:** superfícies repetíveis que formam o chão.
- **Decoração:** detalhes visuais sem lógica própria.
- **Objetos:** elementos posicionados no mapa, como árvores, pedras e construções.
- **Entidades:** personagens, inimigos e NPCs que são instanciados pelo jogo.
- **Interações:** objetos ou áreas com propriedades que permitem ações do jogador.
- **Colisões:** formas separadas da arte visual, quando necessário.

### 8.4 Propriedades de objetos

Usar propriedades tipadas do Tiled para descrever objetos. Exemplos de propriedades possíveis:

- `object_id`
- `object_type`
- `interaction_id`
- `required_item`
- `persistent`
- `spawn_id`
- `destination_map`
- `destination_spawn`

Os nomes definitivos devem ser padronizados antes de a produção de mapas em escala começar.

Não duplicar regras complexas em propriedades do mapa. O JSON deve descrever o objeto e seus parâmetros; o C# implementa seu comportamento.

### 8.5 Carregamento e renderização

O fluxo planejado:

1. O `MapManager` solicita um setor.
2. O `MapLoader` lê o JSON exportado pelo Tiled.
3. O carregador interpreta dimensões, tilesets, camadas e objetos.
4. O jogo cria as estruturas internas de mapa, colisão, interação e transição.
5. O `MapRenderer` desenha as camadas na ordem correta.
6. Os sistemas de jogo atualizam os objetos e entidades.

A implementação deve respeitar o formato JSON efetivamente exportado pela versão do Tiled usada no projeto. Não presumir campos ou índices sem validar um arquivo real de teste.

## 9. Direção visual

### Estilo aprovado

Mistura de pixel art clássico com pixel art estilizado: leitura simples e acolhedora, combinada com formas definidas, silhuetas marcantes e cores expressivas.

Diretrizes aprovadas:

- Contornos seletivos, usados quando ajudam a separar formas e melhorar a leitura.
- Cores vibrantes, mas equilibradas.
- Iluminação e sombras simples, com poucos tons.
- Silhuetas claras e reconhecíveis.
- Detalhes controlados, evitando ruído visual excessivo.
- Boa distinção entre terreno, objetos, personagens, inimigos e elementos interativos.
- Consistência de escala entre sprites e cenário.

Cada ilha poderá ter sua própria paleta e identidade ambiental, mantendo a mesma linguagem visual geral. As regras e o processo de aplicação estão detalhados em `docs/ART_GUIDE.md`.

### Estado visual atual e próxima etapa

O projeto já contém um tileset de terreno (`content/Tilesets/terreno.png`) com imagem de 128 × 32 pixels, organizado como 8 colunas por 2 linhas de tiles de 16 × 16, além de um tileset de coleção de imagens para objetos (`objetos.tsj`) e sprites individuais em `content/Sprites`. Os sprites existentes têm dimensões variadas, conforme permitido pela decisão artística aprovada.

Esses recursos são o ponto de partida, não um padrão visual final. A próxima etapa visual deve primeiro inventariar e avaliar os recursos existentes, depois definir escala/proporções, paleta, contorno, sombreamento, leitura de terreno e objetos, e por fim validar essas regras em uma cena pequena antes de produzir ou substituir grandes conjuntos de arte.

### Guia visual separado

O documento `ART_GUIDE.md` registra as regras visuais aprovadas e os pontos ainda em avaliação. As decisões só passam a ser obrigatórias depois de aprovadas pelo responsável. O guia deverá registrar:

- Paletas de cores.
- Tamanho e escala dos personagens.
- Regras de contorno e sombreamento.
- Animações e quantidade de quadros.
- Dimensões dos spritesheets.
- Regras de transparência e alinhamento.
- Padrões visuais de objetos interativos e obstáculos.

Não fixar detalhes artísticos que ainda não foram aprovados.

## 10. Regras de código e colaboração com IA

Toda contribuição ao projeto deve seguir estas regras:

### Regra específica para o ChatGPT neste projeto

O ChatGPT atua como consultor técnico, revisor e apoio de documentação. Neste projeto, não deve escrever, gerar ou modificar código do jogo, nem editar diretamente os arquivos de implementação ou executar alterações no repositório. Pode analisar arquivos fornecidos, identificar problemas, explicar alternativas, recomendar próximos passos e preparar alterações em documentos como este `ARCHITECTURE.md`, sempre respeitando as decisões e a aprovação do responsável pelo projeto.

### Regras gerais para pessoas e outras ferramentas de IA

1. Ler este documento antes de propor mudanças estruturais.
2. Inspecionar o código existente antes de criar ou substituir arquivos.
3. Não presumir que uma função, classe ou sistema existe sem verificar.
4. Não substituir Raylib-cs ou outra tecnologia sem aprovação.
5. Não remover funcionalidades existentes sem explicar o impacto e obter aprovação.
6. Fazer alterações coerentes e limitadas por etapa.
7. Informar quais arquivos foram criados, alterados ou removidos.
8. Explicar como compilar e testar a mudança.
9. Não declarar que algo foi testado se apenas foi inspecionado.
10. Evitar renomeações e refatorações em massa sem plano de migração.
11. Manter nomes consistentes e responsabilidades claras.
12. Atualizar a documentação quando uma decisão aprovada mudar.

### Formato recomendado para propostas técnicas

Toda proposta relevante deve apresentar:

- **Situação:** o que existe atualmente.
- **Atenção:** qual problema ou oportunidade foi identificado.
- **Alternativas:** opções viáveis.
- **Recomendação:** caminho sugerido e justificativa.
- **Impacto:** arquivos/sistemas afetados e riscos.
- **Validação:** como confirmar que a mudança funcionou.

## 11. Plano de reorganização

A migração será completa em termos de estrutura, mas feita em etapas controladas.

### Fase 1 — Inventário e cópia de segurança

- Preservar a V9 original.
- Registrar arquivos e dependências.
- Identificar responsabilidades atuais.
- Mapear dependências entre classes e arquivos.
- Registrar como executar e testar a versão atual.

**Critério de conclusão:** existe uma cópia recuperável e um inventário confiável.

### Fase 2 — Estrutura e separação do código

- Criar a estrutura de pastas aprovada.
- Mover e dividir arquivos conforme responsabilidades.
- Ajustar namespaces e referências.
- Evitar alterações de comportamento durante a movimentação.

**Critério de conclusão:** o projeto compila e mantém os comportamentos aprovados.

### Fase 3 — Sistema de mapas — implementada e validada pelo responsável

- Criar um mapa de teste pequeno no Tiled.
- Exportar para JSON.
- Implementar leitura do formato real.
- Renderizar tiles e camadas.
- Implementar objetos, colisões e transições.
- Validar desempenho e alinhamento.

**Resultado registrado:** os oito setores da Costa Verde estão no Tiled e o responsável informou que validou a execução e as transições. A implementação está registrada no histórico como `v0.11.0`.

### Fase 4 — Padrão visual e recursos — próxima etapa

- Definir o primeiro tileset de terreno.
- Definir paleta inicial.
- Criar ou adaptar sprites de teste.
- Validar escala e legibilidade.

**Critério de conclusão:** existe um conjunto visual mínimo coerente para construir um setor.

### Fase 5 — Migração dos setores — concluída para a Costa Verde

- Migrar os sete setores da Costa Verde.
- Reproduzir objetos, colisões, interações e transições.
- Conferir posições e pontos de entrada.
- Comparar o comportamento com a V9.

**Resultado registrado:** os sete setores da Costa Verde foram migrados para mapas Tiled e o responsável informou que percorreu/validou o conjunto. Novas alterações nos mapas devem preservar essa versão funcional.

### Fase 6 — Validação dos sistemas existentes — validação inicial informada como concluída

Testar, no mínimo:

- Movimentação e câmera.
- Colisões.
- Interações.
- Combate e inimigos.
- Chefe da caverna.
- Inventário e itens.
- Missões.
- Progressão e desbloqueios.
- Menus e áudio.
- Salvamento e carregamento.
- Transições entre setores.

**Resultado registrado:** o responsável informou que a versão atual está rodando corretamente após a integração dos mapas. Regressões devem ser verificadas sempre que mudanças futuras afetarem esses sistemas.

## 12. O que não está decidido neste documento

Os itens abaixo permanecem abertos e não devem ser tratados como decisões finais:

- Dimensão final de cada spritesheet.
- Paletas definitivas de cada ilha.
- Versão exata do Tiled a utilizar.
- Biblioteca específica para desserialização de JSON.
- Representação interna final dos tiles e objetos.
- Estratégia final de otimização e carregamento de setores.
- Convenção definitiva para todos os tipos/propriedades de objetos.
- Necessidade de introduzir novas abstrações ou padrões arquiteturais.

Essas decisões serão tomadas quando houver um caso concreto para avaliar.

## 13. Registro de decisões

| Data | Decisão | Estado |
|---|---|---|
| 27/12/2026 | Manter C# + Raylib-cs como base técnica da V9 | Aprovada como direção atual |
| 27/12/2026 | Utilizar Tiled para edição de mapas | Aprovada |
| 27/12/2026 | Exportar mapas em JSON | Aprovada |
| 27/12/2026 | Utilizar arquivos `.tmj` do Tiled com arrays JSON nas camadas de tiles | Implementada e validada pelo responsável |
| 27/12/2026 | Registrar a integração dos sete setores da Costa Verde como etapa `v0.11.0` | Implementada e validada pelo responsável |
| 27/12/2026 | Manter o padrão visual detalhado em `ART_GUIDE.md`, sem definir paleta e acabamento antes da avaliação dos recursos atuais | Diretriz aprovada; detalhes pendentes |
| 27/12/2026 | Utilizar tiles de terreno de 16 × 16 pixels e sprites de tamanhos variados | Aprovada |
| 27/12/2026 | Adotar pixel art clássico combinado com estilização, contornos seletivos, cores vibrantes equilibradas e sombras simples | Aprovada |
| 28/12/2026 | Registrar o CV08 como oitavo setor da Costa Verde e considerar testadas as novidades das versões 0.12.0 e 0.13.0 | Informado e validado pelo responsável |
| 28/12/2026 | Consolidar regras práticas de produção visual e pipeline de sprites PNG no ART_GUIDE.md | Documentado; paleta cromática final ainda pendente |
| 27/12/2026 | Reorganizar a estrutura completa antes de expandir conteúdo | Aprovada |
| 27/12/2026 | Usar o Acampamento CV01 como cena-piloto para validar a aplicação do padrão visual aprovado | Diretriz de produção; paleta e folha de referência ainda pendentes |
| 27/12/2026 | Preservar os sistemas já testados e aprovados | Aprovada |
| 27/12/2026 | Adotar `MAJOR.MINOR.PATCH` para o jogo, versão independente para documentos e Git com tags para marcos estáveis | Aprovada |
| 27/12/2026 | Registrar que a reorganização V10 foi testada pelo responsável | Teste informado pelo responsável; detalhes de validação não especificados neste documento |

---

**Princípio central do projeto:** construir uma base organizada e compreensível, sem perder o que já funciona. A arquitetura deve servir ao jogo e às decisões do responsável pelo projeto — não o contrário.
