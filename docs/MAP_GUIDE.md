# Guia de mapas (Tiled)

As sete áreas ficam em `content/Maps/CostaVerde`. Edite, salve (Ctrl+S) e rode `dotnet run`.
Mantenha: ortogonal, 16x16, mapa finito, camadas em CSV, tilesets externos.

| Camada | Uso |
|---|---|
| Ground, TerrainDetails, Decoration | tiles abaixo dos personagens |
| AbovePlayer | tiles na frente dos personagens |
| Objects, Interactions | objetos do tileset `objetos` |
| Collision | retângulos que bloqueiam (água, paredes) |
| Transitions | saídas (`destination_map`, `destination_spawn`) e pontos de chegada (ponto com nome) |
| Enemies | pontos com `enemy_type`, `hp`, `speed`, `hide_flag` |

Propriedades de objeto: `solid_w`, `solid_h`, `interaction_id`, `text`, `pickup_id` (único no jogo;
`erva` volta a nascer), `hide_flag` (some quando a flag existe), `requires_flag` (só aparece com a flag),
`order` e `symbol` (alavancas).

Interações: message, research_table, bench, chest, save, archaeologist, engineer, vista, collect,
treasure, stele, breakable, cave, lever.

Os PNGs de `content/Sprites` servem só para ver os objetos no Tiled; o jogo os desenha por `Art.cs`.
