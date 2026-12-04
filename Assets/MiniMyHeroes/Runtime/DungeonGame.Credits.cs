using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        bool creditsActive,creditsPlayed;
        float creditsAge;
        float victoryDeadline;
        const float ScrollSpeed=48f;
        const float EntryHeight=126f;
        static readonly string[] VersionIntervals={"Marco inicial","Sem marco separado","~ 47min (v0.2 e v0.2.1)","~ 5d 12h 57min","~ 24min","~ 35min","~ 23h 10min","~ 24min","~ 28min","~ 45min","~ 31min","~ 14min","~ 16min","~ 14min","~ 11min","~ 6h 19min até inclusão do áudio"};
        static readonly string[,] Timeline={
            {"v0.1 — Fundação","O primeiro guerreiro, os inimigos, os ataques e a primeira batalha final."},
            {"v0.2 — Feedback de combate","Barras de vida, números de dano, animações e orbes."},
            {"v0.2.1 — Progressão","Experiência, níveis, Corte Amplo e Lâmina de Energia."},
            {"v0.3 — Masmorra","Salas conectadas, passagens, portões e minimapa."},
            {"v0.3.1 — Caminhos da masmorra","Rotas variadas, câmera inclinada, pedra e ataques em três estágios."},
            {"v0.4 — Identidade visual","Paredes volumétricas, iluminação, sombras e antecâmara de descanso."},
            {"v0.5 — Cristais elementais","Três cristais modelados no Blender e encantamentos de fogo, gelo e raio."},
            {"v0.6 — Guardian's Fury","Fúria, roubo de vida, santuário e introdução cinematográfica de Malak."},
            {"v0.6.1 — O Guardião","Três dificuldades, arqueiros, novos personagens e efeitos elementais."},
            {"v0.7 — Echoes of the Abyss","Ímpeto, trilha sonora, roubo do cristal e ascensão de Malak."},
            {"v0.7.1 — Combat, Art & Performance Refinement","Armadura carmesim, desempenho, equilíbrio e gravações de espada."},
            {"v0.7.2 — Elemental Ascension & Combat Impact","Formas elementais distintas, golpes com peso e gritos de guerra."},
            {"v0.7.3 — Sanctuary Polish","Nova estátua, cristal reutilizado, carregamento e câmera refinados."},
            {"v0.8 — The Guardian Ascendant","Refatoração, cura de Malak e três habilidades elementais exclusivas."},
            {"v0.8.1 — Elemental Cataclysm","Erupções, prisão glacial e julgamento celeste redesenhados."},
            {"v1.0 — Echoes of the Sanctuary","Acabamento final, história do desenvolvimento e uma jornada completa."}
        };
        void ResetCredits(){creditsAge=0;victoryDeadline=0;creditsPlayed=creditsActive=false;}
        void ScheduleVictoryCredits(){victoryDeadline=Time.unscaledTime+3f;}
        void StartCredits(){creditsAge=0;creditsPlayed=true;creditsActive=true;}
        void TickCredits(float dt){
            if(Current!=State.Won){creditsActive=false;return;}
            if(!creditsPlayed){if(victoryDeadline<=0)ScheduleVictoryCredits();if(Time.unscaledTime>=victoryDeadline)StartCredits();}
            if(creditsActive){creditsAge+=dt;if(creditsAge>=CreditsDuration)creditsActive=false;}
        }
        static float CreditsDuration=>(85+370+Timeline.GetLength(0)*EntryHeight+480)/ScrollSpeed;
        void DrawRollingCredits(){
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.018f,.019f,.031f,1));
            var heading=new GUIStyle(center){fontSize=29};heading.normal.textColor=new Color(.95f,.76f,.44f);
            var body=new GUIStyle(small){fontSize=17,alignment=TextAnchor.MiddleCenter,wordWrap=true};
            body.normal.textColor=new Color(.83f,.85f,.89f);
            var sub=new GUIStyle(center){fontSize=20};sub.normal.textColor=new Color(.95f,.90f,.82f);
            var accent=new Color(.73f,.54f,.30f,.65f);
            GUI.BeginGroup(new Rect(0,43,960,443));
            float y=85-creditsAge*ScrollSpeed;
            GUI.Label(new Rect(0,y,960,48),"DUNGEON ECHOES",heading);
            GUI.Label(new Rect(0,y+56,960,28),"ECHOES OF THE SANCTUARY",sub);
            GUI.Label(new Rect(0,y+116,960,24),"Desenvolvimento e direção criativa",body);
            GUI.Label(new Rect(0,y+144,960,38),"Vinícius Bocca",heading);
            GUI.Label(new Rect(0,y+210,960,24),"Ajudante especial",body);
            GUI.Label(new Rect(0,y+237,960,36),"O grande Cairn",heading);
            GUI.Label(new Rect(0,y+310,960,34),"A JORNADA DO DESENVOLVIMENTO",sub);
            GUI.Label(new Rect(45,y+344,870,23),"Intervalos entre marcos do Git · incluem pausas, não são horas trabalhadas",body);
            y+=370;
            for(int i=0;i<Timeline.GetLength(0);i++){
                float at=y+i*EntryHeight;
                if(at<-EntryHeight||at>443)continue;
                GUI.Label(new Rect(50,at,860,34),Timeline[i,0],sub);
                GUI.Label(new Rect(100,at+34,760,46),Timeline[i,1],body);
                GUI.Label(new Rect(70,at+80,820,24),VersionIntervals[i],body);
                DungeonHud.Fill(new Rect(420,at+112,120,1),accent);
            }
            y+=Timeline.GetLength(0)*EntryHeight;
            GUI.Label(new Rect(0,y,960,40),"TRILHA SONORA E EFEITOS",heading);
            GUI.Label(new Rect(60,y+48,840,88),"Dark Cavern Ambient — Paul Wortmann (CC0)\nCol Legno — Vehicle (CC0)\nDetermined Pursuit — Emma_MA (CC0)",body);
            GUI.Label(new Rect(50,y+144,860,115),"Efeitos de espada: StarNinjas e artisticdude (CC0)\nWar Cry 4 — Welvyn Z Porter (CC0)\nEffort Grunt 05 — VoiceBosch (CC BY-SA 4.0)\nVozes alternativas — remaxim (CC BY-SA 3.0)",body);
            GUI.Label(new Rect(60,y+267,840,62),"Unity · Blender · OpenGameArt · Freesound\nFontes e licenças completas: SFX.md e README.md",body);
            GUI.Label(new Rect(0,y+365,960,60),"Obrigado por jogar.",heading);
            GUI.EndGroup();
            DungeonHud.Fill(new Rect(0,0,960,43),new Color(.018f,.019f,.031f));
            DungeonHud.Fill(new Rect(0,486,960,54),new Color(.018f,.019f,.031f));
            DungeonHud.Fill(new Rect(70,42,820,1),accent);
            DungeonHud.Fill(new Rect(70,486,820,1),accent);
            GUI.Label(new Rect(70,8,820,27),"DUNGEON ECHOES  ·  CRÉDITOS",sub);
            if(GUI.Button(new Rect(760,495,165,34),"Pular créditos",button))creditsActive=false;
            DungeonHud.Fill(new Rect(36,515,650,3),new Color(.15f,.14f,.19f));
            DungeonHud.Fill(new Rect(36,515,650*Mathf.Clamp01(creditsAge/CreditsDuration),3),accent);
        }
    }
}
