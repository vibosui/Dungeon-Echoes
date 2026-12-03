using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public enum FeedbackKind { Damage, Burn, PlayerDamage, Heal }
    public sealed class CombatFeedback {
        sealed class Entry { public Vector2 pos; public string text; public Color color; public float age,life; }
        readonly List<Entry> entries=new List<Entry>();
        GUIStyle number;
        public void Clear()=>entries.Clear();
        public void Add(Vector2 pos,float amount,FeedbackKind kind,float life) {
            Color c=kind==FeedbackKind.Burn?new Color(1,.62f,.23f):kind==FeedbackKind.PlayerDamage?new Color(1,.38f,.38f):kind==FeedbackKind.Heal?new Color(.4f,1,.54f):Color.white;
            AddText(pos,(kind==FeedbackKind.Heal?"+":kind==FeedbackKind.PlayerDamage?"−":"")+amount.ToString(amount<10?"0.#":"0"),c,life);
        }
        public void AddText(Vector2 pos,string text,Color tint,float life) {
            if(entries.Count>=128)entries.RemoveAt(0);
            entries.Add(new Entry{pos=pos+Vector2.right*Random.Range(-.20f,.20f),text=text,color=tint,life=Mathf.Max(.1f,life)});
        }
        public void Tick(float dt) { for(int i=entries.Count-1;i>=0;i--) { entries[i].age+=dt; if(entries[i].age>=entries[i].life)entries.RemoveAt(i); } }
        static Vector2 ScreenPoint(Camera cam,Vector2 world,float scale) {
            Vector3 p=cam.WorldToScreenPoint(world);
            return new Vector2((p.x-(Screen.width-960*scale)*.5f)/scale,(Screen.height-p.y-(Screen.height-540*scale)*.5f)/scale);
        }
        public void Draw(Camera cam,float scale,bool bars,List<DungeonEnemy> enemies) {
            if(Event.current.type!=EventType.Repaint)return;
            if(number==null)number=new GUIStyle(GUI.skin.label){fontSize=16,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
            if(bars)foreach(var e in enemies) {
                if(e==null||!e.Alive)continue;
                float w=e.Kind==EnemyKind.Boss?76:42;
                Vector2 p=ScreenPoint(cam,(Vector2)e.transform.position,scale);
                p.y-=e.Kind==EnemyKind.Boss?76:36;
                DungeonHud.Fill(new Rect(p.x-w*.5f,p.y,w,6),new Color(.035f,.05f,.07f,.95f));
                DungeonHud.Fill(new Rect(p.x-w*.5f+1,p.y+1,(w-2)*Mathf.Clamp01(e.Health/e.MaxHealth),4),new Color(.93f,.28f,.35f));
            }
            foreach(var e in entries) {
                float t=e.age/e.life;
                Vector2 p=ScreenPoint(cam,e.pos+Vector2.up*(.28f+t*.85f),scale);
                float alpha=1-Mathf.InverseLerp(.55f,1,t);
                var rect=new Rect(p.x-75,p.y-15,150,30);
                number.normal.textColor=new Color(.04f,.06f,.09f,alpha);
                foreach(Vector2 offset in new[]{Vector2.left,Vector2.right,Vector2.up,Vector2.down}) { var shadow=rect; shadow.position+=offset*1.4f; GUI.Label(shadow,e.text,number); }
                var c=e.color;c.a=alpha;number.normal.textColor=c;GUI.Label(rect,e.text,number);
            }
        }
    }
}
