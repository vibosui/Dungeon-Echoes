using UnityEngine;
namespace MiniMyHeroes {
    public enum EnemyKind {
        Melee, Shooter, Boss
    }
    public sealed class DungeonEnemy : MonoBehaviour {
        DungeonGame game;
        DungeonSettings s;
        SpriteRenderer visual;
        public EnemyKind Kind {
            get;
            private set;
        }
        public float Health {
            get;
            private set;
        } public float MaxHealth {
            get;
            private set;
        }
        public float Radius => Kind==EnemyKind.Boss ? .85f : .36f;
        public bool Alive => Health>0;
        public bool Targetable=>Alive&&!airborne;
        bool airborne;
        float leapTime,leapTotal,animationClock;
        Vector2 leapFrom,leapTarget;
        GameObject warning;
        SpriteRenderer warningFill,warningRing;
        float attackTimer, contactTimer, burnTime, slowTime, burnDps, flashTime;
        int pattern;
        float stagger;
        float windup,attackPose;
        Vector2 attackDirection;
        Vector2 push;
        public void Impact(Vector2 direction) {
            if(Kind==EnemyKind.Boss)return;
            stagger=Mathf.Max(stagger,s.hitStagger);
            push=direction*Mathf.Max(0,s.hitKnockback)*14f;
        }
        float pendingBurn, burnTextAt, statusVfxClock;
        public void Init(DungeonGame g,EnemyKind kind) {
            game=g;
            s=g.settings;
            Kind=kind;
            MaxHealth=kind==EnemyKind.Boss?s.bossHealth:kind==EnemyKind.Shooter?s.shooterHealth:s.meleeHealth;
            if(kind!=EnemyKind.Boss)MaxHealth*=1+Mathf.Max(0,g.Room-1)*Mathf.Max(0,s.roomHealthStep);
            MaxHealth*=g.EnemyHealthFactor;
            Health=MaxHealth;
            Color c=Color.white;
            float size=kind==EnemyKind.Boss?2.2f:.95f;
            visual=DungeonVisuals.Actor(transform,EnemyArt.Frame(kind,false,0),c,size,size*.43f,game.ActorRotation);
            attackTimer=Random.Range(.5f,1.1f);
        }
        public void Tick(float dt) {
            if(!Alive)return;
            DungeonVisuals.Pose(visual,game.ActorRotation,Kind==EnemyKind.Boss?.95f:.41f);
            if(burnTime>0) {
                float applied=Mathf.Min(dt,burnTime);
                burnTime-=applied;
                Hurt(burnDps*applied,false);
                if(!Alive)return;
            }
            if(pendingBurn>0 && (burnTime<=0 || Time.time>=burnTextAt))FlushBurn();
            slowTime=Mathf.Max(0,slowTime-dt);
            statusVfxClock-=dt;
            if(statusVfxClock<=0&&(burnTime>0||slowTime>0)) {
                statusVfxClock=.19f;
                ElementalVfx.Status(transform,Radius,burnTime>0?Element.Fire:Element.Ice);
            }
            flashTime=Mathf.Max(0,flashTime-dt);
            visual.color=flashTime>0?Color.Lerp(new Color(1,.45f,.4f),Color.white,Mathf.Clamp01(flashTime/.10f)):slowTime>0?new Color(.5f,.85f,1):burnTime>0?new Color(1,.65f,.35f):Color.white;
            if(Kind==EnemyKind.Boss&&leapTime>0){TickLeap(dt);return;}
            Vector2 p=transform.position, delta=(Vector2)game.Player.transform.position-p;
            float dist=delta.magnitude;
            Vector2 dir=delta.normalized;
            float speed=Kind==EnemyKind.Boss?s.bossSpeed:Kind==EnemyKind.Shooter?s.shooterSpeed:s.meleeSpeed;
            speed*=game.EnemySpeedFactor;
            if(slowTime>0)speed*=1-s.iceSlow;
            float approach=Kind==EnemyKind.Melee? .65f : Kind==EnemyKind.Shooter?4.6f:3.2f;
            Vector2 motion=dist>approach?dir:Kind==EnemyKind.Shooter && dist<3.1f?-dir:Vector2.zero;
            motion+=game.Separation(this)*.75f;
            if(windup>0)motion=Vector2.zero;
            animationClock+=dt;
            bool moving=motion.sqrMagnitude>.04f;
            attackPose=Mathf.Max(0,attackPose-dt);
            visual.sprite=windup>0?EnemyArt.Attack(Kind,0):attackPose>0?EnemyArt.Attack(Kind,1):EnemyArt.Frame(Kind,moving,Mathf.FloorToInt(animationClock*(moving?8:3)));
            float step=Mathf.Min(dt,stagger);
            stagger=Mathf.Max(0,stagger-dt);
            // Exponential decay integrates to approximately hitKnockback world units.
            float decay=Mathf.Exp(-14f*dt);
            transform.position=game.ClampPosition(p+Vector2.ClampMagnitude(motion,1)*speed*(dt-step)+push*(1-decay)/14f,Radius);
            push*=decay;
            if(Mathf.Abs((windup>0?attackDirection:dir).x)>.05f)visual.flipX=(windup>0?attackDirection:dir).x<0;
            contactTimer-=dt;attackTimer-=dt;
            if(windup>0) {
                windup-=dt;
                if(windup<=0) {
                    windup=0;attackPose=.20f;
                    Vector2 here=transform.position;
                    if(Kind==EnemyKind.Shooter) {
                        game.Fire(here,attackDirection,s.projectileSpeed*1.22f,s.projectileDamage,false);
                    } else if(Kind==EnemyKind.Melee) {
                        Vector2 target=(Vector2)game.Player.transform.position-here;
                        SlashEffect.Play(transform.parent,transform,attackDirection,1.0f,88,new Color(.83f,.77f,.57f),.20f,false);
                        if(target.magnitude<=Radius+.63f&&Vector2.Angle(attackDirection,target)<=65)game.Player.Hurt(s.meleeDamage);
                    } else BossAttack(here,attackDirection);
                }
                return;
            }
            if(Kind==EnemyKind.Boss&&dist<Radius+.45f&&contactTimer<=0) {
                game.Player.Hurt(s.bossProjectileDamage);contactTimer=.8f;
            }
            if(attackTimer<=0&&(Kind!=EnemyKind.Melee||dist<Radius+.65f)) {
                attackDirection=dir.sqrMagnitude>.001f?dir:Vector2.right;
                windup=Kind==EnemyKind.Shooter?.40f:Kind==EnemyKind.Melee?.24f:.26f;
                float interval=Kind==EnemyKind.Shooter?s.shooterInterval:Kind==EnemyKind.Melee?.80f:s.bossInterval*(Health<MaxHealth*.4f?.7f:1);
                attackTimer=Mathf.Max(windup+.15f,interval*game.EnemyIntervalFactor);
                visual.sprite=EnemyArt.Attack(Kind,0);
            }
        }
        void BossAttack(Vector2 p,Vector2 dir) {
            float aim=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            switch(pattern++%4) {
                case 0: for(int i=0;i<18;i++)Shot(p,i*20+pattern*9, .85f);
                break;
                case 1:for(int i=-2;i<=2;i++)Shot(p,aim+i*13,1.3f);
                break;
                case 2:for(int i=0;i<10;i++) {
                    Shot(p,i*36+pattern*11,1.1f);
                    Shot(p,i*36+18+pattern*11,.65f);
                }break;
                default:BeginLeap();break;
            }
        }
        void BeginLeap() {
            leapFrom=transform.position;
            leapTarget=game.ClampPosition(game.Player.transform.position,Radius);
            leapTotal=Mathf.Max(.5f,s.bossLeapWarning);leapTime=leapTotal;airborne=false;
            warning=new GameObject("Guardian landing warning");warning.transform.SetParent(transform.parent,false);warning.transform.position=leapTarget;
            float size=Mathf.Max(.3f,s.bossLeapRadius)*2;
            warningFill=PrototypeArt.Shape("Danger area",warning.transform,leapTarget,Vector2.one*size,EnemyArt.Disc,new Color(1,.12f,.23f,.26f),40).GetComponent<SpriteRenderer>();
            warningRing=PrototypeArt.Shape("Danger outline",warning.transform,leapTarget,Vector2.one*size,EnemyArt.Outline,new Color(1,.30f,.36f,.9f),41).GetComponent<SpriteRenderer>();
        }
        void TickLeap(float dt) {
            leapTime=Mathf.Max(0,leapTime-dt);
            float t=1-leapTime/leapTotal;
            if(warning!=null) {
                warningFill.color=new Color(1,.12f,.23f,.15f+.32f*t);
                warningRing.color=new Color(1,.48f,.38f,.65f+.35f*Mathf.Abs(Mathf.Sin(t*18)));
            }
            airborne=t>=.25f&&t<1;
            float flight=Mathf.Clamp01((t-.25f)/.75f);
            transform.position=Vector2.Lerp(leapFrom,leapTarget,Mathf.SmoothStep(0,1,flight));
            visual.sprite=EnemyArt.Attack(Kind,0);
            DungeonVisuals.Pose(visual,game.ActorRotation,.95f+Mathf.Sin(flight*Mathf.PI)*2.4f);
            if(leapTime>0)return;
            airborne=false;transform.position=leapTarget;
            if(warning!=null){Destroy(warning);warning=null;}
            game.Pulse(leapTarget,new Color(1,.24f,.38f,.95f),s.bossLeapRadius*2);
            game.Pulse(leapTarget,new Color(1,.72f,.36f,.85f),s.bossLeapRadius*1.2f);
            if(Vector2.Distance(game.Player.transform.position,leapTarget)<=s.bossLeapRadius+.28f)game.Player.Hurt(s.bossLeapDamage);
            attackTimer=Mathf.Max(.45f,s.bossInterval*.85f*game.EnemyIntervalFactor);contactTimer=.55f;
        }
        void OnDestroy(){if(warning!=null)Destroy(warning);}
        void Shot(Vector2 p,float angle,float speed) {
            float a=angle*Mathf.Deg2Rad;
            game.Fire(p,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),s.projectileSpeed*speed,s.bossProjectileDamage,true);
        }
        public float Hurt(float damage,bool flash=true) {
            if(!Alive||(flash&&airborne))return 0;
            float applied=Mathf.Min(Health,Mathf.Max(0,damage));
            Health-=applied;
            if(applied>0) {
                if(flash)game.Feedback(transform.position,applied,FeedbackKind.Damage,Radius+.25f);
                else {
                    if(pendingBurn<=0)burnTextAt=Time.time+.3f;
                    pendingBurn+=applied;
                }
            }
            if(flash)flashTime=.1f;
            if(!Alive) {
                FlushBurn();
                game.RemoveEnemy(this);
                Destroy(gameObject);
            }
            return applied;
        }
        void FlushBurn() {
            if(pendingBurn<=0)return;
            game.Feedback(transform.position,pendingBurn,FeedbackKind.Burn,Radius+.25f);
            pendingBurn=0;
        }
        public void ApplyElement(Element e) {
            if(e==Element.Fire) {
                burnTime=s.fireDuration;
                burnDps=s.fireDps;
            }if(e==Element.Ice)slowTime=s.iceDuration;
        }
    }
}
