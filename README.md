# Dungeon Echoes

**Versão 0.4 — relatório de progresso do projeto final**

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

## O que ainda falta

**A modelagem do objeto 3D personalizado no Blender, requisito obrigatório da disciplina, ainda está pendente.** Os recursos experimentais de modelagem presentes no repositório não representam a conclusão dessa etapa. O objeto definitivo deverá ser modelado e integrado ao jogo.

Também estão previstas melhorias nas animações, refinamento artístico, balanceamento, testes finais e geração da versão executável.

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

O protótipo foi testado localmente pelo desenvolvedor. Ainda é necessário concluir a validação de colisões, mira, transições, desempenho, efeitos elementais e condições de vitória/derrota antes da entrega final. A iluminação utiliza brilhos estilizados, não sombras físicas em tempo real.

## Referências

- [Unity — documentação](https://docs.unity3d.com/)
- [Blender — documentação](https://docs.blender.org/)
- My Heroes: referência de combate, progressão e organização das masmorras.
- Hades: referência de ambientação e perspectiva.

Projeto em desenvolvimento para fins acadêmicos.
