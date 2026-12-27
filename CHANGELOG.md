# Changelog — Arquipélago Perdido

## [Jogo 0.13.0] — 2026-12-27

### Implementado
- Dragões, gato do acampamento, nova interface, bônus de velocidade no dash, entrada da caverna e mapa-múndi (M).

### Estado
- Aguardando teste do responsável pelo projeto.

## [Jogo 0.12.0] — 2026-12-27

### Implementado
- Sprites carregados dos PNGs de `content/Sprites`.
- Bosque das Cerejeiras (CV08), cerejas e poção de cereja.
- Picareta de Ferro, minério na caverna e abertura do caminho leste da praia.

### Estado
- Aguardando teste do responsável pelo projeto.

## [Documentação 1.4] — 2026-12-27

### Aprovado
- Direção visual: combinação de pixel art clássico com estilização de formas e cores.
- Contornos seletivos, usados conforme a necessidade de leitura.
- Paleta vibrante, mas equilibrada.
- Iluminação e sombras simples, com poucos tons.
- Acampamento CV01 definido como cena-piloto para aplicar e validar o padrão visual.

### Atualizado
- `docs/ART_GUIDE.md` atualizado para a versão 0.2 com as decisões visuais aprovadas e critérios práticos.
- `docs/ARCHITECTURE.md` atualizado para a versão 1.4 para manter as decisões artísticas consistentes.
- README atualizado para apontar para a arquitetura 1.4 e o guia visual.

### Estado
- **Direção visual:** aprovada.
- **Paleta definitiva e aplicação nos recursos:** ainda pendentes.
- **Código e arte do jogo:** nenhuma alteração.

Este arquivo registra alterações relevantes do projeto. Ele complementa o `docs/ARCHITECTURE.md`, que contém as diretrizes e decisões arquiteturais.

Use as categorias `Planejado`, `Implementado` e `Testado` com precisão. Uma alteração só deve ser marcada como testada após execução e validação pelo responsável pelo projeto.

## [Documentação 1.2] — 2026-12-27

### Alterado
- Corrigida a numeração dos subtítulos das seções de arquitetura e organização de mapas.
- Definidas as responsabilidades do ChatGPT como consultor técnico, revisor e apoio de documentação, sem escrita ou modificação de código do jogo.
- Esclarecida a diferença entre estrutura existente, parcial e planejada na V10.
- Definido `CHANGELOG.md` como registro de alterações do projeto.

### Estado
- **Documentação:** atualização preparada com base no `ARCHITECTURE.md` publicado no repositório.
- **Código do jogo:** nenhuma alteração.
- **Validação no GitHub:** pendente de envio pelo responsável pelo projeto.

## [Documentação 1.3] — 2026-12-27

### Corrigido
- README atualizado para refletir o estado atual do projeto, a documentação 1.3 e a etapa Tiled.
- `docs/MAP_GUIDE.md` corrigido: o carregador atual espera camadas de tiles em arrays JSON nos arquivos `.tmj`; CSV não deve ser usado.
- Estado do `ARCHITECTURE.md` atualizado para registrar os sete mapas Tiled e a validação funcional informada pelo responsável.

### Adicionado
- `docs/ART_GUIDE.md` como inventário inicial dos recursos visuais e roteiro para definir o padrão visual. As decisões artísticas ainda abertas permanecem explicitamente pendentes.

### Estado
- **Documentação:** atualização 1.3 preparada.
- **Código do jogo:** nenhuma alteração.
- **Mapas:** sete setores da Costa Verde carregados pelo Tiled; responsável informou validação funcional concluída.

## [Jogo 0.11.0] — 2026-12-27

### Implementado
- Integração do carregamento dos sete setores da Costa Verde a partir de mapas Tiled.

### Testado
- Responsável pelo projeto informou que executou e validou os sete setores e que a versão está funcionando corretamente.
