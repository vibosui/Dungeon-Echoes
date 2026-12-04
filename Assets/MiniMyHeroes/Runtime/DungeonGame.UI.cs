using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        void Styles() {
            if(header!=null)return;
            header=new GUIStyle(GUI.skin.label) {
                fontSize=22,fontStyle=FontStyle.Bold
            };
            small=new GUIStyle(GUI.skin.label) {
                fontSize=15
            };
            center=new GUIStyle(header) {
                alignment=TextAnchor.MiddleCenter
            };
            button=new GUIStyle(GUI.skin.button) {
                fontSize=18,wordWrap=true
            };
        }
        void DrawMenu() {
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.025f,.035f,.06f,.94f));
            DungeonHud.Fill(new Rect(90,95,780,2),new Color(.78f,.60f,.32f,.8f));
            var large=new GUIStyle(center){fontSize=43};
            large.normal.textColor=new Color(1,.83f,.54f);
            GUI.Label(new Rect(0,35,960,65),"DUNGEON ECHOES",large);
            GUI.Label(new Rect(0,110,960,42),ReadyToPlay?"ESCOLHA SUA DIFICULDADE":"PREPARANDO O SANTUÁRIO...",center);
            bool wasEnabled=GUI.enabled;GUI.enabled=wasEnabled&&ReadyToPlay;
            string[] names={"1  ·  NORMAL","2  ·  DIFÍCIL","3  ·  PESADELO"};
            string[] descriptions={"Uma jornada equilibrada","Inimigos implacáveis","Apenas para os dignos"};
            Color[] accents={new Color(.40f,.75f,.65f),new Color(.92f,.65f,.32f),new Color(.92f,.29f,.43f)};
            for(int i=0;i<3;i++) {
                float x=95+i*260;
                DungeonHud.Fill(new Rect(x,182,250,190),new Color(.09f,.12f,.18f,.98f));
                DungeonHud.Fill(new Rect(x,182,250,3),accents[i]);
                var heading=new GUIStyle(center);heading.normal.textColor=accents[i];
                GUI.Label(new Rect(x,195,250,45),names[i],heading);
                if(GUI.Button(new Rect(x+14,248,222,104),descriptions[i],button))StartDifficulty(i);
            }
            GUI.enabled=wasEnabled;
            if(!ReadyToPlay)DrawWarmProgress(407);
            else GUI.Label(new Rect(0,412,960,35),"WASD  ·  Mouse  ·  Q Fúria  ·  E Combo",center);
            GUI.Label(new Rect(0,472,960,25),"v0.8.1  —  The Guardian Ascendant",center);
        }
        void DrawWarmProgress(float y){
            float progress=.90f*artWarmProgress+.10f*Mathf.Clamp01(previews.Count/3f);
            DungeonHud.Fill(new Rect(310,y,340,7),new Color(.13f,.16f,.21f));
            DungeonHud.Fill(new Rect(310,y,340*Mathf.Clamp01(progress),7),new Color(.78f,.60f,.32f));
            GUI.Label(new Rect(0,y+10,960,28),"Preparando recursos  ·  "+Mathf.RoundToInt(progress*100)+"%",center);
        }
        void DrawBossIntro() { DrawCinematic(); }
        void OnGUI() {
            if(Player==null)return;
            Styles();
            float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)/2,(Screen.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(Current==State.Menu) {
                DrawMenu();DrawAudioControls();GUI.matrix=old;return;
            }
            if(Current==State.Loading){DungeonHud.Fill(new Rect(0,0,960,540),new Color(.025f,.035f,.06f,.98f));GUI.Label(new Rect(0,205,960,42),"PREPARANDO O SANTUÁRIO...",center);DrawWarmProgress(275);GUI.matrix=old;return;}
            if(Current==State.Combat)feedback.Draw(cam,scale,settings.showEnemyHealth,enemies);
            if(IsCinematic) {
                DrawBossIntro();GUI.matrix=old;return;
            }
            hud.Draw(this,enemies); DrawSpeech(); DrawAudioControls();

            if(Current==State.Choice) {
                GUI.Box(new Rect(120,103,720,46),"");
                GUI.Label(new Rect(130,103,700,44),"ESCOLHA SEU CRISTAL ELEMENTAL",center);
                GUI.Box(new Rect(120,253,720,144),"");
                GUI.Label(new Rect(148,257,670,28),"O cristal acompanha o guerreiro e imbui seus golpes até o fim da partida.",small);
                if(GUI.Button(new Rect(145,289,210,91),"1 - FOGO\nQueimadura",button))Choose(Element.Fire);
                else if(GUI.Button(new Rect(375,289,210,91),"2 - GELO\nLentidão",button))Choose(Element.Ice);
                else if(GUI.Button(new Rect(605,289,210,91),"3 - RAIO\nDano em cadeia",button))Choose(Element.Lightning);
            }
            if(Current==State.UpgradeChoice) {
                GUI.Box(new Rect(155,142,650,258),"");
                GUI.Label(new Rect(165,153,630,40),"NÍVEL 2 — APRIMORE SEUS GOLPES",center);
                GUI.Label(new Rect(180,197,600,25),"Aprimora o ataque básico e o combo. Seu elemento continua ativo.",small);
                if(GUI.Button(new Rect(180,235,285,130),"1 - CORTE AMPLO\n+"+settings.wideBonusAngle.ToString("0")+"° de abertura\nDestrói projéteis",button))ChooseUpgrade(AttackUpgrade.Wide);
                else if(GUI.Button(new Rect(495,235,285,130),"2 - LÂMINA DE ENERGIA\nPerfura inimigos à distância\nAlcance base: "+settings.energyRange.ToString("0.#"),button))ChooseUpgrade(AttackUpgrade.Energy);
            }
            if(Current==State.Won||Current==State.Lost)DrawEndgame();
            GUI.matrix=old;
        }
    }
}
