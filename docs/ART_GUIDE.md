# Guia visual — Arquipélago Perdido

**Documento:** `ART_GUIDE.md`  
**Versão:** `0.1` (inventário inicial; decisões visuais detalhadas pendentes)  
**Estado:** rascunho de trabalho  
**Base:** recursos presentes no pacote de referência da Costa Verde.

## 1. Objetivo

Este documento será a referência para manter consistência visual entre tiles, personagens, objetos, inimigos, efeitos e interfaces. Ele separa fatos já confirmados de regras que ainda precisam ser discutidas e aprovadas.

## 2. Decisões já aprovadas

- Estilo geral: pixel art simples.
- Tile base do terreno: 16 × 16 pixels.
- Sprites e objetos podem ter dimensões variadas, sem obrigação de serem múltiplos de 16.
- A arte deve priorizar silhuetas claras, paletas controladas, detalhes econômicos e boa leitura durante a exploração.
- Cada ilha pode ter identidade ambiental própria, mantendo uma linguagem visual comum ao jogo.

## 3. Inventário visual existente

### 3.1 Tilesets

| Recurso | Dimensão da imagem | Configuração observada |
|---|---:|---|
| `content/Tilesets/terreno.png` | 128 × 32 px | Grade de 8 colunas × 2 linhas, tiles de 16 × 16 px (16 tiles declarados no TSJ). |
| `content/Tilesets/objetos.tsj` | Coleção de imagens | Tileset de coleção de imagens, com 30 tiles declarados. |

### 3.2 Sprites existentes

As dimensões abaixo foram lidas dos PNGs presentes em `content/Sprites`. Elas descrevem os arquivos atuais, não estabelecem dimensões obrigatórias para novos sprites.

| Arquivo | Dimensão | Arquivo | Dimensão |
|---|---:|---|---:|
| `archaeologist.png` | 16 × 24 | `engineer.png` | 16 × 24 |
| `artifact.png` | 12 × 10 | `boat.png` | 88 × 58 |
| `boulder.png` | 48 × 50 | `breakable.png` | 48 × 50 |
| `chest.png` | 18 × 14 | `crystal.png` | 12 × 10 |
| `d_bush.png` | 18 × 13 | `d_flower.png` | 9 × 9 |
| `d_glow.png` | 11 × 10 | `d_mushroom.png` | 9 × 9 |
| `d_pebble.png` | 10 × 6 | `d_rubble.png` | 16 × 9 |
| `d_stalagmite.png` | 9 × 18 | `d_star.png` | 9 × 9 |
| `d_tuft.png` | 8 × 8 | `gate.png` | 48 × 50 |
| `herb.png` | 12 × 12 | `lever.png` | 14 × 20 |
| `palm.png` | 44 × 50 | `pillar.png` | 22 × 46 |
| `plant.png` | 16 × 16 | `rock.png` | 20 × 14 |
| `save.png` | 18 × 28 | `shell.png` | 10 × 7 |
| `stele.png` | 16 × 24 | `table.png` | 32 × 20 |
| `tent.png` | 56 × 38 | `tree.png` | 44 × 54 |

## 4. Processo para definir o padrão visual

As regras abaixo são uma sequência de trabalho proposta, não decisões artísticas já aprovadas.

1. **Auditar os recursos atuais:** observar terreno, vegetação, objetos, personagens e referências usadas no Tiled; separar o que será mantido, ajustado ou substituído.
2. **Definir escala e proporções:** comparar tamanho do personagem com árvores, portas, pedras, construções e largura de caminhos dentro do jogo.
3. **Definir paleta:** escolher cores-base e variações para areia, grama, água, rocha, madeira e vegetação da Costa Verde.
4. **Definir acabamento:** decidir contorno, quantidade de tons por material, direção da luz, sombras e nível de detalhe.
5. **Definir leitura do cenário:** garantir contraste entre chão caminhável, obstáculos, água, objetos interativos e elementos decorativos.
6. **Criar uma cena-piloto:** aplicar as regras em uma área pequena do Acampamento ou da Praia, sem refazer os sete mapas de uma vez.
7. **Validar no jogo:** observar a cena na escala real, com o personagem em movimento, e só então aprovar as regras para produção em maior escala.

## 5. Decisões pendentes

- Paleta definitiva da Costa Verde.
- Proporções finais do personagem e dos NPCs.
- Uso ou não de contorno escuro consistente.
- Quantidade de tons e padrão de sombreamento por material.
- Direção de iluminação.
- Densidade de detalhes por tile e por sprite.
- Padrão de animação: quadros, duração e consistência entre personagens.
- Critérios de contraste para elementos interativos e obstáculos.
- Se os recursos atuais serão mantidos, retrabalhados ou substituídos.

Nenhum desses itens deve ser tratado como fechado até ser discutido e aprovado pelo responsável pelo projeto.

## 6. Critério de aprovação visual

Um padrão visual só será considerado aprovado quando:

- a cena-piloto estiver coerente com o estilo de pixel art simples;
- o personagem e os objetos tiverem escala legível;
- caminhos, obstáculos e interações forem fáceis de distinguir;
- os elementos continuarem legíveis durante o movimento;
- o responsável pelo projeto aprovar o resultado dentro do jogo.
