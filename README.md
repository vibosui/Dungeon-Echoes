# Dungeon Echoes

**Versão 0.5 — Elemental Awakening (em validação)**

Projeto acadêmico da disciplina de Desenvolvimento de Jogos e Modelagem 3D (Opção 1 — jogo no Unity). Dungeon Echoes é um RPG de ação para computador, inspirado em My Heroes, com elementos de dungeon crawler, bullet hell e roguelite. O cenário adota uma perspectiva 2.5D inspirada em Hades.

## Demonstrações

Os dois registros de gameplay da versão atual estão disponíveis na pasta [Records](Records/):

| Registro | Arquivo |
| --- | --- |
| Teste 001 | [DungeonEchoes_Test001.mp4](Records/DungeonEchoes_Test001.mp4) |
| Teste 002 | [DungeonEchoes_Test002.mp4](Records/DungeonEchoes_Test002.mp4) |

Os vídeos são armazenados com Git LFS. Caso a prévia não esteja disponível no navegador, baixe o arquivo pela página correspondente ou utilize `git lfs pull`.

## Progresso do desenvolvimento

- **v0.1 — Fundação:** movimentação, ataque em leque, cura, combo especial, inimigos, chefe e duas fases.
- **v0.2 — Feedback de combate:** barras de vida, números de dano, animações do personagem e orbes de vida, velocidade e recarga.
- **v0.2.1 — Progressão:** experiência, níveis e escolha de aprimoramento entre corte amplo e lâmina de energia.
- **v0.3 / v0.3.1 — Masmorra:** salas conectadas, portas, caminhos em direções variadas, minimapa, sequência de três golpes e encantamentos aplicados aos ataques básicos e especiais.
- **v0.4 — Identidade visual:** paredes volumétricas, sombras de contato, texturas procedurais, pilares, tochas animadas, partículas, salas com dimensões distintas, portões animados, antecâmara de descanso e arena do chefe.

A estrutura da masmorra é gerada por scripts C#. A lógica de combate e colisão permanece em duas dimensões, enquanto a representação visual utiliza câmera ortográfica inclinada e elementos com volume. A iluminação ambiental é estilizada por sprites e efeitos animados.

## v0.5 — Cristais elementais personalizados

Os três cristais de fogo, gelo e raio foram modelados manualmente no Blender pelo desenvolvedor. Os arquivos editáveis estão em [Blender/Crystals](Blender/Crystals/), e os FBX foram integrados ao código do jogo em `Assets/MiniMyHeroes/Art/Models/Resources/ElementalCrystals/`, preservando os GUIDs originais. O cristal escolhido orbita, flutua e gira ao redor do guerreiro. Auras, cortes, projéteis e impactos possuem formas e partículas distintas por elemento. O código não altera o dano, a cura ou os efeitos de status existentes.

Os vídeos em Records correspondem ao relatório de progresso anterior; o vídeo final será gravado após a validação da v0.5.

## O que ainda falta

Validar a importação e renderização dos três modelos personalizados no Unity e no executável, testar as seis combinações de elemento e aprimoramento, realizar o balanceamento final e gravar o vídeo de apresentação.

## Como executar

1. Instale o Unity **6000.5.6f1** (Unity 6.5) e o Git LFS.
2. Clone o repositório:

   ```bash
   git clone https://github.com/vibosui/Dungeon-Echoes.git
   cd Dungeon-Echoes
   git lfs pull
   ```

3. Adicione a pasta do projeto ao Unity Hub e abra com a versão indicada.
4. Abra a cena `Assets/MiniMyHeroes/Generated/DungeonEchoes.unity`.
5. Pressione **Play**. Não é necessário regenerar a cena.

Os parâmetros de balanceamento e apresentação estão em `Assets/MiniMyHeroes/Generated/Balance.asset`.

## Controles

| Entrada | Ação |
| --- | --- |
| WASD ou setas | Movimentação |
| Mouse | Mira |
| Botão esquerdo | Ataque básico (sequência de três golpes) |
| Q | Recuperação de vida |
| E ou botão direito | Combo especial |
| 1, 2, 3 | Escolhas de artefato e aprimoramento (conforme opções disponíveis) |
| R | Reiniciar partida |

## Estrutura

- `Assets/MiniMyHeroes/Runtime/`: sistemas de gameplay, geração visual e interface.
- `Assets/MiniMyHeroes/Editor/`: ferramentas de geração da cena.
- `Assets/MiniMyHeroes/Generated/`: cena e parâmetros de balanceamento.
- `Blender/`: experimentos e scripts de modelagem.
- `Records/`: registros do progresso.

## Validação e próximas etapas

As versões anteriores foram testadas localmente pelo desenvolvedor; a integração da v0.5 aguarda validação local. Ainda é necessário concluir a validação de colisões, mira, transições, desempenho, efeitos elementais e condições de vitória/derrota antes da entrega final. A iluminação utiliza brilhos estilizados, não sombras físicas em tempo real.

## Referências

- [Unity — documentação](https://docs.unity3d.com/)
- [Blender — documentação](https://docs.blender.org/)
- My Heroes: referência de combate, progressão e organização das masmorras.
- Hades: referência de ambientação e perspectiva.

Projeto em desenvolvimento para fins acadêmicos.

## Checklist v0.5

- [ ] Os três FBX aparecem na seleção, sem mensagens de fallback.
- [ ] Cada cristal segue e orbita o jogador, gira e flutua entre salas.
- [ ] Auras distintas, cortes, estocada, combo, lâminas de energia e impactos de fogo/gelo/raio.
- [ ] Raio em cadeia possui descarga ramificada; fogo/gelo possuem efeitos de status visíveis.
- [ ] Reinício remove os cristais, auras e efeitos; vitória/derrota continuam funcionando.
- [ ] Builds de Windows carregam os modelos via Resources sem depender do Editor.
- [ ] Validar desempenho e gravar apresentação final.
