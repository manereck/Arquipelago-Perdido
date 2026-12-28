# Guia visual — Arquipélago Perdido

**Documento:** `ART_GUIDE.md`  
**Versão:** `0.3`  
**Estado:** padrão visual-base aprovado e consolidado; especificações cromáticas e de animação continuam em desenvolvimento.  
**Base:** recursos presentes no pacote de referência, incluindo os oito setores da Costa Verde e sprites PNG externos.

---

## 1. Objetivo

Este documento define a linguagem visual comum de Arquipélago Perdido e orienta a criação, revisão e integração de tiles, personagens, objetos, inimigos, efeitos e interfaces.

O guia diferencia:
- **Direção aprovada:** decisões que devem orientar a produção.
- **Especificações pendentes:** detalhes que ainda precisam de exemplos concretos e aprovação.
- **Inventário existente:** recursos que já estão no projeto, sem pressupor que todos estejam finalizados.

## 2. Direção visual aprovada

A linguagem visual combina **pixel art clássico** com **pixel art estilizado**. O jogo deve manter leitura simples e acolhedora, acrescentando personalidade por meio de formas definidas, silhuetas marcantes e cores expressivas. Não buscamos realismo excessivo nem excesso de textura.

### 2.1 Decisões aprovadas

| Elemento | Padrão |
|---|---|
| Estilo | Pixel art clássico + estilizado |
| Contornos | Seletivos; usar quando melhorarem a separação e a leitura |
| Paleta | Cores vibrantes, mas equilibradas |
| Iluminação | Simples |
| Sombras | Poucos tons, com leitura clara |
| Tile-base do terreno | 16 × 16 pixels |
| Sprites e objetos | Dimensões variadas, conforme função e silhueta |

Cada ilha ou bioma pode ter identidade cromática própria, desde que mantenha a mesma linguagem de formas, contraste e acabamento.

### 2.2 Forma e contorno

- Priorizar silhuetas simples e reconhecíveis na escala normal do jogo.
- Usar contornos escuros seletivamente: em silhuetas, separações de planos ou pontos que precisem de destaque.
- Não contornar automaticamente todos os objetos ou detalhes internos.
- Diferenciar materiais e volumes também por blocos de cor.
- Evitar detalhes mínimos que desapareçam ou criem ruído durante o movimento.

### 2.3 Cor

- Usar cores vibrantes com equilíbrio; não aplicar saturação máxima a todos os elementos.
- Reservar contrastes fortes para personagem, interações, itens coletáveis, perigos e pontos de interesse.
- Manter grandes áreas de terreno relativamente calmas para permitir que personagens e objetos se destaquem.
- Diferenciar materiais próximos por matiz, luminosidade ou saturação, e não apenas pelo contorno.
- Permitir paletas específicas por bioma, mantendo coerência de contraste e acabamento.

### 2.4 Luz e sombra

- Priorizar sombreamento simples, normalmente com cor-base e uma sombra.
- Acrescentar um tom de luz somente quando ajudar a explicar a forma.
- Manter direção de luz consistente dentro de um mesmo conjunto de recursos.
- Sombras projetadas devem ser discretas e não podem ser confundidas com obstáculos ou áreas sólidas.
- Iluminação dinâmica complexa não é requisito do padrão visual-base atual.

### 2.5 Pixel e escala

- O terreno utiliza tile-base de 16 × 16 pixels.
- Sprites podem ter dimensões variadas; não devem ser forçados a caber em 16 × 16.
- Preservar nitidez e aparência pixelada; evitar redimensionamento fracionário que borre os pixels.
- Avaliar os recursos na escala real do jogo, não somente ampliados no editor.
- Manter pontos de apoio, origem visual e alinhamento coerentes para objetos posicionados no mundo.

### 2.6 Leitura e hierarquia

- O jogador deve continuar distinguível sobre grama, areia, caminhos e vegetação.
- Caminhos, obstáculos, água, objetos interativos e decoração precisam ser visualmente distinguíveis.
- Itens coletáveis e perigos devem ter leitura clara sem depender exclusivamente do HUD.
- Evitar excesso de flores, partículas, marcas e microtexturas em áreas extensas.
- Árvores, tendas, rochas e estruturas devem ter silhuetas legíveis sem esconder informações essenciais.

## 3. Pipeline atual de recursos

O projeto utiliza sprites PNG individuais em `content/Sprites/`. O sistema visual procura os arquivos esperados e mantém desenhos de fallback em `Art.cs` quando um PNG correspondente não está disponível.

Regras para esse pipeline:

- Preservar transparência quando ela fizer parte do recurso.
- Manter nomes de arquivo consistentes com as chaves esperadas pelo jogo.
- Dimensões são variáveis; não redimensionar todos os sprites para 16 × 16.
- Ao alterar dimensões de um sprite usado no Tiled, revisar o tileset de coleção `objetos.tsj`, a posição de origem e as dimensões de colisão/interação relacionadas.
- Evitar duplicatas que diferem apenas por maiúsculas/minúsculas.
- Antes de remover um PNG, verificar se o jogo depende dele e se o fallback é visualmente aceitável.

O tileset de terreno continua separado dos sprites individuais e utiliza a grade de 16 × 16 pixels. O Tiled também utiliza um tileset de coleção de imagens para objetos.

## 4. Inventário visual atual

O pacote de referência analisado contém 53 arquivos PNG em `content/Sprites/`, além do tileset de terreno `content/Tilesets/terreno.png` e do tileset de coleção `content/Tilesets/objetos.tsj`.

O inventário é uma fotografia do estado atual do projeto, não uma lista de dimensões obrigatórias nem uma certificação de que cada recurso já atende integralmente ao padrão.

Ao acrescentar novos recursos, atualizar este inventário quando isso ajudar a rastrear dependências, famílias visuais ou arquivos que precisam de revisão.

## 5. Especificações ainda pendentes

A direção visual geral está aprovada, mas os seguintes detalhes ainda precisam de exemplos concretos:

- Paleta definitiva da Costa Verde, com códigos de cor para grama, areia, água, terra, rocha, madeira e vegetação.
- Proporções de referência para jogador, NPCs, inimigos, árvores e construções.
- Direção exata da luz e padrão de sombra por família de recursos.
- Densidade de detalhes por tile e por sprite.
- Padrão de animação: quantidade de quadros, duração, pivô e organização de spritesheets.
- Critérios específicos de contraste para interações, itens coletáveis e perigos.
- Quais recursos existentes serão mantidos, retrabalhados ou substituídos.

Não presumir que todos os recursos atuais já atendem integralmente ao padrão. Eles são o ponto de partida para a avaliação.

## 6. Critérios de aprovação de novos recursos

Um recurso ou conjunto visual deve ser aprovado quando:

- respeitar a direção de pixel art clássico + estilizado;
- usar contornos seletivos, cores vibrantes equilibradas e sombras simples;
- apresentar silhueta e função reconhecíveis na escala real do jogo;
- manter contraste adequado com o terreno e com os elementos próximos;
- não introduzir ruído visual excessivo;
- funcionar visualmente durante o movimento e nas condições reais do jogo;
- ser aprovado pelo responsável pelo projeto.

## 7. Próxima etapa de consolidação visual

Usar o Acampamento CV01 como cena-piloto. Selecionar uma pequena amostra representativa:

1. grama e variações de terreno;
2. transição entre grama e areia;
3. árvore e arbusto;
4. pedra;
5. estrutura do acampamento;
6. personagem e NPC.

Fluxo recomendado:

1. Selecionar recursos atuais que representem bem a direção aprovada.
2. Avaliar forma, contorno, cor, sombra e contraste na escala real.
3. Definir uma paleta-base com amostras concretas.
4. Ajustar apenas os recursos necessários, sem refazer tudo por princípio.
5. Validar a cena no jogo com o personagem em movimento.
6. Registrar exemplos aprovados neste guia antes de propagar o padrão aos outros setores.

A direção visual geral está consolidada. Esta etapa transforma a direção em uma referência visual reproduzível para a produção de novos recursos.
