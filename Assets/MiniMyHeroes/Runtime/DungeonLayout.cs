using UnityEngine;

namespace MiniMyHeroes {
    // Logical XY plane; the orthographic camera tilts over it for a 2.5D view.
    public sealed class DungeonLayout {
        public const float CorridorHalf=1.6f;
        static readonly Vector2[] centers={new Vector2(0,0),new Vector2(24,0),new Vector2(24,16),new Vector2(0,16),new Vector2(0,32)};
        static readonly Vector2[] directions={Vector2.right,Vector2.up,Vector2.left,Vector2.down};
        readonly GameObject[] entries=new GameObject[DungeonGame.RoomCount], exits=new GameObject[DungeonGame.RoomCount], markers=new GameObject[DungeonGame.RoomCount-1];
        public static Vector2 Center(int room)=>centers[room-1];
        public static Vector2 Direction(int room)=>(Center(room+1)-Center(room)).normalized;
        public static float Extent(Vector2 dir)=>Mathf.Abs(dir.x)>.5f?DungeonGame.HalfWidth:DungeonGame.HalfHeight;
        public static float Progress(int room,Vector2 position)=>Vector2.Dot(position-Center(room),Direction(room));
        public static float EntryProgress(int room)=>Vector2.Distance(Center(room),Center(room+1))-Extent(Direction(room))+.85f;
        public DungeonLayout(Transform root) {
            for(int room=1;room<=DungeonGame.RoomCount;room++) {
                BuildRoom(root,room);
                if(room<DungeonGame.RoomCount)BuildCorridor(root,room);
            }
        }
        static Transform Group(Transform parent,string name) {
            var go=new GameObject(name);go.transform.SetParent(parent,false);return go.transform;
        }
        static GameObject Rect(Transform parent,string name,Vector2 pos,Vector2 size,Color tint,int order) =>
            PrototypeArt.Shape(name,parent,pos,size,PrototypeArt.Square,tint,order);
        static Sprite Stone(int variant) => PrototypeArt.Make("stone_v031_"+variant,48,48,(x,y)=>{
            int hash=unchecked(x*73856093^y*19349663^variant*83492791);
            float n=(hash&255)/255f;
            if(x<2||y<2)return new Color(.31f,.33f,.35f);
            if(x>45||y>45)return new Color(.85f,.86f,.84f);
            float v=.70f+(n-.5f)*.12f;
            if((x+variant*7)%29==0&&y>9&&y<19)v*=.75f;
            if((y+variant*3)%21==0&&x>27&&x<38)v*=.86f;
            return new Color(v,v,v*1.025f);
        });
        static void Tile(Transform parent,Vector2 p,Color tint,int variant) {
            PrototypeArt.Shape("Beveled stone",parent,p,Vector2.one*.995f,Stone(variant),tint,-20);
        }
        static void Wall(Transform parent,Vector2 p,Vector2 dir,float length,Color tint) {
            if(length<=0)return;
            bool vertical=Mathf.Abs(dir.x)>.5f;
            Vector2 size=vertical?new Vector2(.42f,length):new Vector2(length,.42f);
            Rect(parent,"Wall shadow",p+Vector2.down*.12f,size+Vector2.one*.10f,new Color(.025f,.036f,.055f,.85f),-11);
            // The cap is lifted from the XY floor; a vertical stone face joins it to the ground.
            const float height=.46f;
            var cap=Rect(parent,"Raised stone cap",p,size,tint,-9);
            cap.transform.position=new Vector3(p.x,p.y,-height);
            var face=Rect(parent,"Vertical masonry face",p,vertical?new Vector2(height,length):new Vector2(length,height),tint*.72f,-10);
            face.transform.position=new Vector3(p.x,p.y,-height*.5f);
            face.transform.rotation=vertical?Quaternion.Euler(0,90,0):Quaternion.Euler(90,0,0);
            Vector2 side=new Vector2(-dir.y,dir.x);
            int n=Mathf.Max(1,Mathf.FloorToInt(length/.8f));
            for(int i=0;i<n;i++) {
                float along=(i+.5f)*length/n-length*.5f;
                var stone=Rect(parent,"Masonry cap",p+side*along,vertical?new Vector2(.32f,length/n-.045f):new Vector2(length/n-.045f,.32f),tint*1.16f,-8);
                var top=stone.transform.position; top.z=-height-.005f; stone.transform.position=top;
            }
        }
        void BuildRoom(Transform root,int room) {
            var group=Group(root,"Room "+room);
            Vector2 c=Center(room);
            Color floor=room<=2?new Color(.24f,.32f,.35f):room==5?new Color(.35f,.23f,.38f):new Color(.24f,.29f,.39f);
            Color wall=room<=2?new Color(.38f,.47f,.50f):new Color(.48f,.40f,.57f);
            for(int x=-8;x<=8;x++)for(int y=-4;y<=4;y++)
                Tile(group,c+new Vector2(x,y),floor*(.95f+.05f*((x*x+y*y+room)%3)),(x*x+3*y*y+room)%5);
            foreach(Vector2 dir in directions) {
                Vector2 side=new Vector2(-dir.y,dir.x);
                float edge=Extent(dir)+.2f, half=Extent(side)+.25f;
                Vector2 face=c+dir*edge;
                bool entry=room>1&&dir==-Direction(room-1),exit=room<DungeonGame.RoomCount&&dir==Direction(room);
                if(!entry&&!exit)Wall(group,face,dir,half*2,wall);
                else {
                    float section=half-CorridorHalf;
                    Wall(group,face+side*(CorridorHalf+section*.5f),dir,section,wall);
                    Wall(group,face-side*(CorridorHalf+section*.5f),dir,section,wall);
                    var door=Group(group,entry?"Entry gate":"Exit gate");
                    bool vertical=Mathf.Abs(dir.x)>.5f;
                    Rect(door,"Bronze gate",face,vertical?new Vector2(.45f,CorridorHalf*2):new Vector2(CorridorHalf*2,.45f),new Color(.55f,.30f,.15f),-6);
                    for(int k=-3;k<=3;k++)Rect(door,"Gate bars",face+side*k*.42f,vertical?new Vector2(.52f,.11f):new Vector2(.11f,.52f),new Color(.86f,.65f,.34f),-5);
                    if(entry)entries[room-1]=door.gameObject;else exits[room-1]=door.gameObject;
                }
                foreach(float sign in new[]{-1f,1f}) {
                    Vector2 p=face+side*sign*(half-1.05f)-dir*.48f;
                    Rect(group,"Sconce base",p,Vector2.one*.35f,new Color(.24f,.19f,.17f),-7);
                    PrototypeArt.Shape("Amber halo",group,p,Vector2.one*.95f,PrototypeArt.Orb,new Color(1,.49f,.17f,.10f),-18);
                    PrototypeArt.Shape("Ember",group,p,Vector2.one*.23f,PrototypeArt.Orb,new Color(1,.66f,.30f),-6);
                }
            }
            Color sigil=room==5?new Color(.82f,.38f,.68f,.26f):new Color(.54f,.75f,.86f,.19f);
            if(room==2||room==4||room==5) {
                float radius=room==5?2.45f:1.5f;
                for(int i=0;i<32;i++) {
                    float a=i*Mathf.PI/16;
                    Vector2 v=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    var rune=Rect(group,"Seal",c+v*radius,new Vector2(.25f,.07f),sigil,-19);
                    rune.transform.rotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg+90);
                }
            }
        }
        void BuildCorridor(Transform root,int room) {
            var group=Group(root,"Corridor "+room+" to "+(room+1));
            Vector2 c=Center(room),dir=Direction(room),side=new Vector2(-dir.y,dir.x);
            float start=Extent(dir),end=Vector2.Distance(c,Center(room+1))-Extent(dir);
            float length=end-start;
            for(int i=0;i<Mathf.CeilToInt(length);i++) {
                float d=start+(i+.5f)*length/Mathf.CeilToInt(length);
                for(int y=-1;y<=1;y++)Tile(group,c+dir*d+side*y,new Color(.19f,.25f,.29f),(i+y+6)%5);
            }
            foreach(float sign in new[]{-1f,1f})
                Wall(group,c+dir*((start+end)*.5f)+side*sign*CorridorHalf,side,length,new Color(.28f,.37f,.41f));
            var marker=Group(group,"Open passage marker");
            float angle=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            for(int k=0;k<3;k++) {
                Vector2 pos=c+dir*(start+length*(k+1)/4);
                foreach(float sign in new[]{-1f,1f}) {
                    var arrow=Rect(marker,"Arrow",pos+side*sign*.17f,new Vector2(.52f,.09f),new Color(.45f,.92f,.68f),-17);
                    arrow.transform.rotation=Quaternion.Euler(0,0,angle-sign*45);
                }
            }
            markers[room-1]=marker.gameObject;marker.gameObject.SetActive(false);
        }
        public void SetPassage(int room,bool open) {
            if(room<1||room>=DungeonGame.RoomCount)return;
            exits[room-1].SetActive(!open);entries[room].SetActive(!open);markers[room-1].SetActive(open);
        }
    }
}
