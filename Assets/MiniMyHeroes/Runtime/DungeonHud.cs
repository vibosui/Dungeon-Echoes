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
        void Skill(float x,string key,string name,float remaining,float total,Color color,int icon,bool available) {
            Rect r=new Rect(x,458,64,64);
            GUI.DrawTexture(r,HudArt.Frame.texture);
            Color old=GUI.color;GUI.color=available?color:new Color(.48f,.49f,.53f);
            GUI.DrawTexture(new Rect(x+9,467,46,46),(icon==4?UpgradeArt.Emblem(AttackUpgrade.Wide):icon==5?UpgradeArt.Emblem(AttackUpgrade.Energy):HudArt.Icon(icon)).texture);GUI.color=old;
            if(remaining>0) {
                float portion=Mathf.Clamp01(remaining/Mathf.Max(.01f,total));
                Fill(new Rect(x+5,463,54,54*portion),new Color(.015f,.018f,.028f,.73f));
                Text(new Rect(x,476,64,25),remaining.ToString("0.0"),center,Color.white);
            }
            Text(new Rect(x,441,64,16),name,tiny,color);
            Text(new Rect(x,520,64,16),key,tiny,muted);
        }
        void Vital(float x,float y,float w,float fraction,Color tint,string text) {
            Fill(new Rect(x-2,y-2,w+4,16),new Color(.06f,.05f,.07f,.9f));
            Fill(new Rect(x,y,w,12),new Color(.15f,.13f,.16f,.85f));
            Fill(new Rect(x,y,w*Mathf.Clamp01(fraction),12),tint);
            Fill(new Rect(x,y,w*Mathf.Clamp01(fraction),2),Color.Lerp(tint,Color.white,.38f));
            Text(new Rect(x,y-2,w,16),text,center,Color.white);
        }
        public void Draw(DungeonGame g,List<DungeonEnemy> enemies) {
            Init(); var p=g.Player; var s=g.settings;
            Text(new Rect(18,7,240,20),"DUNGEON ECHOES",title,gold);
            Vital(20,32,210,p.Health/p.MaxHealth,new Color(.30f,.66f,.40f),Mathf.CeilToInt(p.Health)+" / "+Mathf.CeilToInt(p.MaxHealth)+" HP");
            Vital(20,50,210,p.Resource.Current/p.Resource.Max,new Color(.78f,.40f,.18f),"ÍMPETO  "+Mathf.FloorToInt(p.Resource.Current));
            Vital(20,68,210,(float)p.XP/p.XPGoal,new Color(.48f,.38f,.75f),"NÍVEL "+p.Level);
            Text(new Rect(742,8,212,21),"SALA "+g.Room+"  ·  "+g.EnemyCount+" inimigos",center,muted);
            Text(new Rect(742,29,212,21),p.Element==Element.None?(g.StolenElement!=Element.None?"Cristal roubado":"Sem cristal"):p.Element==Element.Fire?"Cristal de fogo":p.Element==Element.Ice?"Cristal de gelo":"Cristal de raio",center,gold);
            Skill(370,"LMB",p.Upgrade==AttackUpgrade.Energy?"ENERGIA":p.Upgrade==AttackUpgrade.Wide?"AMPLO":"CORTE",p.BasicReady,s.basicCooldown,new Color(.77f,.88f,1),p.Upgrade==AttackUpgrade.Wide?4:p.Upgrade==AttackUpgrade.Energy?5:0,true);
            Skill(448,"Q","FÚRIA",p.FuryReady,s.furyMinimumCooldown,new Color(1,.38f,.42f),1,p.Resource.CanSpend(s.furyCost)&&p.FuryRemaining<=0);
            Skill(526,"E","COMBO",p.ComboReady,s.comboMinimumCooldown,gold,2,p.Resource.CanSpend(s.comboCost));
            if(p.FuryRemaining>0)Bar(new Rect(448,437,64,4),p.FuryRemaining/s.furyDuration,new Color(1,.25f,.38f));
            if(p.SpeedBuff>0) {
                Color prev=GUI.color;GUI.color=OrbDrop.Tint(OrbKind.Speed);
                GUI.DrawTexture(new Rect(26,90,28,28),HudArt.Icon(3).texture);GUI.color=prev;
                Text(new Rect(56,91,56,24),p.SpeedBuff.ToString("0.0")+"s",tiny,muted);
            }
            Text(new Rect(12,522,340,16),"WASD  ·  Mouse  ·  R reiniciar",tiny,muted);
            foreach(var e in enemies)if(e!=null&&e.Kind==EnemyKind.Boss) {
                Text(new Rect(300,8,360,23),DungeonGame.BossName,center,gold);
                Bar(new Rect(326,34,308,20),e.Health/e.MaxHealth,g.StolenElement==Element.None?new Color(.83f,.25f,.39f):ElementalVfx.Tint(g.StolenElement));
                Text(new Rect(326,34,308,20),Mathf.CeilToInt(e.Health)+" / "+Mathf.CeilToInt(e.MaxHealth),center,Color.white);
                if(g.BossStage==1)Text(new Rect(326,57,308,16),g.StolenElement==Element.Fire?"ASCENSÃO INFERNAL":g.StolenElement==Element.Ice?"ASCENSÃO GLACIAL":"ASCENSÃO TEMPESTUOSA",center,ElementalVfx.Tint(g.StolenElement)); break;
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
            Fill(new Rect(817,82,131,141),new Color(.04f,.055f,.08f,.55f));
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
