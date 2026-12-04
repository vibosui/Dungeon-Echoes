using UnityEngine;
namespace MiniMyHeroes {
    // Stateful attack strategy, ticked only by the encounter. No independent Update or coroutines.
    public interface IBossElementalAttack {
        bool Tick(float dt);
        void Cancel();
    }
    internal abstract class BossElementalAttack : IBossElementalAttack {
        protected readonly DungeonGame game;
        protected readonly Transform boss;
        protected readonly DungeonSettings settings;
        protected readonly GameObject root;
        protected readonly Color tint;
        protected float age;
        protected BossElementalAttack(DungeonGame game,Transform boss,DungeonSettings settings,Element element,string name){
            this.game=game;this.boss=boss;this.settings=settings;tint=ElementalVfx.Tint(element);
            root=new GameObject(name);root.transform.SetParent(boss.parent,false);
            game.Say(boss,name,1.8f,true);game.Sound("charge");
        }
        public static IBossElementalAttack Create(DungeonGame game,Transform boss,Element element,DungeonSettings settings){
            switch(element){
                case Element.Fire:return new Inferno(game,boss,settings);
                case Element.Ice:return new GlacialPrison(game,boss,settings);
                case Element.Lightning:return new ThunderJudgment(game,boss,settings);
                default:return null;
            }
        }
        public bool Tick(float dt){if(root==null||boss==null||game.Current!=DungeonGame.State.Combat||game.StolenElement==Element.None)return false;age+=dt;return Step(dt);}
        protected abstract bool Step(float dt);
        public void Cancel(){if(root!=null){root.SetActive(false);Object.Destroy(root);}}
        protected SpriteRenderer Shape(string name,Vector2 pos,Vector2 size,Sprite sprite,float alpha,int order=42){
            var g=PrototypeArt.Shape(name,root.transform,pos,size,sprite,new Color(tint.r,tint.g,tint.b,alpha),order);
            return g.GetComponent<SpriteRenderer>();
        }
        protected SpriteRenderer Art(string name,Vector2 pos,Vector2 size,Sprite sprite,int order=125){
            var r=Shape(name,pos,size,sprite,0,order);r.color=new Color(1,1,1,0);return r;
        }
        protected static void ArtAlpha(SpriteRenderer r,float opacity){if(r!=null)r.color=new Color(1,1,1,Mathf.Clamp01(opacity));}
        protected Vector2 PlayerPos=>(Vector2)game.Player.transform.position;
        protected void Alpha(SpriteRenderer r,float alpha){if(r!=null)r.color=new Color(tint.r,tint.g,tint.b,Mathf.Clamp01(alpha));}
        protected bool InsideCircle(Vector2 p,float radius)=>Vector2.Distance(PlayerPos,p)<=radius;
        protected void Circle(Vector2 p,float radius,out SpriteRenderer fill,out SpriteRenderer outline){
            fill=Shape("Elemental danger",p,Vector2.one*radius*2,EnemyArt.Disc,.22f,40);
            outline=Shape("Elemental warning edge",p,Vector2.one*radius*2,EnemyArt.Outline,.88f,41);
        }
        protected sealed class Inferno : BossElementalAttack {
            readonly Vector2[] centers=new Vector2[3];
            readonly SpriteRenderer[] fills=new SpriteRenderer[3],edges=new SpriteRenderer[3],runes=new SpriteRenderer[3],lava=new SpriteRenderer[3];
            readonly SpriteRenderer[] columns=new SpriteRenderer[9];
            readonly float radius;
            bool erupted;float nextDamage;
            public Inferno(DungeonGame g,Transform b,DungeonSettings s):base(g,b,s,Element.Fire,"ERUPÇÃO INFERNAL"){
                radius=Mathf.Max(.8f,s.bossFireZoneRadius);
                Vector2 p=PlayerPos,d=(p-(Vector2)b.position).normalized;if(d.sqrMagnitude<.01f)d=Vector2.up;
                Vector2 side=new Vector2(-d.y,d.x);
                centers[0]=g.ClampPosition(p,radius);
                centers[1]=g.ClampPosition(p+side*radius*1.85f+d*.7f,radius);
                centers[2]=g.ClampPosition(p-side*radius*1.85f+d*.7f,radius);
                // Avoid collapsing all three marks into the same corner.
                Vector2 mid=DungeonLayout.Center(g.Room);
                for(int i=1;i<3;i++)if(Vector2.Distance(centers[i],centers[0])<radius)
                    centers[i]=g.ClampPosition(Vector2.Lerp(centers[0],mid,.65f)+(i==1?side:-side)*radius,radius);
                for(int i=0;i<3;i++){
                    Circle(centers[i],radius,out fills[i],out edges[i]);
                    runes[i]=Art("Infernal seal",centers[i],Vector2.one*radius*2,BossSpellArt.Seal,43);
                    lava[i]=Art("Molten fissures",centers[i],Vector2.one*radius*2,BossSpellArt.Lava,44);
                    for(int j=0;j<3;j++)columns[i*3+j]=Art("Flame eruption",centers[i],new Vector2(1.5f,2.8f),BossSpellArt.Flame(j),126);
                }
            }
            protected override bool Step(float dt){
                float warning=Mathf.Max(.3f,settings.bossFireWarning),duration=Mathf.Max(.5f,settings.bossFireDuration);
                if(age<warning){
                    for(int i=0;i<3;i++){Alpha(fills[i],.20f+.24f*age/warning);Alpha(edges[i],.82f);ArtAlpha(runes[i],.60f+.40f*age/warning);runes[i].transform.rotation=Quaternion.Euler(0,0,age*25);}
                    return true;
                }
                float t=age-warning;
                if(!erupted){erupted=true;for(int i=0;i<3;i++)game.BossImpact(centers[i],radius);game.Sound("FireHit");}
                if(t>=duration)return false;
                float fade=Mathf.Clamp01((duration-t)/.45f);
                for(int i=0;i<3;i++){
                    Alpha(fills[i],.30f*fade);Alpha(edges[i],.92f*fade);ArtAlpha(runes[i],.48f*fade);ArtAlpha(lava[i],(.82f+.12f*Mathf.Sin(t*9))*fade);
                    for(int j=0;j<3;j++){
                        float phase=Mathf.Repeat(t*1.7f+j*.29f+i*.17f,1);
                        float blast=1+1.05f*Mathf.Exp(-t*6);
                        var r=columns[i*3+j];Vector2 ground=centers[i]+Vector2.right*((j-1)*radius*.52f)+Vector2.up*(j==1?.25f:-.18f);
                        float height=(1.35f+.65f*Mathf.Sin(phase*Mathf.PI))*blast;
                        r.transform.position=(Vector3)ground+game.ActorRotation*Vector3.up*(height*.40f)+Vector3.back*.12f;
                        r.transform.rotation=game.ActorRotation*Quaternion.Euler(0,0,(j-1)*9+Mathf.Sin(t*8+j)*4);
                        r.transform.localScale=new Vector3(radius*.78f*blast,height,1);ArtAlpha(r,fade*(.75f+.25f*Mathf.Sin(phase*Mathf.PI)));
                    }
                }
                if(t>=nextDamage){nextDamage=t+.36f;for(int i=0;i<3;i++)if(InsideCircle(centers[i],radius)){game.BossHit(settings.bossFireZoneDamage,Element.Fire);break;}}
                return true;
            }
        }
        protected sealed class GlacialPrison : BossElementalAttack {
            readonly SpriteRenderer[] lanes=new SpriteRenderer[5],frost=new SpriteRenderer[5],borders=new SpriteRenderer[10];
            readonly SpriteRenderer[] shards=new SpriteRenderer[28],mist=new SpriteRenderer[20],runes=new SpriteRenderer[5];
            readonly Vector2[] mistBases=new Vector2[20];
            readonly Vector2[] shardBases=new Vector2[28];
            readonly Vector2 center,half;
            readonly bool vertical;
            readonly int safe;
            readonly float cell;
            bool struck;
            public GlacialPrison(DungeonGame g,Transform b,DungeonSettings s):base(g,b,s,Element.Ice,"PRISÃO GLACIAL"){
                center=DungeonLayout.Center(g.Room);half=DungeonLayout.HalfSize(g.Room)-Vector2.one*DungeonGame.WallInset;
                vertical=Random.value<.5f;cell=(vertical?half.x:half.y)*2/5;
                float playerAxis=vertical?PlayerPos.x-center.x:PlayerPos.y-center.y;
                int current=Mathf.Clamp(Mathf.FloorToInt((playerAxis+(vertical?half.x:half.y))/cell),0,4);
                safe=current==0?1:current==4?3:current+(Random.value<.5f?-1:1);
                int n=0;
                for(int i=0;i<5;i++){
                    Vector2 at=LaneCenter(i);
                    Vector2 size=vertical?new Vector2(cell,half.y*2):new Vector2(half.x*2,cell);
                    if(i==safe)continue;
                    lanes[i]=Shape("Freezing lane",at,size,PrototypeArt.Square,.26f,40);
                    frost[i]=Art("Fractured frozen floor",at,size,BossSpellArt.FrostFloor,43);
                    runes[i]=Art("Glacial seal",at,Vector2.one*Mathf.Min(cell*.9f,2.4f),BossSpellArt.SnowRune,44);
                    for(int k=0;k<4;k++){
                        Vector2 m=at+(vertical?Vector2.up*half.y:Vector2.right*half.x)*Mathf.Lerp(-.73f,.73f,k/3f);
                        int ix=i*4+k;mistBases[ix]=m;mist[ix]=Art("Freezing mist",m,Vector2.one,BossSpellArt.FrostMist,121);
                    }
                    for(int k=0;k<2;k++){
                        Vector2 off=(vertical?Vector2.right:Vector2.up)*(k==0?-cell*.5f:cell*.5f);
                        borders[i*2+k]=Shape("Lane edge",at+off,vertical?new Vector2(.035f,size.y):new Vector2(size.x,.035f),PrototypeArt.Square,.8f,41);
                    }
                    // An orderly ridge of tall, faceted crystal clusters rather than tiny particles.
                    for(int j=0;j<7;j++){
                        float offset=Mathf.Lerp(-.86f,.86f,j/6f);
                        Vector2 q=at+(vertical?Vector2.up*half.y:Vector2.right*half.x)*offset;
                        shardBases[n]=q;shards[n]=Art("Glacial crystal formation",q,Vector2.one,BossSpellArt.IceCluster(j%3),125);n++;
                    }
                }
            }
            Vector2 LaneCenter(int i)=>center+(vertical?Vector2.right:Vector2.up)*((i-2)*cell);
            protected override bool Step(float dt){
                float warning=Mathf.Max(.3f,settings.bossIceWarning);
                if(age<warning){
                    foreach(var r in lanes)Alpha(r,.18f+.26f*age/warning);
                    foreach(var r in frost)ArtAlpha(r,.18f+.24f*age/warning);
                    foreach(var r in runes)if(r!=null){ArtAlpha(r,.42f+.50f*age/warning);r.transform.rotation=Quaternion.Euler(0,0,age*24);}
                    return true;
                }
                if(!struck){
                    struck=true;game.Sound("IceHit");game.PunchFeedback(true);
                    float axis=vertical?PlayerPos.x-center.x:PlayerPos.y-center.y;
                    int lane=Mathf.Clamp(Mathf.FloorToInt((axis+(vertical?half.x:half.y))/cell),0,4);
                    if(lane!=safe)game.BossHit(settings.bossIceLaneDamage,Element.Ice);
                }
                float t=(age-warning)/1.65f;if(t>=1)return false;
                float fade=Mathf.Clamp01((1-t)*3);
                foreach(var r in lanes)Alpha(r,.43f*fade);
                foreach(var r in frost)ArtAlpha(r,.88f*fade);
                foreach(var r in borders)Alpha(r,.85f*fade);
                foreach(var r in runes)ArtAlpha(r,.48f*fade);
                for(int k=0;k<mist.Length;k++)if(mist[k]!=null){
                    var r=mist[k];float u=Mathf.Clamp01(t*3);
                    r.transform.position=(Vector3)mistBases[k]+Vector3.back*.07f;
                    r.transform.localScale=new Vector3(Mathf.Min(cell*.97f,2.5f),.7f+u*1.2f,1);
                    ArtAlpha(r,fade*Mathf.Sin(Mathf.Clamp01(t*1.35f)*Mathf.PI)*.90f);
                }
                for(int i=0;i<shards.Length;i++){
                    var r=shards[i];if(r==null)continue;
                    float rise=Mathf.SmoothStep(0,1,Mathf.Clamp01(t*10-i%7*.035f));
                    float height=(2.10f+(i%3)*.35f)*rise;
                    r.transform.position=(Vector3)shardBases[i]+game.ActorRotation*Vector3.up*(height*.40f)+Vector3.back*.10f;
                    r.transform.rotation=game.ActorRotation;
                    r.transform.localScale=new Vector3(Mathf.Min(cell*.85f,2.0f),Mathf.Max(.01f,height),1);ArtAlpha(r,fade*rise);
                }
                return true;
            }
        }
        protected sealed class ThunderJudgment : BossElementalAttack {
            SpriteRenderer fill,edge,bolt,seal,horizontal,vertical,hLine,vLine,ring,halo;
            readonly SpriteRenderer[] branches=new SpriteRenderer[4];
            Vector2 target,center,half;
            float clock;
            int count;
            bool struck;
            readonly float radius,lane;
            public ThunderJudgment(DungeonGame g,Transform b,DungeonSettings s):base(g,b,s,Element.Lightning,"JULGAMENTO CELESTE"){
                radius=Mathf.Max(.5f,s.bossLightningRadius);lane=Mathf.Max(.25f,s.bossLightningLaneHalfWidth);
                center=DungeonLayout.Center(g.Room);half=DungeonLayout.HalfSize(g.Room)-Vector2.one*DungeonGame.WallInset;
                Circle(PlayerPos,radius,out fill,out edge);
                seal=Art("Thunder seal",PlayerPos,Vector2.one*radius*2,BossSpellArt.Seal,43);
                horizontal=Shape("Horizontal lightning hazard",PlayerPos,new Vector2(half.x*2,lane*2),PrototypeArt.Square,0,40);
                vertical=Shape("Vertical lightning hazard",PlayerPos,new Vector2(lane*2,half.y*2),PrototypeArt.Square,0,40);
                hLine=Art("Horizontal lightning fracture",PlayerPos,new Vector2(half.x*2,lane*2),BossSpellArt.GroundArc,44);
                vLine=Art("Vertical lightning fracture",PlayerPos,new Vector2(half.y*2,lane*2),BossSpellArt.GroundArc,44);
                vLine.transform.rotation=Quaternion.Euler(0,0,90);
                bolt=Art("Descending lightning column",PlayerPos,new Vector2(1.9f,5.6f),BossSpellArt.Lightning(0),145);
                ring=Art("Electric expanding ring",PlayerPos,Vector2.one*radius*2,BossSpellArt.ThunderRing,45);
                halo=Art("Electric flash",PlayerPos,Vector2.one*radius*2,BossSpellArt.FrostMist,46);
                for(int i=0;i<branches.Length;i++)branches[i]=Art("Branching thunder",PlayerPos,new Vector2(.85f,3.8f),BossSpellArt.Lightning(i%3),144);
                Aim();
            }
            void Aim(){
                target=game.ClampPosition(PlayerPos,.30f);fill.transform.position=target;edge.transform.position=target;seal.transform.position=target;
                horizontal.transform.position=hLine.transform.position=new Vector3(center.x,target.y,0);
                vertical.transform.position=vLine.transform.position=new Vector3(target.x,center.y,0);
                ring.transform.position=halo.transform.position=target;ArtAlpha(ring,0);ArtAlpha(halo,0);foreach(var r in branches)ArtAlpha(r,0);
                clock=0;struck=false;ArtAlpha(bolt,0);ArtAlpha(hLine,0);ArtAlpha(vLine,0);Alpha(fill,.18f);Alpha(edge,.9f);
            }
            protected override bool Step(float dt){
                clock+=dt;float warning=Mathf.Max(.45f,settings.bossLightningWarning);
                if(!struck&&clock<warning){
                    float k=clock/warning;Alpha(fill,.18f+.29f*k);Alpha(edge,.85f);
                    Alpha(horizontal,.18f+.24f*k);Alpha(vertical,.18f+.24f*k);ArtAlpha(seal,.60f+.40f*k);
                    ArtAlpha(hLine,.20f+.22f*k);ArtAlpha(vLine,.20f+.22f*k);return true;
                }
                if(!struck){
                    struck=true;count++;
                    Vector2 d=PlayerPos-target;
                    if(InsideCircle(target,radius)||Mathf.Abs(d.x)<=lane||Mathf.Abs(d.y)<=lane)game.BossHit(settings.bossLightningStrikeDamage,Element.Lightning);
                    game.BossImpact(target,radius);game.Sound("LightningHit");
                    for(int i=0;i<6;i++){float a=(i*60+count*19)*Mathf.Deg2Rad;game.Fire(target,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),settings.projectileSpeed*.86f,settings.bossProjectileDamage*.65f,true);}
                    bolt.sprite=BossSpellArt.Lightning(count%3);
                    bolt.transform.position=(Vector3)target+game.ActorRotation*Vector3.up*2.45f;bolt.transform.rotation=game.ActorRotation;
                }
                float t=(clock-warning)/.70f;
                Alpha(fill,.42f*(1-t));Alpha(edge,1-t);Alpha(horizontal,.38f*(1-t));Alpha(vertical,.38f*(1-t));
                ArtAlpha(seal,1-t);ArtAlpha(bolt,Mathf.Clamp01(1-t*1.5f));ArtAlpha(hLine,1-t);ArtAlpha(vLine,1-t);
                float u=Mathf.Clamp01(t),flash=Mathf.Clamp01(1-u*4);
                ring.transform.localScale=Vector3.one*(radius*2*Mathf.Lerp(.22f,1,u));ArtAlpha(ring,1-u);
                ArtAlpha(halo,flash*.82f);
                bolt.sprite=BossSpellArt.Lightning((count+Mathf.FloorToInt(clock*24))%3);
                for(int i=0;i<branches.Length;i++){
                    var r=branches[i];float sign=i%2==0?-1:1;
                    r.transform.position=(Vector3)target+game.ActorRotation*new Vector3(sign*(.25f+.26f*(i/2)),1.62f,0);
                    r.transform.rotation=game.ActorRotation*Quaternion.Euler(0,0,-sign*(16+12*(i/2)));
                    ArtAlpha(r,Mathf.Clamp01(1-u*2.3f)*(.50f+.50f*Mathf.Abs(Mathf.Sin(clock*45+i*2))));
                }
                if(t>=1){if(count>=3)return false;Aim();}
                return true;
            }
        }

    }
}
