using UnityEngine;

namespace MiniMyHeroes {
    // Pure layout generation. Collision remains mathematical, as in v0.2.1.
    public sealed class DungeonLayout {
        public const float Spacing=24f, CorridorHalf=1.6f;
        readonly GameObject[] east=new GameObject[DungeonGame.RoomCount];
        readonly GameObject[] west=new GameObject[DungeonGame.RoomCount];
        readonly GameObject[] arrows=new GameObject[DungeonGame.RoomCount-1];
        static readonly Color doorColor=new Color(.65f,.40f,.22f);
        public static float Center(int room)=>(room-1)*Spacing;
        public static float EntryX(int room)=>Center(room)-DungeonGame.HalfWidth+.85f;

        public DungeonLayout(Transform root) {
            for(int room=1;room<=DungeonGame.RoomCount;room++) {
                BuildRoom(root,room);
                if(room<DungeonGame.RoomCount)BuildCorridor(root,room);
            }
        }
        static GameObject Shape(Transform parent,string name,float x,float y,float w,float h,Color tint,int order=-10) {
            return PrototypeArt.Shape(name,parent,new Vector2(x,y),new Vector2(w,h),PrototypeArt.Square,tint,order);
        }
        static Transform Group(Transform parent,string name) {
            var go=new GameObject(name); go.transform.SetParent(parent,false); return go.transform;
        }
        void BuildRoom(Transform root,int room) {
            var group=Group(root,"Room "+room);
            float cx=Center(room);
            Color floor=room<=2?new Color(.14f,.19f,.23f):room==5?new Color(.19f,.12f,.24f):new Color(.13f,.19f,.26f);
            Color alternate=floor*1.12f; alternate.a=1;
            Color wall=room<=2?new Color(.35f,.44f,.47f):new Color(.51f,.34f,.53f);
            for(int x=-8;x<=8;x++)for(int y=-4;y<=4;y++)
                Shape(group,"Stone tile",cx+x,y,.98f,.98f,((x+y)&1)==0?floor:alternate,-20);
            for(int sign=-1;sign<=1;sign+=2) {
                Shape(group,"Horizontal wall",cx,sign*4.75f,17.6f,.36f,wall);
                for(int x=-7;x<=7;x+=2) {
                    Shape(group,"Wall trim",cx+x,sign*4.25f,.45f,.16f,wall,-8);
                    if(x==-5||x==5) {
                        Shape(group,"Sconce",cx+x,sign*4.08f,.24f,.22f,new Color(.29f,.22f,.19f),-8);
                        PrototypeArt.Shape("Ember",group,new Vector2(cx+x,sign*3.91f),Vector2.one*.19f,PrototypeArt.Orb,new Color(1,.62f,.25f),-7);
                    }
                }
                float sx=cx+sign*8.7f;
                bool passage=sign<0?room>1:room<DungeonGame.RoomCount;
                if(!passage) {
                    Shape(group,"Outer wall",sx,0,.36f,9.7f,wall);
                    continue;
                }
                float section=4.85f-CorridorHalf;
                Shape(group,"Side wall upper",sx,CorridorHalf+section*.5f,.36f,section,wall);
                Shape(group,"Side wall lower",sx,-CorridorHalf-section*.5f,.36f,section,wall);
                var door=Group(group,"Closed gate "+(sign<0?"west":"east"));
                Shape(door,"Gate",sx,0,.36f,CorridorHalf*2,doorColor,-6);
                for(int k=-2;k<=2;k++)Shape(door,"Gate band",sx,k*.54f,.52f,.12f,new Color(.92f,.67f,.31f),-5);
                if(sign<0)west[room-1]=door.gameObject; else east[room-1]=door.gameObject;
            }
            // Decorative markings stay below all actors and do not affect movement.
            Color sigil=room==5?new Color(.78f,.35f,.68f,.22f):new Color(.46f,.66f,.78f,.14f);
            if(room==2||room==4||room==5) {
                PrototypeArt.Shape("Floor seal",group,new Vector2(cx,0),Vector2.one*(room==5?5f:3f),PrototypeArt.Orb,sigil,-19);
                float span=room==5?2.25f:1.3f;
                for(int k=0;k<4;k++) {
                    float a=k*Mathf.PI*.5f;
                    var rune=Shape(group,"Seal rune",cx+Mathf.Cos(a)*span,Mathf.Sin(a)*span,.24f,.24f,sigil,-18);
                    rune.transform.rotation=Quaternion.Euler(0,0,45);
                }
            }
        }
        void BuildCorridor(Transform root,int room) {
            var group=Group(root,"Corridor "+room+" to "+(room+1));
            float cx=Center(room);
            Color floor=new Color(.11f,.15f,.19f), wall=new Color(.27f,.35f,.40f);
            for(int x=9;x<=15;x++)for(int y=-1;y<=1;y++)
                Shape(group,"Corridor tile",cx+x,y,.98f,.98f,((x+y)&1)==0?floor:new Color(.13f,.17f,.21f),-20);
            for(int sign=-1;sign<=1;sign+=2)
                Shape(group,"Corridor wall",cx+Spacing*.5f,sign*CorridorHalf,Spacing-17f,.28f,wall);
            var marker=Group(group,"Open passage marker");
            Color green=new Color(.37f,.87f,.62f,.9f);
            for(int k=0;k<3;k++) {
                float x=cx+9.6f+k*1.5f;
                var upper=Shape(marker,"Arrow upper",x,.24f,.68f,.13f,green,-17);
                upper.transform.rotation=Quaternion.Euler(0,0,-45);
                var lower=Shape(marker,"Arrow lower",x,-.24f,.68f,.13f,green,-17);
                lower.transform.rotation=Quaternion.Euler(0,0,45);
            }
            arrows[room-1]=marker.gameObject;
            marker.gameObject.SetActive(false);
        }
        public void SetPassage(int room,bool open) {
            if(room<1||room>=DungeonGame.RoomCount)return;
            east[room-1].SetActive(!open);
            west[room].SetActive(!open);
            arrows[room-1].SetActive(open);
        }
    }
}
