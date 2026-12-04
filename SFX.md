# Efeitos sonoros gravados

Fontes para seleção local (escutar antes de escolher):
- HaelDB — Male Grunt/Yelling sounds (CC0 ou OGA-BY 3.0): https://opengameart.org/content/male-gruntyelling-sounds
- StarNinjas — 20 Sword Sound Effects (Attacks and Clashes), CC0: https://opengameart.org/content/20-sword-sound-effects-attacks-and-clashes
- Medieval sound effects - Weapon Textures, Ben Jaszczak e Brian Nelson, CC0: https://opengameart.org/content/medieval-sound-effects-weapon-textures
- artisticdude — Swishes Sound Pack, CC0: https://opengameart.org/content/swishes-sound-pack
- Alternativa vocal VoiceBosch, CC-BY-SA 4.0: https://opengameart.org/content/effort-sounds-male-audio-pack — se utilizada, atribuir e disponibilizar adaptações sob a mesma licença.

Extraia e recorte os WAV/OGG em arquivos individuais, um golpe ou grito por arquivo. Coloque em Assets/MiniMyHeroes/Art/Resources/Sfx/<bank>/, com qualquer nome. Bancos: slash (corte no ar), heavy (golpe pesado), hit (impacto), parry (metal contra metal), hurt (dano recebido), warcryFury (grito longo), warcryCombo (grito curto). O runtime escolhe aleatoriamente entre arquivos sem repetir imediatamente. Os bancos são carregados ao iniciar o jogo; reinicie Play após importar. Músicas permanecem inalteradas. Não há binários de áudio externo neste commit; sintetizador continua como fallback. Registre os autores e os arquivos efetivamente usados no README antes da entrega.

Importador: `powershell -File .\Tools\Import-Sfx.ps1` (na raiz). Baixa os ZIPs CC0 dos três pacotes pequenos para uma pasta temporária, copia os cortes e choques individuais em bancos, e extrai vozes em `Downloads` temporário indicado pelo script. Escolha manualmente gritos de esforço/guerra, não de dor, e copie nas pastas de voz. O script não sobrescreve arquivos existentes. As amostras não foram ouvidas remotamente.

## v0.7.2 — vozes de ataque

`powershell -ExecutionPolicy Bypass -File .\Tools\Import-Voices.ps1` importa [5 male attack voices](https://opengameart.org/content/5-male-attack-voices), por remaxim, [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). Arquivos originais ficam em Resources/Sfx/warcryShared. Se os bancos personalizados estiverem vazios, o jogo usa a metade de maior duração para Fúria e a metade mais curta para Combo. Bancos personalizados têm prioridade. Reprodução com pequenas alterações de pitch; as gravações e eventuais adaptações distribuídas devem manter CC BY-SA 3.0 e a atribuição. O código do jogo não é relicenciado por essa inclusão. As gravações não foram escutadas nem importadas remotamente; verifique localmente. Console mostra contagens de cada banco.

## Vozes aprovadas pelo desenvolvedor (v0.7.2)

- Fúria: [Male Yelling out a War Cry 4 - WITHOUT reverb.wav](https://freesound.org/people/WelvynZPorterSamples/sounds/621335/), WelvynZPorterSamples / Welvyn Z Porter, [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Original WAV, 7,722 s; Freesound exige login para baixar o original.
- Combo: [05._effort_grunt_male.wav](https://opengameart.org/content/effort-sounds-male-audio-pack), VoiceBosch, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). Original WAV, sem adaptação nesta atualização. Manter a atribuição e licença junto da gravação distribuída; adaptações sob a mesma licença.

Baixe os dois WAVs originais e execute, com os caminhos reais dos arquivos:

```powershell
powershell -ExecutionPolicy Bypass -File .\Tools\Import-SelectedVoices.ps1 -Fury "C:\caminho\grito4.wav" -Combo "C:\caminho\05._effort_grunt_male.wav"
```

O script verifica o cabeçalho WAV, preserva outros áudios e cria os nomes fixos Fury_WarCry04.wav e Combo_Effort05.wav nos bancos correspondentes. O jogo dá prioridade a esses nomes e mantém pitch original. Um grito novo interrompe o anterior. Nenhum binário externo foi incluído por este commit; ainda é necessário importar os arquivos locais. As vozes anteriores ficam como fallback. Créditos de voz adicionados à tela final.
