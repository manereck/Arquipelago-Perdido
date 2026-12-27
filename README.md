# Arquipélago Perdido

Projeto de jogo em C# (.NET 10) com Raylib-cs, focado na região da Costa Verde.

## Primeiro commit (V10)
Este é o commit inicial do repositório, partindo da base testada da V9 e da reorganização estrutural da V10:

- Reorganização de pastas e arquivos em `src/` (`Core`, `Entities`, `Systems`, `UI`, `World`) e `ArquipelagoPerdido.csproj`.
- Inclusão da diretriz `docs/ARCHITECTURE.md` (v1.1), com a política de versionamento, regras de colaboração e plano de migração (incluindo mapas JSON no Tiled).
- Adição do `.gitignore` para manter fora do Git pastas temporárias de compilação e pacotes `.zip`.
- Preservação dos sistemas já implementados e testados na V9 como ponto de partida antes de novas expansões.

> Nota de histórico: o pacote de referência `arquipelago_perdido_v9.zip` permanece guardado fora do repositório como backup de segurança.
