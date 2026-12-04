using System.Collections.Generic;
using UnityEngine;

namespace MiniMyHeroes {
    // Geometry on the XY gameplay plane; negative Z is elevation. Closed boxes are six
    // independent textured faces so the existing URP sprite renderer can draw them.
    public sealed class DungeonLayout {
        public const float CorridorHalf=1.6f;
        static readonly Vector2[] centers={new Vector2(0,0),new Vector2(24,0),new Vector2(24,16),new Vector2(0,16),new Vector2(0,42)};
        static readonly Vector2[] halves={new Vector2(8.5f,4.5f),new Vector2(7.5f,5.5f),new Vector2(9f,4.25f),new Vector2(7.5f,5f),new Vector2(9f,5.5f)};
        static readonly string[] titles={"Ruínas — vestíbulo","Relicário elemental","Galeria partida","Santuário da ascensão","Trono do guardião"};
        static readonly Vector2[] dirs={Vector2.right,Vector2.up,Vector2.left,Vector2.down};
        readonly Gate[] entries=new Gate[5],exits=new Gate[5];
        readonly GameObject[] markers=new GameObject[4];
        readonly List<Volume> foreground=new List<Volume>();
        readonly List<Torch> torches=new List<Torch>();
        readonly List<Mote> motes=new List<Mote>();
        readonly DungeonSettings settings;
        readonly System.Random rng=new System.Random(407);
        sealed class Volume { public Vector2 pos; public int room; public SpriteRenderer[] faces; public Color[] colors; }
        sealed class Gate { public Transform a,b; public Vector3 pa,pb; public Vector2 axis; public float openness; public bool open; }
        sealed class Torch { public SpriteRenderer glow,flame; public int room; public float phase; public Color tint; }
        sealed class Mote { public SpriteRenderer art; public Vector2 start; public float phase,speed; public int room; }
        public static Vector2 Center(int room)=>centers[room-1];
        public static Vector2 HalfSize(int room)=>halves[room-1];
        public static string Title(int room)=>titles[room-1];
        public static Vector2 Direction(int room)=>(Center(room+1)-Center(room)).normalized;
        public static float Extent(int room,Vector2 dir)=>Mathf.Abs(dir.x)>.5f?HalfSize(room).x:HalfSize(room).y;
        public static float Progress(int room,Vector2 position)=>Vector2.Dot(position-Center(room),Direction(room));
        public static float EntryProgress(int room)=>Vector2.Distance(Center(room),Center(room+1))-Extent(room+1,Direction(room))+.95f;
        public static float RespiteStart=>9f;
        public static float RespiteEnd=>17f;
        public static Vector2 ShrinePosition=>Center(4)+Direction(4)*((RespiteStart+RespiteEnd)*.5f);
        SpriteRenderer shrineGlow,shrineSigil,shrineAngel;
        public void ConsumeShrine(){if(shrineGlow!=null)shrineGlow.color=new Color(.24f,.39f,.35f,.15f);if(shrineSigil!=null)shrineSigil.color=new Color(.36f,.48f,.44f,.25f);}
        public static float PassageHalf(int room,float progress)=>room==4&&progress>=RespiteStart&&progress<=RespiteEnd?3.6f:CorridorHalf;
        public bool PassageReady(int room)=>room>=1&&room<5&&exits[room-1].openness>=.99f&&entries[room].openness>=.99f;
        public DungeonLayout(Transform root,DungeonSettings s) {
            settings=s;
            for(int room=1;room<=5;room++){BuildRoom(root,room);if(room<5)BuildCorridor(root,room);}
        }
        static Transform Group(Transform parent,string name) {
            var go=new GameObject(name);go.transform.SetParent(parent,false);return go.transform;
        }
        float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
        static Sprite Stone(int variant) => PrototypeArt.Make("v04_stone_"+variant,64,64,(x,y)=>{
            int hash=unchecked(x*73856093^y*19349663^variant*83492791);
            float n=(hash&255)/255f;
            float wave=Mathf.Sin(x*.14f+variant*2+y*.09f)*.05f+Mathf.Sin(y*.29f-x*.15f)*.025f;
            int edge=Mathf.Min(Mathf.Min(x,y),Mathf.Min(63-x,63-y));
            if(edge==0)return new Color(.18f,.21f,.25f);
            if(edge<3)return y>60||x<3?new Color(.88f,.88f,.83f):new Color(.31f,.34f,.39f);
            float v=.72f+wave+(n-.5f)*.14f;
            int crack=13+variant*5+(int)(4*Mathf.Sin(y*.19f+variant))+(y/11)%3;
            if(variant%3==0&&y>8&&y<48&&Mathf.Abs(x-crack)<1)v*=.48f;
            if(variant%4==1&&Mathf.Abs(y-18-(int)(3*Mathf.Sin(x*.25f)))<=1&&x>29&&x<58)v*=.56f;
            if(variant%5==2&&x+y<19)v*=.7f;
            return new Color(v,v,v*1.035f);
        });
        static SpriteRenderer Flat(Transform root,string name,Vector2 p,Vector2 size,Sprite sprite,Color tint,int order) =>
            PrototypeArt.Shape(name,root,p,size,sprite,tint,order).GetComponent<SpriteRenderer>();
        static SpriteRenderer Face(Transform parent,string name,Vector3 pos,Vector2 size,Quaternion rotation,Color color,int order,int variant) {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=pos;go.transform.localRotation=rotation;
            return PrototypeArt.Visual(go,Stone(variant),color,size,order);
        }
        // Local face transforms define actual three-dimensional rectangular solids.
        Volume Box(Transform parent,string name,Vector2 pos,Vector2 size,float height,Color tint,int order,int room,bool fade=false,float baseHeight=0) {
            var root=Group(parent,name);
            root.position=new Vector3(pos.x,pos.y,-baseHeight);
            var v=new Volume{pos=pos,room=room,faces=new SpriteRenderer[6],colors=new Color[6]};
            float x=size.x*.5f,y=size.y*.5f,z=-height*.5f;
            v.faces[0]=Face(root,"Far face",new Vector3(0,y,z),new Vector2(size.x,height),Quaternion.Euler(90,0,0),tint*.52f,order,3);
            v.faces[1]=Face(root,"Left face",new Vector3(-x,0,z),new Vector2(height,size.y),Quaternion.Euler(0,90,0),tint*.66f,order+1,6);
            v.faces[2]=Face(root,"Right face",new Vector3(x,0,z),new Vector2(height,size.y),Quaternion.Euler(0,90,0),tint*.77f,order+1,6);
            v.faces[3]=Face(root,"Underside",Vector3.zero,size,Quaternion.identity,tint*.46f,order,2);
            v.faces[4]=Face(root,"Near face",new Vector3(0,-y,z),new Vector2(size.x,height),Quaternion.Euler(90,0,0),tint*.72f,order+2,3);
            v.faces[5]=Face(root,"Raised cap",Vector3.back*height,size,Quaternion.identity,tint*1.13f,order+3,1);
            // Fixed yaw: the underside and far face never face the camera. Keep the six-sided geometry but avoid overdraw.
            v.faces[0].enabled=false;v.faces[3].enabled=false;
            foreach(var r in v.faces){var c=r.color;c.a=1;r.color=c;}
            for(int i=0;i<6;i++)v.colors[i]=v.faces[i].color;
            if(fade)foreground.Add(v);
            return v;
        }
        void Floor(Transform root,Vector2 center,Vector2 half,Color tint) {
            int nx=Mathf.CeilToInt(half.x*2),ny=Mathf.CeilToInt(half.y*2);
            float dx=half.x*2/nx,dy=half.y*2/ny;
            Flat(root,"Dark mortar",center,half*2,PrototypeArt.Square,new Color(.048f,.058f,.075f),-25);
            for(int x=0;x<nx;x++)for(int y=0;y<ny;y++) {
                Vector2 p=center-half+new Vector2((x+.5f)*dx,(y+.5f)*dy);
                Color c=tint*Rand(.80f,1.19f);c.a=1;
                Flat(root,"Weathered flagstone",p,new Vector2(dx-.035f,dy-.035f),Stone(rng.Next(12)),c,-20);
            }
        }
        void Wall(Transform root,Vector2 p,Vector2 dir,float length,Color tint,int room,float height,bool front) {
            if(length<=.05f)return;
            bool vertical=Mathf.Abs(dir.x)>.5f;
            Vector2 size=vertical?new Vector2(.64f,length):new Vector2(length,.64f);
            Flat(root,"Wall contact shade",p-dir*.22f,size+Vector2.one*.44f,DungeonVisuals.Soft,new Color(.015f,.021f,.031f,.85f),-12);
            int order=front?180:5;
            int n=Mathf.Max(1,Mathf.CeilToInt(length/1.1f));
            Vector2 side=new Vector2(-dir.y,dir.x);
            for(int i=0;i<n;i++) {
                float span=length/n;
                Vector2 at=p+side*((i+.5f)*span-length*.5f);
                Vector2 piece=vertical?new Vector2(.64f,span-.025f):new Vector2(span-.025f,.64f);
                Box(root,"Masonry block",at,piece,height,tint*Rand(.91f,1.08f),order,room,front);
            }
        }
        void Pillar(Transform root,Vector2 p,Color tint,int room,bool front,float height) {
            int order=front?175:7;
            Flat(root,"Pillar shadow",p,Vector2.one*1.55f,DungeonVisuals.Soft,new Color(.02f,.025f,.04f,.82f),-11);
            Box(root,"Plinth",p,Vector2.one*.85f,.22f,tint,order,room,front);
            Box(root,"Pillar shaft",p,Vector2.one*.59f,height,tint*.94f,order+4,room,front,.22f);
            Box(root,"Capital",p,Vector2.one*.80f,.20f,tint*1.1f,order+8,room,front,height+.22f);
        }
        void TorchAt(Transform root,Vector2 p,Color color,int room) {
            Box(root,"Brazier base",p,Vector2.one*.34f,.43f,new Color(.40f,.31f,.25f),8,room);
            var glow=DungeonVisuals.Glow(root,p,color,3.4f,-13);
            var flame=Flat(root,"Ember flame",p,Vector2.one*.31f,DungeonVisuals.Soft,Color.Lerp(color,Color.white,.42f),140);
            flame.transform.position=new Vector3(p.x,p.y,-.50f);
            torches.Add(new Torch{glow=glow,flame=flame,room=room,phase=Rand(0,6.28f),tint=color});
        }
        Gate MakeGate(Transform root,Vector2 pos,Vector2 dir,int room,Color stone) {
            Vector2 axis=new Vector2(-dir.y,dir.x);
            bool vertical=Mathf.Abs(dir.x)>.5f;
            var frame=Group(root,"Gate frame");
            foreach(float side in new[]{-1f,1f})Pillar(frame,pos+axis*side*(CorridorHalf+.30f),stone,room,false,1.38f);
            var gate=new Gate{axis=axis};
            gate.a=Group(root,"Gate leaf A");gate.b=Group(root,"Gate leaf B");
            float half=CorridorHalf*.5f;
            gate.pa=pos-axis*half;gate.pb=pos+axis*half;
            gate.a.position=gate.pa;gate.b.position=gate.pb;
            foreach(var leaf in new[]{gate.a,gate.b}) {
                Vector2 center=leaf.position;
                Box(leaf,"Bronze door",center,vertical?new Vector2(.32f,CorridorHalf-.04f):new Vector2(CorridorHalf-.04f,.32f),1.10f,new Color(.68f,.40f,.19f),155,room);
                for(int k=-1;k<=1;k++)Box(leaf,"Iron band",center+axis*k*.43f,Vector2.one*.14f,1.16f,new Color(.88f,.68f,.38f),160,room);
            }
            return gate;
        }
        void Seal(Transform root,Vector2 p,float radius,Color color,int count) {
            var c=color;c.a=.32f;
            Flat(root,"Ritual halo",p,Vector2.one*radius*2,DungeonVisuals.Soft,c,-19);
            Flat(root,"Ritual ring",p,Vector2.one*radius*2,DungeonVisuals.Ring,c,-18);
            for(int k=0;k<count;k++){
                float a=2*Mathf.PI*k/count;Vector2 v=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var r=Flat(root,"Rune",p+v*radius*.82f,new Vector2(.29f,.08f),PrototypeArt.Square,color,-17);
                r.transform.rotation=Quaternion.Euler(0,0,a*Mathf.Rad2Deg+90);
            }
        }
        void BuildRoom(Transform root,int room) {
            var group=Group(root,"Room "+room+" - "+Title(room));
            Vector2 c=Center(room),h=HalfSize(room);
            Color floor=room==1?new Color(.32f,.39f,.42f):room==2?new Color(.31f,.34f,.48f):room==3?new Color(.28f,.38f,.36f):room==4?new Color(.37f,.39f,.50f):new Color(.43f,.25f,.34f);
            Color wall=room==5?new Color(.53f,.30f,.40f):Color.Lerp(floor,new Color(.58f,.59f,.61f),.35f);
            Color light=room==2?new Color(.67f,.44f,1):room==4?new Color(.42f,.80f,1):room==5?new Color(1,.27f,.38f):new Color(1,.65f,.26f);
            Floor(group,c,h,floor);
            foreach(Vector2 dir in dirs) {
                Vector2 side=new Vector2(-dir.y,dir.x);
                float edge=Extent(room,dir)+.32f,half=Extent(room,side)+.62f;
                Vector2 face=c+dir*edge;
                bool entry=room>1&&dir==-Direction(room-1),exit=room<5&&dir==Direction(room);
                // The nearer, south wall is lower and fades when the player approaches it.
                bool front=dir.y<-.5f;
                float height=settings.wallHeight*(front?.66f:1f)*(room==5?1.22f:1f);
                if(!entry&&!exit)Wall(group,face,dir,half*2,wall,room,height,front);
                else {
                    float section=half-CorridorHalf;
                    Wall(group,face+side*(CorridorHalf+section*.5f),dir,section,wall,room,height,front);
                    Wall(group,face-side*(CorridorHalf+section*.5f),dir,section,wall,room,height,front);
                    var gate=MakeGate(group,face,dir,room,wall);
                    if(entry)entries[room-1]=gate;else exits[room-1]=gate;
                }
                foreach(float sign in new[]{-1f,1f}) {
                    Vector2 p=face+side*sign*(half-1.20f)-dir*.76f;
                    TorchAt(group,p,light,room);
                }
            }
            foreach(float x in new[]{-1f,1f})foreach(float y in new[]{-1f,1f})
                Pillar(group,c+new Vector2(x*(h.x+.05f),y*(h.y+.05f)),wall,room,y<0,settings.wallHeight*(room==5?1.30f:1));
            if(room==2||room==4||room==5)Seal(group,c,room==5?3.25f:2.05f,light,room==5?36:20);
            if(room==5) {
                Seal(group,c,4.05f,new Color(.96f,.56f,.40f),48);
                Vector2 throne=c+new Vector2(h.x+.12f,0);
                Box(group,"Throne pedestal",throne,new Vector2(.82f,2.8f),.56f,wall,9,room);
                Box(group,"Guardian throne",throne+Vector2.right*.19f,new Vector2(.48f,1.9f),2f,wall,13,room,false,.56f);
            }
            // Small debris and mosaics are explicitly decorative, never solid obstacles.
            for(int i=0;i<22;i++) {
                Vector2 p=c+new Vector2(Rand(-h.x+.5f,h.x-.5f),Rand(-h.y+.5f,h.y-.5f));
                if(Mathf.Abs(p.x-c.x)<h.x*.72f&&Mathf.Abs(p.y-c.y)<h.y*.74f)continue;
                var chip=Flat(group,"Loose stone",p,new Vector2(Rand(.09f,.29f),Rand(.07f,.16f)),Stone(rng.Next(12)),wall*.62f,-15);
                chip.transform.rotation=Quaternion.Euler(0,0,Rand(0,180));
            }
            for(int i=0;i<12;i++) {
                Vector2 p=c+new Vector2(Rand(-h.x+1,h.x-1),Rand(-h.y+1,h.y-1));
                var r=Flat(group,"Floating dust",p,Vector2.one*Rand(.08f,.17f),DungeonVisuals.Soft,light,145);
                motes.Add(new Mote{art=r,start=p,phase=Rand(0,6.28f),speed=Rand(.25f,.75f),room=room});
            }
        }
        void BuildCorridor(Transform root,int room) {
            var group=Group(root,"Passage "+room+" to "+(room+1));
            Vector2 c=Center(room),dir=Direction(room),side=new Vector2(-dir.y,dir.x);
            float start=Extent(room,dir),end=Vector2.Distance(c,Center(room+1))-Extent(room+1,dir),length=end-start;
            Vector2 mid=c+dir*((start+end)*.5f);
            bool horizontal=Mathf.Abs(dir.x)>.5f;
            Color corridorTint=room==4?new Color(.35f,.30f,.43f):new Color(.25f,.31f,.35f);
            if(room!=4)Floor(group,mid,horizontal?new Vector2(length*.5f,CorridorHalf):new Vector2(CorridorHalf,length*.5f),corridorTint);
            else {
                Floor(group,c+dir*((start+RespiteStart)*.5f),new Vector2(CorridorHalf,(RespiteStart-start)*.5f),corridorTint);
                Floor(group,c+dir*((RespiteEnd+end)*.5f),new Vector2(CorridorHalf,(end-RespiteEnd)*.5f),corridorTint);
            }
            Color passageWall=new Color(.35f,.42f,.46f);
            if(room!=4) {
                foreach(float sign in new[]{-1f,1f})Wall(group,mid+side*sign*(CorridorHalf+.32f),side*sign,length,passageWall,room,settings.wallHeight*.55f,side.y*sign<-.5f);
            } else {
                float a=RespiteStart,b=RespiteEnd;
                Vector2 rest=c+dir*((a+b)*.5f);
                Floor(group,rest,new Vector2(3.6f,(b-a)*.5f),new Color(.27f,.43f,.47f));
                foreach(float sign in new[]{-1f,1f}) {
                    Wall(group,c+dir*((start+a)*.5f)+side*sign*(CorridorHalf+.32f),side*sign,a-start,passageWall,room,.70f,false);
                    Wall(group,c+dir*((b+end)*.5f)+side*sign*(CorridorHalf+.32f),side*sign,end-b,passageWall,room,.70f,false);
                    Wall(group,rest+side*sign*(3.6f+.32f),side*sign,b-a,passageWall,room,settings.wallHeight,false);
                    Wall(group,c+dir*(a-.32f)+side*sign*((3.6f+CorridorHalf)*.5f),-dir,3.6f-CorridorHalf,passageWall,room,.72f,true);
                    Wall(group,c+dir*(b+.32f)+side*sign*((3.6f+CorridorHalf)*.5f),dir,3.6f-CorridorHalf,passageWall,room,settings.wallHeight,false);
                    Pillar(group,rest+side*sign*3.48f+dir*2.8f,passageWall,room,false,1.15f);
                    TorchAt(group,rest+side*sign*2.8f,new Color(.52f,.80f,1),room);
                }
                Seal(group,rest,2.35f,new Color(.60f,.84f,1),24);
                Vector2 shrine=ShrinePosition;
                Color stone=new Color(.53f,.65f,.67f);
                Box(group,"Marble sanctuary base",shrine,Vector2.one*1.72f,.18f,stone*.72f,8,room);
                Box(group,"Carved marble pedestal",shrine,Vector2.one*1.15f,.34f,stone,12,room,false,.18f);
                Box(group,"Marble cornice",shrine,Vector2.one*1.36f,.12f,new Color(.74f,.80f,.78f),16,room,false,.52f);
                shrineAngel=Flat(group,"Winged goddess — carved marble",shrine,Vector2.one*3.05f,EnemyArt.Angel,Color.white,95);
                shrineAngel.sprite.texture.filterMode=FilterMode.Bilinear;
                shrineAngel.transform.position=(Vector3)shrine+Vector3.back*.52f;
                shrineGlow=DungeonVisuals.Glow(group,shrine,new Color(.32f,1,.70f,.48f),2.75f,-10);
                shrineSigil=Flat(group,"Healing seal",shrine,Vector2.one*2.25f,DungeonVisuals.Ring,new Color(.50f,1,.80f,.90f),-7);
                Seal(group,shrine,1.48f,new Color(.52f,.90f,.73f),28);
                var cross=Flat(group,"Healing cross",shrine,Vector2.one*.58f,EnemyArt.HealingCross,new Color(.65f,1,.82f),143);
                cross.transform.position=(Vector3)shrine+Vector3.back*1.65f;
            }
            var marker=Group(group,"Open passage markers");
            float angle=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            for(int k=0;k<3;k++)foreach(float sign in new[]{-1f,1f}) {
                Vector2 p=c+dir*(start+length*(k+1)/4)+side*sign*.17f;
                var r=Flat(marker,"Direction arrow",p,new Vector2(.51f,.11f),PrototypeArt.Square,new Color(.48f,.96f,.72f),-7);
                r.transform.rotation=Quaternion.Euler(0,0,angle-sign*45);
            }
            markers[room-1]=marker.gameObject;marker.gameObject.SetActive(false);
        }
        static void MoveGate(Gate gate,float dt) {
            if(gate==null)return;
            gate.openness=Mathf.MoveTowards(gate.openness,gate.open?1:0,dt*3.5f);
            float t=Mathf.SmoothStep(0,1,gate.openness);
            gate.a.position=gate.pa-(Vector3)gate.axis*CorridorHalf*t;
            gate.b.position=gate.pb+(Vector3)gate.axis*CorridorHalf*t;
        }
        public void SetPassage(int room,bool open) {
            if(room<1||room>=5)return;
            exits[room-1].open=open;entries[room].open=open;markers[room-1].SetActive(open);
        }
        public void Tick(float dt,Vector2 player,int room,DungeonSettings s) {
            for(int i=0;i<5;i++){MoveGate(entries[i],dt);MoveGate(exits[i],dt);}
            if(shrineAngel!=null&&Camera.main!=null) {
                shrineAngel.transform.rotation=Camera.main.transform.rotation;
                shrineAngel.transform.position=(Vector3)ShrinePosition+Camera.main.transform.up*1.47f+Vector3.back*.52f;
                shrineAngel.sortingOrder=player.y<ShrinePosition.y?90:118;
            }
            foreach(var v in foreground) {
                float dist=Vector2.Distance(v.pos,player);
                float target=(v.room==room||v.room==room-1)&&dist<2.2f?Mathf.Lerp(.18f,1,Mathf.InverseLerp(.55f,2.2f,dist)):1;
                for(int i=0;i<v.faces.Length;i++){var c=v.colors[i];c.a=Mathf.MoveTowards(v.faces[i].color.a,target,dt*5);v.faces[i].color=c;}
            }
            foreach(var t in torches) {
                float wave=.78f+.15f*Mathf.Sin(Time.time*5.7f+t.phase)+.07f*Mathf.Sin(Time.time*13+t.phase);
                Color col=t.tint;col.a=s.ambientGlow*wave;t.glow.color=col;
                t.glow.transform.localScale=Vector3.one*(3.2f+wave*.35f);
                t.flame.transform.localScale=Vector3.one*(.24f+wave*.12f);
            }
            foreach(var m in motes) {
                bool active=s.ambientParticles&&Mathf.Abs(m.room-room)<=1;
                m.art.enabled=active;if(!active)continue;
                float t=Time.time*m.speed+m.phase;
                m.art.transform.position=new Vector3(m.start.x+Mathf.Sin(t)*.45f,m.start.y+Mathf.Sin(t*.73f)*.35f,-.3f-Mathf.Sin(t*.5f)*.20f);
                var c=m.art.color;c.a=.12f+.35f*Mathf.Pow(.5f+.5f*Mathf.Sin(t),2);m.art.color=c;
            }
        }
    }
}
