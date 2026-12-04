using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        public Vector2 ClampPosition(Vector2 p,float r) {
            Vector2 q=p-Center, half=DungeonLayout.HalfSize(Room);
            float margin=r+WallInset;
            if(PassageReady) {
                Vector2 dir=ExitDirection, side=new Vector2(-dir.y,dir.x);
                float forward=Vector2.Dot(q,dir), across=Vector2.Dot(q,side);
                float edge=DungeonLayout.Extent(Room,dir)-margin;
                float limit=Mathf.Max(0,DungeonLayout.PassageHalf(Room,forward)-margin);
                if(forward>edge) {
                    Vector2 previous=Player!=null?(Vector2)Player.transform.position-Center:q;
                    float prevForward=Vector2.Dot(previous,dir);
                    bool inPassage=prevForward>edge;
                    if(inPassage||Mathf.Abs(across)<=limit) {
                        float narrow=DungeonLayout.CorridorHalf-margin;
                        if(Room==4&&DungeonLayout.PassageHalf(Room,prevForward)>DungeonLayout.CorridorHalf&&Mathf.Abs(across)>narrow) {
                            forward=Mathf.Clamp(forward,DungeonLayout.RespiteStart+margin,DungeonLayout.RespiteEnd-margin);
                            limit=3.6f-margin;
                        }
                        return Center+dir*Mathf.Clamp(forward,edge,DungeonLayout.EntryProgress(Room))+side*Mathf.Clamp(across,-limit,limit);
                    }
                }
            }
            return Center+new Vector2(Mathf.Clamp(q.x,-half.x+margin,half.x-margin),Mathf.Clamp(q.y,-half.y+margin,half.y-margin));
        }
        public bool InBounds(Vector2 p,float padding) {
            Vector2 q=p-Center,h=DungeonLayout.HalfSize(Room);
            return Mathf.Abs(q.x)<=h.x+padding&&Mathf.Abs(q.y)<=h.y+padding;
        }
        // During combat, doors are closed. Clip the swept segment to the inner stone face.
        public bool ClipShot(Vector2 from,ref Vector2 to,float radius) {
            float pad=-Mathf.Max(0,radius+WallInset);
            if(!InBounds(from,pad)) { to=from; return true; }
            if(InBounds(to,pad))return false;
            float lo=0,hi=1;
            for(int i=0;i<15;i++) {
                float m=(lo+hi)*.5f;
                if(InBounds(Vector2.Lerp(from,to,m),pad))lo=m;else hi=m;
            }
            to=Vector2.Lerp(from,to,lo);
            return true;
        }
        public Vector2 WorldMouse() {
            Ray ray=cam.ScreenPointToRay(GameInput.Mouse);
            if(new Plane(Vector3.forward,Vector3.zero).Raycast(ray,out float distance))
                return ray.GetPoint(distance);
            return Player!=null?(Vector2)Player.transform.position:Center;
        }
        void BuildArena() {
            arena=Root("Dungeon — connected rooms");
            layout=new DungeonLayout(arena,settings);
        }
        void SpawnWave(int melee,int shooters) {
            int total=melee+shooters;
            for(int i=0;i<total;i++) {
                float angle=2*Mathf.PI*i/Mathf.Max(1,total)+.25f;
                Vector2 h=DungeonLayout.HalfSize(Room)-Vector2.one*1.15f;
                Vector2 p=Center+new Vector2(Mathf.Cos(angle)*h.x,Mathf.Sin(angle)*h.y);
                if(Vector2.Distance(p,Player.transform.position)<2.6f)p=Center-(p-Center);
                Spawn(i<melee?EnemyKind.Melee:EnemyKind.Shooter,p);
            }
        }
        void Spawn(EnemyKind kind,Vector2 pos) {
            var g=new GameObject(kind.ToString());
            g.transform.SetParent(actors,false);
            g.transform.position=pos;
            var e=g.AddComponent<DungeonEnemy>();
            e.Init(this,kind);
            enemies.Add(e);
            if(kind==EnemyKind.Boss)boss=e;
        }
        public void RemoveEnemy(DungeonEnemy e) {
            if(!enemies.Remove(e))return;
            if(e.Kind!=EnemyKind.Boss) {
                kills++; Sound("kill");
                int xp=Mathf.Max(1,e.Kind==EnemyKind.Melee?settings.meleeXP:settings.shooterXP);
                Player.GainXP(xp);
            }
            if(e.Kind!=EnemyKind.Boss && Random.value<settings.orbDropChance) {
                float total=settings.healthOrbWeight+settings.speedOrbWeight;
                if(total<=0)return;
                float roll=Random.value*total;
                OrbKind kind=roll<settings.healthOrbWeight?OrbKind.Health:OrbKind.Speed;
                var g=new GameObject("Orb "+kind);
                g.transform.SetParent(effects,false);
                g.transform.position=e.transform.position;
                var drop=g.AddComponent<OrbDrop>();
                drop.Init(settings,kind);
                drops.Add(drop);
            }
        }
        void ClearDrops() {
            foreach(var d in drops)if(d!=null)Destroy(d.gameObject);
            drops.Clear();
        }

    }
}
