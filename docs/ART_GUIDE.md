# Guia visual — Arquipélago Perdido

**Documento:** `ART_GUIDE.md`  
**Versão:** `0.1` (inventário inicial; decisões visuais detalhadas pendentes)  
**Estado:** rascunho de trabalho  
**Base:** recursos presentes no pacote de referência da Costa Verde.

## 1. Objetivo

Este documento será a referência para manter consistência visual entre tiles, personagens, objetos, inimigos, efeitos e interfaces. Ele separa fatos já confirmados de regras que ainda precisam ser discutidas e aprovadas.

## 2. Direção visual aprovada

A linguagem visual de Arquipélago Perdido combina **pixel art clássico** com **estilização de formas e cores**. A intenção é manter a leitura simples e acolhedora do pixel art clássico, acrescentando personalidade por meio de silhuetas marcantes, formas definidas e cores expressivas. Não buscamos excesso de realismo nem excesso de textura.

Decisões aprovadas:

- **Estilo geral:** mistura de pixel art clássico com pixel art estilizado.
- **Contornos:** seletivos; usar contorno quando ajudar a separar a silhueta ou aumentar a leitura, sem contornar obrigatoriamente todos os elementos.
- **Paleta:** cores vibrantes, mas equilibradas. O contraste deve ajudar a distinguir materiais, objetos e planos sem tornar a cena visualmente cansativa.
- **Iluminação e sombras:** simples, com poucos tons e leitura clara. Efeitos de iluminação dinâmica não são requisito do padrão inicial.
- **Tile base do terreno:** 16 × 16 pixels.
- **Dimensões de sprites e objetos:** variáveis; não precisam ser múltiplos de 16.
- **Prioridades:** silhuetas claras, formas reconhecíveis, detalhes controlados e boa leitura durante a exploração.
- **Identidade das ilhas:** cada ilha pode ter paleta e elementos ambientais próprios, mantendo a linguagem visual comum do jogo.

### 2.1 Regras práticas de aplicação

- Reservar os contornos mais escuros para separar formas, definir volumes ou destacar elementos que precisem de leitura imediata.
- Evitar contornar indiscriminadamente cada pixel, folha ou detalhe pequeno.
- Usar variações de cor para diferenciar planos e materiais, em vez de depender apenas de linhas externas.
- Manter uma hierarquia simples de tons: base, sombra e, quando necessário, luz.
- Usar cores vibrantes com intenção; elementos próximos devem continuar distinguíveis.
- Manter o personagem legível sobre grama, areia, água e áreas de vegetação densa.
- Evitar ruído visual excessivo em superfícies grandes, especialmente no terreno repetido.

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

- Códigos de cores e paleta definitiva da Costa Verde.
- Proporções finais do personagem e dos NPCs.
- Paletas específicas para areia, grama, água, rocha, madeira e vegetação.
- Quantidade exata de tons por material e exemplos de aplicação.
- Direção específica da luz nas cenas e nos sprites.
- Densidade de detalhes por tile e por sprite.
- Padrão de animação: quadros, duração e consistência entre personagens.
- Critérios de contraste para elementos interativos e obstáculos.
- Se os recursos atuais serão mantidos, retrabalhados ou substituídos.

Nenhum desses itens deve ser tratado como fechado até ser discutido e aprovado pelo responsável pelo projeto.

## 6. Critério de aprovação visual

Um padrão visual só será considerado aprovado quando:

- a cena-piloto estiver coerente com a mistura de pixel art clássico e estilizado;
- o personagem e os objetos tiverem escala legível;
- caminhos, obstáculos e interações forem fáceis de distinguir;
- os elementos continuarem legíveis durante o movimento;
- o responsável pelo projeto aprovar o resultado dentro do jogo.

## 7. Próxima etapa visual

Usar o Acampamento CV01 como cena-piloto. A avaliação deve começar pelos recursos existentes, sem substituição automática. O piloto deve estabelecer exemplos de grama, transições de terreno, flores, arbustos, árvores, pedras, estruturas do acampamento e personagens. A direção aprovada neste documento define a linguagem visual, mas não obriga a refazer os recursos atuais.

Aprovar a aplicação no jogo, na escala real e com o personagem em movimento, antes de propagar o padrão aos demais setores.
