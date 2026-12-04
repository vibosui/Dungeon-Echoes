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
        protected Vector2 PlayerPos=>(Vector2)game.Player.transform.position;
        protected void Alpha(SpriteRenderer r,float alpha){if(r!=null)r.color=new Color(tint.r,tint.g,tint.b,Mathf.Clamp01(alpha));}
        protected bool InsideCircle(Vector2 p,float radius)=>Vector2.Distance(PlayerPos,p)<=radius;
        protected void Circle(Vector2 p,float radius,out SpriteRenderer fill,out SpriteRenderer outline){
            fill=Shape("Elemental danger",p,Vector2.one*radius*2,EnemyArt.Disc,.22f,40);
            outline=Shape("Elemental warning edge",p,Vector2.one*radius*2,EnemyArt.Outline,.88f,41);
        }
        protected sealed class Inferno : BossElementalAttack {
            readonly Vector2[] centers=new Vector2[3];
            readonly SpriteRenderer[] fills=new SpriteRenderer[3],edges=new SpriteRenderer[3];
            readonly SpriteRenderer[] embers=new SpriteRenderer[15];
            const float Radius=1.38f;
            bool erupted;float nextDamage;
            public Inferno(DungeonGame g,Transform b,DungeonSettings s):base(g,b,s,Element.Fire,"ERUPÇÃO INFERNAL"){
                Vector2 p=PlayerPos,d=(p-(Vector2)b.position).normalized;if(d.sqrMagnitude<.01f)d=Vector2.up;
                Vector2 side=new Vector2(-d.y,d.x);
                centers[0]=g.ClampPosition(p,Radius);
                centers[1]=g.ClampPosition(p+side*2.55f+d*.8f,Radius);
                centers[2]=g.ClampPosition(p-side*2.55f+d*.8f,Radius);
                for(int i=0;i<3;i++){
                    Circle(centers[i],Radius,out fills[i],out edges[i]);
                    for(int j=0;j<5;j++){int k=i*5+j;embers[k]=Shape("Burning ground flame",centers[i],new Vector2(.36f,.58f),ElementalVfx.ParticleArt(Element.Fire,0),0,125);}
                }
            }
            protected override bool Step(float dt){
                float warning=Mathf.Max(.3f,settings.bossFireWarning),duration=Mathf.Max(.5f,settings.bossFireDuration);
                if(age<warning){for(int i=0;i<3;i++){Alpha(fills[i],.16f+.22f*age/warning);Alpha(edges[i],.7f+.3f*Mathf.Sin(age*15));}return true;}
                float t=age-warning;
                if(!erupted){erupted=true;for(int i=0;i<3;i++)game.BossImpact(centers[i],Radius);}
                if(t>=duration)return false;
                for(int i=0;i<3;i++){
                    Alpha(fills[i],.24f+.07f*Mathf.Sin(t*8));Alpha(edges[i],.72f*(1-t/duration));
                    for(int j=0;j<5;j++){
                        float a=j*6.283185f/5,phase=Mathf.Repeat(t*.8f+j*.19f,1);
                        var r=embers[i*5+j];r.transform.position=(Vector3)(centers[i]+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*.83f)+Vector3.back*.14f;
                        r.transform.rotation=game.ActorRotation;r.transform.localScale=new Vector3(.38f,.55f+.28f*phase,1);Alpha(r,.65f+.26f*Mathf.Sin(phase*Mathf.PI));
                    }
                }
                if(t>=nextDamage){nextDamage=t+.36f;for(int i=0;i<3;i++)if(InsideCircle(centers[i],Radius)){game.BossHit(settings.bossFireZoneDamage,Element.Fire);break;}}
                return true;
            }
        }
        protected sealed class GlacialPrison : BossElementalAttack {
            readonly SpriteRenderer[] lanes=new SpriteRenderer[5];
            readonly SpriteRenderer[] shards=new SpriteRenderer[24];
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
                    for(int j=0;j<6;j++){
                        float offset=Mathf.Lerp(-.88f,.88f,j/5f);
                        Vector2 q=at+(vertical?Vector2.up*half.y:Vector2.right*half.x)*offset;
                        shards[n++]=Shape("Ice eruption",q,new Vector2(.42f,.85f),ElementalVfx.Shard,0,125);
                    }
                }
            }
            Vector2 LaneCenter(int i)=>center+(vertical?Vector2.right:Vector2.up)*((i-2)*cell);
            protected override bool Step(float dt){
                float warning=Mathf.Max(.3f,settings.bossIceWarning);
                if(age<warning){foreach(var r in lanes)Alpha(r,.18f+.26f*age/warning);return true;}
                if(!struck){
                    struck=true;game.Sound("IceHit");game.PunchFeedback(true);
                    float axis=vertical?PlayerPos.x-center.x:PlayerPos.y-center.y;
                    int lane=Mathf.Clamp(Mathf.FloorToInt((axis+(vertical?half.x:half.y))/cell),0,4);
                    if(lane!=safe)game.BossHit(settings.bossIceLaneDamage,Element.Ice);
                }
                float t=(age-warning)/.9f;if(t>=1)return false;
                foreach(var r in lanes)Alpha(r,.52f*(1-t));
                foreach(var r in shards){if(r==null)continue;r.transform.rotation=game.ActorRotation;r.transform.localScale=new Vector3(.42f,.85f*Mathf.Lerp(.4f,1,Mathf.Clamp01(t*7)),1);Alpha(r,1-t);}
                return true;
            }
        }
        protected sealed class ThunderJudgment : BossElementalAttack {
            SpriteRenderer fill,edge,bolt;
            Vector2 target;
            float clock;
            int count;
            bool struck;
            const float Radius=1.12f;
            public ThunderJudgment(DungeonGame g,Transform b,DungeonSettings s):base(g,b,s,Element.Lightning,"JULGAMENTO CELESTE"){
                Circle(PlayerPos,Radius,out fill,out edge);
                bolt=Shape("Lightning column",PlayerPos,new Vector2(.95f,3.2f),ElementalVfx.ParticleArt(Element.Lightning,0),0,145);
                Aim();
            }
            void Aim(){target=game.ClampPosition(PlayerPos,.30f);fill.transform.position=target;edge.transform.position=target;clock=0;struck=false;Alpha(bolt,0);Alpha(fill,.18f);Alpha(edge,.9f);}
            protected override bool Step(float dt){
                clock+=dt;float warning=Mathf.Max(.3f,settings.bossLightningWarning);
                if(!struck&&clock<warning){Alpha(fill,.18f+.29f*clock/warning);Alpha(edge,.65f+.35f*Mathf.Abs(Mathf.Sin(clock*20)));return true;}
                if(!struck){
                    struck=true;count++;
                    if(InsideCircle(target,Radius))game.BossHit(settings.bossLightningStrikeDamage,Element.Lightning);
                    game.BossImpact(target,Radius);game.Sound("LightningHit");
                    for(int i=0;i<6;i++){float a=(i*60+count*19)*Mathf.Deg2Rad;game.Fire(target,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),settings.projectileSpeed*.86f,settings.bossProjectileDamage*.65f,true);}
                    bolt.transform.position=(Vector3)target+game.ActorRotation*Vector3.up*1.35f;bolt.transform.rotation=game.ActorRotation*Quaternion.Euler(0,0,90);
                }
                float t=(clock-warning)/.38f;
                Alpha(fill,.42f*(1-t));Alpha(edge,1-t);Alpha(bolt,1-t);
                if(t>=1){if(count>=3)return false;Aim();}
                return true;
            }
        }
    }
}
