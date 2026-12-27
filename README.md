# Arquipélago Perdido

Projeto de RPG de ação e exploração 2D top-down, desenvolvido em C# com .NET 10 e Raylib-cs. A região inicial em produção é a Costa Verde, composta por sete setores editados no Tiled.

## Estado atual

- Base reorganizada a partir do protótipo V9 (marco estrutural V10).
- Sete mapas da Costa Verde editados no Tiled e carregados pelo jogo.
- Mapas armazenados como arquivos JSON do Tiled (`.tmj`), com tiles de terreno de 16 × 16 pixels.
- Integração dos mapas registrada na tag `v0.11.0`; execução dos sete setores validada pelo responsável pelo projeto.
- Diretrizes técnicas em [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) (versão 1.4).
- Orientações de edição dos mapas em [`docs/MAP_GUIDE.md`](docs/MAP_GUIDE.md).
- Padrão visual em definição e direção aprovada em [`docs/ART_GUIDE.md`](docs/ART_GUIDE.md).
- Histórico de alterações em [`CHANGELOG.md`](CHANGELOG.md).

## Estrutura principal

- `src/`: código-fonte do jogo.
- `content/Maps/CostaVerde/`: sete mapas da região inicial.
- `content/Tilesets/`: tilesets usados pelo Tiled.
- `content/Sprites/`: imagens de referência/recursos visuais.
- `docs/`: arquitetura e guias de produção.

## Executar localmente

Com o SDK do .NET 10 instalado, na raiz do projeto: `dotnet restore`, `dotnet build` e `dotnet run`.

Consulte o `docs/ARCHITECTURE.md` antes de propor mudanças estruturais.
