# Guia de mapas (Tiled)

Os oito setores da Costa Verde ficam em `content/Maps/CostaVerde`. Abra os arquivos `.tmj` no Tiled, edite e salve. Depois execute o jogo para conferir o resultado.

A Costa Verde possui atualmente oito mapas: CV01 Acampamento, CV02 Praia, CV03 Floresta Baixa, CV04 Floresta Profunda, CV05 Ruínas, CV06 Caverna, CV07 Mirante e CV08 Bosque das Cerejeiras. O CV08 conecta-se à Praia (CV02).

## Configuração obrigatória

- Orientação: **Orthogonal**.
- Tile base: **16 × 16 pixels**.
- Mapa: finito.
- Formato: **JSON do Tiled (`.tmj`)**.
- Camadas de tiles: manter os dados em **arrays JSON**. Não usar exportação CSV, pois o carregador atual espera arrays JSON.
- Tilesets: manter os tilesets externos existentes e seus caminhos relativos.

## Camadas

| Camada | Tipo | Uso |
|---|---|---|
| Ground | Tile layer | Base do terreno. |
| TerrainDetails | Tile layer | Variações e detalhes do terreno abaixo dos personagens. |
| Decoration | Tile layer | Decoração abaixo dos personagens. |
| Objects | Object layer | Objetos posicionados a partir do tileset `objetos`. |
| Collision | Object layer | Áreas/retângulos que bloqueiam o movimento. |
| Interactions | Object layer | Objetos interativos. |
| AbovePlayer | Tile layer | Elementos desenhados na frente dos personagens. |
| Transitions | Object layer | Saídas (`destination_map`, `destination_spawn`) e pontos de chegada identificados por nome. |
| Enemies | Object layer | Pontos de surgimento com propriedades como `enemy_type`, `hp`, `speed` e `hide_flag`, quando aplicável. |

## Propriedades de objetos

Propriedades usadas pelo projeto incluem `solid_w`, `solid_h`, `interaction_id`, `text`, `pickup_id` (identificador único no jogo; `erva` volta a nascer), `hide_flag` (some quando a flag existe), `requires_flag` (só aparece com a flag), `order` e `symbol` (alavancas). Preserve os nomes e tipos existentes ao editar objetos.

## Tipos de interação

Os tipos atualmente documentados incluem: `message`, `research_table`, `bench`, `chest`, `save`, `archaeologist`, `engineer`, `vista`, `collect`, `treasure`, `stele`, `breakable`, `cave`, `lever`, `east_gate`, `cherry` e `cat`.

## Recursos visuais

O jogo desenha cada sprite a partir de `content/Sprites/<nome>.png`; se o arquivo não existir, usa o desenho de `Art.cs`. Ao mudar o tamanho de um PNG usado no Tiled, atualize também o tileset `objetos` e confira a colisão (`solid_w`, `solid_h`).

## Observação sobre a mensagem do MapLoader

No código analisado, o `MapLoader` verifica se os dados da camada são um array JSON (`JsonValueKind.Array`), mas a mensagem de erro dessa validação ainda recomenda salvar a camada em CSV. A mensagem está desatualizada e contradiz o comportamento real do carregador e as regras deste guia. **Continue usando arrays JSON nos arquivos `.tmj`; não converta para CSV.**

A correção dessa mensagem pertence a uma alteração de código separada. Nenhum código foi alterado nesta atualização documental.

## Fluxo seguro de edição

1. Faça um commit antes de uma alteração ampla nos mapas.
2. Edite um setor por vez e salve em `.tmj`.
3. Confirme que o Tiled manteve os tilesets externos e os arrays JSON.
4. Execute o jogo e teste o setor alterado, suas colisões, interações e transições.
5. Só depois de validar, registre a alteração no Git.
