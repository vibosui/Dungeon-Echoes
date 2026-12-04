# Dungeon Echoes v0.8 — arquitetura

Objetivo: manter a jogabilidade aprovada, reduzir acoplamento e separar regras testáveis da apresentação; não adicionar classes novas nesta entrega.

## Fluxo

`DungeonGame.Update` coordena estado, entrada e ordem de ticks. Componentes Unity existentes mantêm GUIDs, referências e cenas. O estado da partida continua no orquestrador; arquivos partial apenas organizam a integração (não são serviços independentes).

- `DungeonGame.Combat`: ataques, resolução de dano, projéteis, parry e efeitos de contato. `CombatRules`: cálculos determinísticos de dano, recuperação e colisão.
- `DungeonPlayer.Abilities`: liga input, feedback e ação de ataque à máquina de estado `WarriorAbilityState`; `SecondaryResource`: consumo e regeneração do Ímpeto.
- `DungeonGame.Progression` / `World`: sala, escolha, aprimoramento, passagem, inimigos e drops.
- `DungeonGame.Loading`: preparação de sprites e cristais. `Camera`, `UI`, `Presentation`: câmera, HUD, som e diálogos.
- `DungeonGame.BossEncounter`: coordena a transferência do cristal e a cinemática. `BossPhaseController`: limiares e token de cura única. `DungeonEnemy.Boss`: padrões anteriores e controle do ataque atual. `BossAttackDirector`: sequência independente de padrões. `IBossElementalAttack`: ciclo de vida Tick/Cancel; três estratégias concretas, cada uma proprietária dos seus avisos e perigos.

## Invariantes

- Limites 50% e 25% não podem ser ultrapassados por um golpe. Cura única de 25% da vida máxima ao assumir a forma elemental. Estado é reiniciado em nova jornada.
- Habilidades elementais existem somente quando o chefe possui cristal. O ataque ativo é cancelado na transição, derrota, morte ou destruição do chefe. Danos respeitam invulnerabilidade e multiplicador de dificuldade.
- A mesma instância do cristal e companheiro é transferida, conforme v0.7.3.
- Não mudar recursos, custos ou recargas aprovados. Não regenerar cena.

## Validação

Menu Unity: Tools > Dungeon Echoes > Validate v0.8 Rules. Exercita classes puras e cálculos; a compilação do Unity e os testes de integração ainda devem ser realizados localmente. Testar três formas, dois aprimoramentos, três dificuldades, reinício, retorno ao menu e build Windows.

## Limites

Esta é uma refatoração incremental, não uma reescrita completa com DI, ECS ou bus global de eventos. As integrações ainda usam o orquestrador DungeonGame. As estratégias e estados independentes podem ser ampliados depois sem alterar as referências serializadas da cena. A criação de assets artísticos e os áudios externos permanecem como na v0.7.
