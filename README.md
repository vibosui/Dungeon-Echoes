# Dungeon Echoes

**Versão 1.0 — Echoes of the Sanctuary (candidata à entrega)**

Projeto acadêmico da disciplina de Desenvolvimento de Jogos e Modelagem 3D (Opção 1 — jogo no Unity). Dungeon Echoes é um RPG de ação para computador, inspirado em My Heroes, com elementos de dungeon crawler, bullet hell e roguelite. O cenário adota uma perspectiva 2.5D inspirada em Hades.

## Demonstrações

Os dois registros históricos de gameplay da v0.4 estão disponíveis na pasta [Records](Records/):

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

Os três cristais de fogo, gelo e raio foram modelados manualmente no Blender pelo desenvolvedor. Os arquivos editáveis estão em [Blender/Crystals](Blender/Crystals/), e os FBX foram integrados ao código do jogo em `Assets/MiniMyHeroes/Art/Models/Resources/ElementalCrystals/`, preservando os GUIDs originais. O cristal escolhido orbita, flutua e gira ao redor do guerreiro. Auras, cortes, projéteis e impactos possuem formas e partículas distintas por elemento. Na v0.5, o código preservou as fórmulas de dano e status; a v0.6 introduz o balanceamento descrito abaixo.

Os vídeos em Records correspondem ao relatório de progresso anterior; o vídeo final da v1.0 será gravado pelo desenvolvedor após a validação.

## O que ainda falta

Validar a versão candidata v1.0 no Unity e no build Windows, conferir os créditos e o áudio, preparar a demonstração presencial e gravar o vídeo final. As versões anteriores foram validadas localmente pelo desenvolvedor.

## Como executar

1. Instale o Unity **6000.5.6f1** (Unity 6.5) e o Git LFS.
2. Clone o repositório:

   ```bash
   git clone https://github.com/vibosui/Dungeon-Echoes.git
   cd Dungeon-Echoes
   git switch main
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
| Q | Fúria: roubo de vida temporário |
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

As versões anteriores foram testadas localmente pelo desenvolvedor. A v1.0 está em validação final; a compilação e o build devem ser executados localmente. A iluminação utiliza brilhos estilizados, não sombras físicas em tempo real.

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

## v0.6 — Guardian's Fury

- Fúria (Q): 6 s, 25% de roubo de vida sobre dano direto efetivamente causado e dano em cadeia; queimadura periódica não gera cura. Recarga de 20 s. Sem cura automática ao ativar.
- Nível 2: +20 HP máximo e atual. Inimigos comuns ganham +16% de HP base por sala (100%, 116%, 132%, 148%); chefe possui vida independente.
- Corte amplo: destrói projéteis inimigos que intersectam o setor no instante de resolução do golpe básico ou especial. Lâmina de energia: mantém alcance e perfuração, com fator adicional de dano 0,80.
- Antecâmara: estátua de descanso, ativação por proximidade, uma vez por partida, recupera todo o HP e zera recargas de Q/E e ataque básico.
- Malak, o Guardião do Santuário: introdução de 3,2 s com pausa no combate, zoom, barras cinematográficas e nome; quatro padrões incluindo salto com alvo fixo telegrafado por 1,1 s, dano de 23 em raio de 1,85. Invulnerável a golpes diretos durante o voo; queimadura já aplicada continua.
- Sprites próprios de 28 px para inimigos comuns e 40 px para chefe, com idle e caminhada. Aura de raio mais discreta, fogo com brasas e chamas pontiagudas, gelo com estilhaços e flocos. Projéteis e rastros usam a mesma geometria de referência e elevação.
- Cristal de raio: alinhamento pelo eixo mais longo do FBX, orientação de face e balanço limitado caso a malha seja fina. Materiais têm contraste mais suave, shader de duas faces. Nenhuma alteração no arquivo de modelo original; malha quase planar pode requerer correção no Blender.

### Validação v0.6

- [ ] Compilação, shader e seleção dos três cristais; conferir o cristal de raio de vários ângulos.
- [ ] Fogo/gelo/raio distinguíveis; auras e projéteis centralizados em todas as direções.
- [ ] Fúria não cura sem acertar, cura proporcional ao dano efetivo e termina no tempo correto.
- [ ] Vida máxima aumenta apenas uma vez; escala de HP por sala e dano de energia.
- [ ] Corte amplo destrói projéteis no setor, inclusive no combo; energia não bloqueia balas.
- [ ] Santuário restaura vida e recargas uma vez e reinicia com nova partida.
- [ ] Boss intro pausa combate, zoom e texto aparecem, controle volta sem dano injusto.
- [ ] Salto indica destino, dano apenas na aterrissagem; esquiva funciona; sprites animam.
- [ ] Vitória, derrota, reinício e build Windows.

Revisão estática; execução e renderização no Unity devem ser testadas localmente.

## v0.6.1 — dificuldade e refinamento

Menu inicial com Normal (multiplicadores originais), Difícil (HP 1,38; dano 1,25; velocidade inimiga 1,10; velocidade projétil 1,15; intervalo 0,83) e Pesadelo (1,85; 1,60; 1,22; 1,32; 0,68). R reinicia na dificuldade escolhida; tela de fim permite retornar ao menu. O escalonamento de HP também afeta o chefe. XP e quantidade de inimigos não mudam.

Arqueiros substituem conjuradores, com flechas e preparação visível. Sentinelas sinalizam o golpe antes de atacar em vez de causar dano por contato imediato. Malak tem preparação de ataque, além do salto anterior. Arte procedural com armadura facetada, sombreamento e novos quadros de ataque para herói, inimigos e chefe (56/88 px). Estátua alada no centro da antecâmara, pedestal volumétrico e figura esculpida representada por sprite. Efeitos básicos de fogo e gelo reforçados; aura elétrica gera arcos ramificados efêmeros em vez de quatro barras fixas. Sem alteração das fórmulas de dano elemental e fúria.

O FBX de raio corrigido localmente precisa ser commitado pelo desenvolvedor. A atualização não modifica arquivos FBX nem cena/Balance.asset. Próximas etapas: v0.7 áudio licenciado, fala do chefe e créditos; v0.8 seleção de classes. Testar menu, dificuldades, esquiva, flechas, animações, estátua central, partículas, reinício, build. Revisão estática; sem execução Unity.

## v0.7 — Echoes of the Abyss

- Guerreiro com Ímpeto (100 máximo, 65 inicial, 8/s, ganho por dano efetivo e dano recebido). Q custa 35, E custa 45; recargas mínimas 2 e 1,5 s. Q não acumula; fúria mantém 6 s e 25% lifesteal. Santuário enche o recurso. Orbes de recarga não são mais gerados.
- Malak: seis padrões (três bullet hell, salto, dash telegrafado e slam circular com projéteis). Aos 50% de HP, o dano é limitado para iniciar a transformação, o cristal é roubado, a aparência e ataques do chefe mudam. Aos 25%, uma segunda transição devolve o cristal. Fogo causa queimadura; gelo lentidão; raio deixa uma descarga telegrafada. Cinemáticas pausam gameplay e limpam ataques pendentes. Fala inicial, transformação e recuperação com texto progressivo e síntese de voz. Arte procedural facetada 128 px para Malak, 112 px para guerreiro, 256 px para estátua; movimentos suavizados, mais quadros de caminhada/ataque.
- HUD com ícones e barra de Ímpeto, menu simplificado, orbes redesenhados, hit effects, painel de vitória/derrota com estatísticas e créditos. Sons originais sintetizados em C# para gameplay e gritos estilizados; não são gravações humanas. Músicas externas devem ser importadas com os nomes abaixo.

### Música CC0 (importação necessária)

Baixar os originais nas páginas (não usar o remix GPL de Determined Pursuit):
- [Dark Cavern Ambient](https://opengameart.org/content/dark-cavern-ambient), Paul Wortmann, arquivo 002 (loop), salvar como `DarkCavern.ogg`.
- [Col Legno](https://opengameart.org/content/col-legno), Vehicle, salvar como `ColLegno.wav`.
- [Determined Pursuit](https://opengameart.org/content/determined-pursuit-epic-orchestra-loop), Emma_MA, salvar como `DeterminedPursuit` mantendo a extensão de áudio original compatível com Unity.

Colocar em `Assets/MiniMyHeroes/Art/Resources/Music/`. Os nomes sem extensão são usados pelo Resources.Load. O diretor de áudio faz crossfade; ambiente com volume nominal 0,60 e trilha 0,30 antes do multiplicador global. A ausência dos arquivos gera aviso e não impede jogar. Os SFX são sintetizados no próprio projeto.

### Validação

Testar compilação, os três elementos no chefe, transições de 50/25% inclusive por dano periódico, dash/área, recurso e recargas, UI, diálogos, sons, músicas, vitória/derrota, restart, build. Refatoração total e novas classes ficam para v0.8. O runtime Unity e a qualidade audiovisual não foram verificados remotamente.

Importação opcional automatizada (PowerShell, na raiz): `powershell -ExecutionPolicy Bypass -File .\Tools\Import-Music.ps1`. O script verifica o formato do arquivo e não sobrescreve arquivos existentes. Se o site recusar o acesso, use os links acima. A transformação inclui deslocamento visual do cristal e partículas ascendentes, com câmera focada no guerreiro durante a recuperação.

## v0.7.1 — ajuste de combate e desempenho

- Ímpeto: 3,5/s; ataques básicos geram 16% do dano efetivo, máximo 4 a cada 0,24 s; combo e cadeia não devolvem recurso. Dano recebido gera 12%, máximo 4. Custos preservados.
- Malak: rasterização por primitivas com cache de sprites de 256 px, sem arrays por pixel; pré-aquecimento em frames separados para a forma base no menu e para o elemento escolhido após a seleção. Redesign carmesim, espada maior, placas e detalhes distintos por elemento. Estátua refinada e filtro bilinear. Sem alteração no guerreiro.
- Efeitos de dash e slam persistem mais; emissão de rastro limitada; pulsos de transformação menos frequentes. Banco de provocações sorteadas sem repetir imediatamente. Falas originais mantidas no banco, recuperação fixa.
- Áudio: bancos opcionais de gravações em Resources/Sfx, variação de amostra e pitch, sons sintéticos de fallback menos tonais. Importação dos arquivos reais ainda necessária; consulte SFX.md. Perfil de desempenho e qualidade visual precisam de teste local.

Correção de diálogo v0.7.1: a resposta do guerreiro ao recuperar o cristal corresponde à provocação sorteada de Malak aos 50% de vida, em vez de uma frase fixa. As falas e os tempos da cinemática permanecem independentes da lógica de combate.

## v0.7.2 — impacto e ascensões

Formas de Malak com silhuetas, materiais, mantos, capacetes e lâminas diferentes; camada animada reutilizável de chamas, cristais ou descargas. Cache de 256 px e pré-aquecimento preservados. Impactos direcionais com estrela de contato, recoil visual, tremor curto de câmera e camada sonora grave; não altera tempo global nem dano. Voz de habilidades em fonte separada, redução temporária da música e importador automático opcional de gravações (remaxim, CC BY-SA 3.0; detalhes em SFX.md). Nenhuma alteração no balanceamento. Testar Unity e áudio localmente.

## v0.7.3 — polimento do santuário e transferência do cristal

Preparação antecipada de sprites elementais em uma única corrotina, com intervalo entre quadros; modelos de seleção preparados individualmente na primeira sala/menu. O cristal escolhido é reaproveitado sem recarregar FBX ou materiais; o mesmo companheiro é reparentado na transferência aos 50% e aos 25%, com aura suspensa durante o voo e reativada no novo dono. Fallback preservado para casos sem companheiro. Nova estátua procedural de 256 px com penas sobrepostas, manto esculpido, auréola e gema. Sem alterações de balanceamento, áudio ou skins de Malak. Validar os três cristais, reinício e build; ganhos de desempenho dependem de medição local.

Ajuste de conforto v0.7.3: tremor de câmera reduzido (0,012 básico; 0,035 pesado), duração 75 ms com decaimento quadrático e intervalo mínimo de 180 ms entre acionamentos. Acertos sucessivos não prolongam o tremor ativo. Áudio e demais efeitos de impacto preservados.

Ajuste de carregamento v0.7.3: a geração dos sprites elementais e dos frames de guerreiro/inimigos ocorre atrás de uma tela de preparação no menu, com progressão por frame; a dificuldade só inicia quando os recursos e os três previews estão prontos. O menu transfere os previews existentes para a nova partida. Reinícios aguardam a preparação antes de liberar o combate. Não há corrotina de pré-aquecimento concorrendo com a primeira sala. A duração real de inicialização e o desempenho ainda precisam ser medidos no Unity.

## v0.8 — The Guardian Ascendant

Sem novas classes. Guerreiro e balanceamento aprovado preservados. Ao roubar o cristal, Malak recupera uma única vez 25% da vida máxima (50 → 75%). O cristal retorna em 25%; total de dano necessário 125% da vida máxima. Forma elemental: habilidade exclusiva garantida primeiro, depois a cada três ataques normais. Fogo: três zonas de erupção, 0,9 s de aviso, 2,2 s de área persistente. Gelo: quatro faixas perigosas e uma segura, aviso 1,25 s, dano único e resíduo visual. Raio: três descargas sequenciais mirando a posição atual, aviso 0,65 s, seis projéteis por descarga. Dano base 14/24/18, multiplicadores anteriores continuam valendo. Ajustáveis no DungeonSettings.

Refatoração incremental: DungeonGame dividido por combate, progressão, câmera, mundo, carregamento, UI, apresentação e encontro de chefe. DungeonEnemy separa padrões do chefe; DungeonPlayer separa habilidades. CombatRules centraliza cálculos de dano, arcos e distâncias; BossAttackDirector e BossPhaseController mantêm estado independente; IBossElementalAttack separa padrões elementais e ciclo de vida. Buffer de inimigos reutilizado para evitar ToArray a cada frame. Corrigido retorno ao menu após uma partida com cristal escolhido (previews são preparados novamente). Sem mudanças de GUID nos scripts existentes e sem regeneração da cena.

Validação estática apenas neste ambiente; rodar a checagem de regras em Unity e o checklist local antes de finalizar. Áudios importados localmente devem ser preservados e incluídos no build com as licenças em SFX.md.

A lógica de recarga, consumo e sequência tripla do guerreiro está em `WarriorAbilityState` (sem MonoBehaviour); a apresentação é aplicada pelo `DungeonPlayer.Abilities`. No Unity, execute **Tools > Dungeon Echoes > Validate v0.8 Rules** para as verificações determinísticas de combate, Ímpeto, habilidades e fases. Os testes não substituem a validação de cena, VFX e build. Consulte ARCHITECTURE.md.

Correção de compilação v0.8: referência ao campo `s` de DungeonEnemy, busca de AudioListener sem ordenação desnecessária e remoção de contador não utilizado. Para a v1.0: incluir nos créditos o desenvolvedor e a menção «Ajudante especial: o grande Cairn»; nenhuma mudança na tela de créditos nesta correção.

## v0.8.1 — refinamento das habilidades elementais

Arte dedicada (128 px, filtragem bilinear, pré-carregamento no menu) para selos, lava, erupções, gelo facetado e raios ramificados. Fogo: três áreas com raio 1,85, fissuras e colunas animadas. Gelo: preserva as cinco faixas e dano único, com fileiras de cristais grandes emergindo do chão e resíduo de 1,65 s. Raio: três descargas com área central de raio 1,65 e duas faixas de perigo cruzadas, aviso padrão 0,85 s e resíduo de 0,70 s; continua liberando seis projéteis. Áreas visíveis correspondem à lógica de dano, sem dano extra no resíduo do gelo/raio. Ajustes de raio e largura no DungeonSettings. Valores antigos serializados de bossLightningWarning podem requerer ajuste no Inspector. Sem alterações em cura, skins ou habilidades do guerreiro. Validar visual, esquiva e performance no Unity.

## v1.0 — Echoes of the Sanctuary

Créditos rolantes após vitória (6 s para visualizar o resultado, com opção de pular/rever), cronologia de v0.1 a v1.0, desenvolvimento e direção criativa: Vinícius Bocca; ajudante especial: o grande Cairn. Trilha de exploração durante os créditos, com fontes e licenças. Tela e ícones exclusivos dos dois aprimoramentos, rastro mais amplo no Corte Amplo e nova arte da Lâmina de Energia. Nenhuma alteração no alcance, dano, cadência ou hitbox dos aprimoramentos. O vídeo final será gravado pelo desenvolvedor; os registros anteriores continuam na pasta Records. A entrega é candidata até a validação local da compilação, gameplay e build. Não é necessário regenerar a cena.

### Polimento final dos feitiços

Prisão Glacial: formações de gelo com sete prismas facetados por sprite, névoa e selos de neve, altura e presença visual ampliadas. Julgamento Celeste: raios angulares ramificados, quatro ramos adicionais, descarga pulsante e anel elétrico limitado à área central. Mesmos avisos, dano e regiões perigosas da v0.8.1. Novos sprites pré-carregados e renderizadores reutilizados durante o ataque. Nenhum novo dano no resíduo visual.

### Entrega e dependências locais

A versão de entrega é mantida na `main`. Os áudios foram incluídos no commit `611a8e5`; consulte SFX.md para atribuições e licenças. Quem clonar sem esses arquivos terá os efeitos sintetizados de fallback e ausência das músicas externas. O vídeo final e o build Windows serão produzidos localmente. Não confundir vídeos antigos com a versão final.

## v1.0 — acabamento final do santuário e créditos

Créditos agendados ao vencer, iniciando automaticamente após 3 s em tempo real, com título imediatamente visível e opções de pular/rever. A cronologia informa intervalos aproximados entre marcos registrados no Git (não horas trabalhadas), documentados em DEVELOPMENT_TIMELINE.md. A v0.2 não possui commit separado; o intervalo até v0.2.1 reúne ambas. O santuário apresenta uma cinemática de 4,8 s, cura única e câmera dedicada. A trilha Col Legno ganha destaque na antecâmara (0,72 nominal, ambiente 0,12); não foi adicionada música nova. A base da estátua tem colisão planar, mantendo passagem pelas laterais. Sem alteração nos ataques, dano ou dificuldade. Compilação e build deste patch devem ser validados localmente.
