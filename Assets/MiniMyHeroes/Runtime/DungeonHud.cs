using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public sealed class DungeonHud {
        GUIStyle label, title, center, tiny;
        static readonly Color panel=new Color(.055f,.075f,.115f,.94f), line=new Color(.25f,.33f,.43f,.95f), muted=new Color(.68f,.76f,.84f), gold=new Color(1,.77f,.36f);
        public static void Fill(Rect r,Color c) { if(r.width<=0||r.height<=0)return; Color old=GUI.color; GUI.color=c; GUI.DrawTexture(r,Texture2D.whiteTexture); GUI.color=old; }
        static void Panel(Rect r) { Fill(new Rect(r.x+2,r.y+3,r.width,r.height),new Color(0,0,0,.42f)); Fill(r,line); Fill(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),panel); Fill(new Rect(r.x+1,r.y+1,r.width-2,2),new Color(.73f,.58f,.34f,.65f)); }
        static void Bar(Rect r,float fraction,Color c) { Fill(r,new Color(.02f,.03f,.05f)); Fill(new Rect(r.x+1,r.y+1,(r.width-2)*Mathf.Clamp01(fraction),r.height-2),c); }
        void Init() {
            if(label!=null)return;
            label=new GUIStyle(GUI.skin.label){fontSize=13,fontStyle=FontStyle.Bold};
            title=new GUIStyle(label){fontSize=17};
            center=new GUIStyle(label){alignment=TextAnchor.MiddleCenter};
            tiny=new GUIStyle(label){fontSize=10};
        }
        static void Text(Rect r,string value,GUIStyle style,Color color) { style.normal.textColor=color; GUI.Label(r,value,style); }
        void Skill(float x,string key,string name,float remaining,float total,Color color) {
            var r=new Rect(x,477,117,48); Panel(r);
            Text(new Rect(x+6,480,110,17),key+"  "+name,tiny,color);
            Text(new Rect(x+2,492,113,22),remaining<=0?"PRONTO":remaining.ToString("0.0")+" s",center,remaining<=0?Color.white:muted);
            Bar(new Rect(x+6,516,105,4),1-remaining/Mathf.Max(.01f,total),color);
        }
        public void Draw(DungeonGame g,List<DungeonEnemy> enemies) {
            Init(); var p=g.Player; var s=g.settings;
            Panel(new Rect(12,8,246,70));
            Text(new Rect(20,10,236,21),"DUNGEON ECHOES",title,gold);
            Bar(new Rect(20,34,230,19),p.Health/p.MaxHealth,new Color(.25f,.73f,.42f));
            Text(new Rect(20,34,230,19),"HP  "+Mathf.CeilToInt(p.Health)+" / "+Mathf.CeilToInt(p.MaxHealth),center,Color.white);
            Bar(new Rect(20,56,230,16),(float)p.XP/p.XPGoal,new Color(.53f,.42f,.91f));
            Text(new Rect(20,56,230,16),"LV "+p.Level+"  ·  XP "+p.XP+" / "+p.XPGoal,center,Color.white);
            Panel(new Rect(720,8,228,67));
            Text(new Rect(728,11,214,19),"FASE "+g.Phase+"  /  SALA "+g.Room+"  ·  "+g.EnemyCount+" inimigos",label,Color.white);
            Text(new Rect(728,31,214,19),"Artefato: "+(p.Element==Element.None?"Nenhum":p.Element==Element.Fire?"Fogo":p.Element==Element.Ice?"Gelo":"Raio"),label,muted);
            Text(new Rect(728,50,214,19),"Ataque: "+(p.Upgrade==AttackUpgrade.Wide?"Amplo":p.Upgrade==AttackUpgrade.Energy?"Energia":"Normal"),label,gold);
            Skill(12,"LMB",p.Upgrade==AttackUpgrade.Energy?"ENERGIA":p.Upgrade==AttackUpgrade.Wide?"AMPLO":"CORTE",p.BasicReady,s.basicCooldown,new Color(.71f,.85f,1));
            Skill(135,"Q","FÚRIA",p.FuryReady,s.furyCooldown,new Color(1,.36f,.48f));
            if(p.FuryRemaining>0) {
                Bar(new Rect(139,467,109,7),p.FuryRemaining/Mathf.Max(.1f,s.furyDuration),new Color(1,.22f,.37f));
                Text(new Rect(390,489,300,22),"FÚRIA  ·  "+p.FuryRemaining.ToString("0.0")+"s  ·  "+(s.furyLifesteal*100).ToString("0")+"% roubo de vida",label,new Color(1,.45f,.56f));
            }
            Skill(258,"E / RMB","COMBO",p.ComboReady,s.comboCooldown,gold);
            Text(new Rect(12,525,460,14),"WASD: mover  ·  Mouse: mirar  ·  R: reiniciar",tiny,muted);
            float y=478;
            if(p.SpeedBuff>0) { Text(new Rect(720,y,228,22),"VELOCIDADE  +"+(s.speedOrbBonus*100).ToString("0")+"%  ·  "+p.SpeedBuff.ToString("0.0")+"s",label,OrbDrop.Tint(OrbKind.Speed)); y+=22; }
            if(p.HasteBuff>0) Text(new Rect(720,y,228,22),"RECARGA  +"+(s.hasteOrbBonus*100).ToString("0")+"%  ·  "+p.HasteBuff.ToString("0.0")+"s",label,OrbDrop.Tint(OrbKind.Haste));
            foreach(var e in enemies)if(e!=null&&e.Kind==EnemyKind.Boss) {
                Panel(new Rect(316,8,328,55)); Text(new Rect(316,11,328,21),DungeonGame.BossName,center,gold);
                Bar(new Rect(326,34,308,20),e.Health/e.MaxHealth,new Color(.83f,.25f,.39f));
                Text(new Rect(326,34,308,20),Mathf.CeilToInt(e.Health)+" / "+Mathf.CeilToInt(e.MaxHealth),center,Color.white); break;
            }
            DrawMap(g);
            Text(new Rect(817,225,131,20),g.DifficultyName,center,gold);
            if(g.TransitionRemaining>0) {
                float alpha=Mathf.Min(1,g.TransitionRemaining*2);
                Fill(new Rect(305,122,350,45),new Color(.035f,.045f,.065f,.80f*alpha));
                Text(new Rect(305,125,350,35),g.RoomTitle,center,new Color(gold.r,gold.g,gold.b,alpha));
            }
            Text(new Rect(12,455,350,20),"SEQUÊNCIA  "+(g.NextBasicStage+1)+" / 3  ·  "+(g.NextBasicStage==0?"CORTE":g.NextBasicStage==1?"VARREDURA":"ESTOCADA"),label,gold);
            if(g.Current==DungeonGame.State.Combat&&g.InRespite) Text(new Rect(220,94,520,23),g.ShrineUsed?"SANTUÁRIO UTILIZADO  ·  Boa sorte!":"SANTUÁRIO  ·  Aproxime-se da estátua para restaurar HP e recargas",center,gold);
            else if(g.Current==DungeonGame.State.Combat&&g.ExitOpen) Text(new Rect(305,94,350,23),g.PassageReady?"PORTA ABERTA  ·  Siga para "+g.ExitLabel:"ABRINDO O PORTÃO…",center,gold);
            else if(g.Current==DungeonGame.State.Combat&&g.BreakRemaining>0) Text(new Rect(320,94,320,23),"ÁREA LIMPA  ·  Recolha os orbes",center,gold);
        }
        void DrawMap(DungeonGame g) {
            Panel(new Rect(817,82,131,141));
            Text(new Rect(819,85,126,18),"MASMORRA",center,gold);
            const float x0=840, y0=197, sx=62, sy=30;
            for(int room=1;room<DungeonGame.RoomCount;room++) {
                Vector2 a=DungeonLayout.Center(room),b=DungeonLayout.Center(room+1);
                Vector2 u=new Vector2(x0+a.x/24*sx,y0-a.y/16*sy), v=new Vector2(x0+b.x/24*sx,y0-b.y/16*sy);
                Color c=room<g.Room||(room==g.Room&&g.ExitOpen)?gold:line;
                if(Mathf.Abs(u.x-v.x)>1)Fill(new Rect(Mathf.Min(u.x,v.x),u.y-1,Mathf.Abs(u.x-v.x),3),c);
                else Fill(new Rect(u.x-1,Mathf.Min(u.y,v.y),3,Mathf.Abs(u.y-v.y)),c);
            }
            float restY=y0-(DungeonLayout.Center(4).y+(DungeonLayout.RespiteStart+DungeonLayout.RespiteEnd)*.5f)/16*sy;
            Color rest=g.InRespite?gold:g.Room==5?new Color(.25f,.75f,.46f):line;
            Fill(new Rect(x0-5,restY-5,10,10),rest); Fill(new Rect(x0-3,restY-3,6,6),panel);
            for(int room=1;room<=DungeonGame.RoomCount;room++) {
                Vector2 p=DungeonLayout.Center(room);
                float x=x0+p.x/24*sx-12,y=y0-p.y/16*sy-10;
                Color tint=room==g.Room?gold:room<g.Room?new Color(.25f,.75f,.46f):room==5?new Color(.95f,.35f,.45f):muted;
                if(room==g.Room)Fill(new Rect(x-3,y-3,31,27),new Color(1,.74f,.28f,.22f+.12f*Mathf.Sin(Time.time*5)));
                Fill(new Rect(x,y,25,21),tint); Fill(new Rect(x+2,y+2,21,17),panel);
                Text(new Rect(x,y,25,21),room==5?"◆":room<g.Room?"✓":room==2?"A":room==4?"↑":room.ToString(),center,tint);
            }
        }
    }
}
