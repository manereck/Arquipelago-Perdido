# Arquipélago Perdido

Projeto de RPG de ação e exploração 2D top-down, desenvolvido em C# com .NET 10 e Raylib-cs. A região inicial em produção é a Costa Verde, composta por oito setores editados no Tiled.

## Estado atual

- Base reorganizada a partir do protótipo V9 (marco estrutural V10).
- Oito mapas da Costa Verde editados no Tiled e carregados pelo jogo.
- Mapas armazenados como arquivos JSON do Tiled (`.tmj`), com tiles de terreno de 16 × 16 pixels.
- A integração inicial dos sete mapas foi registrada na etapa `v0.11.0`; o Bosque das Cerejeiras (CV08) foi acrescentado depois. O responsável informou que testou as novidades das versões `0.12.0` e `0.13.0`.
- Diretrizes técnicas em [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) (versão 1.5).
- Orientações de edição dos mapas em [`docs/MAP_GUIDE.md`](docs/MAP_GUIDE.md).
- Padrão visual-base consolidado em [`docs/ART_GUIDE.md`](docs/ART_GUIDE.md) (versão 0.3).
- Histórico de alterações em [`CHANGELOG.md`](CHANGELOG.md).

## Estrutura principal

- `src/`: código-fonte do jogo.
- `content/Maps/CostaVerde/`: oito mapas da Costa Verde.
- `content/Tilesets/`: tilesets usados pelo Tiled.
- `content/Sprites/`: sprites PNG individuais; o sistema mantém desenhos de fallback em `Art.cs`.
- `docs/`: arquitetura e guias de produção.

## Executar localmente

Com o SDK do .NET 10 instalado, na raiz do projeto: `dotnet restore`, `dotnet build` e `dotnet run`.

Consulte o `docs/ARCHITECTURE.md` antes de propor mudanças estruturais.
