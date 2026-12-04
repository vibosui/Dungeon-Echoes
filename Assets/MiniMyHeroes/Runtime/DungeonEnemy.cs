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
        float attackTimer, contactTimer, burnTime, slowTime, burnDps, flashTime;
        int pattern;
        float stagger;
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
            Health=MaxHealth;
            Color c=kind==EnemyKind.Shooter?new Color(.75f,.7f,1):Color.white;
            float size=kind==EnemyKind.Boss?2.2f:.95f;
            visual=DungeonVisuals.Actor(transform,kind==EnemyKind.Boss?PrototypeArt.Boss:PrototypeArt.Enemy,c,size,size*.38f,game.ActorRotation);
            attackTimer=Random.Range(.5f,1.1f);
        }
        public void Tick(float dt) {
            if(!Alive)return;
            DungeonVisuals.Pose(visual,game.ActorRotation,Kind==EnemyKind.Boss?.84f:.36f);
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
            visual.color=flashTime>0?Color.Lerp(new Color(1,.45f,.4f),Color.white,Mathf.Clamp01(flashTime/.10f)):slowTime>0?new Color(.5f,.85f,1):burnTime>0?new Color(1,.65f,.35f):Kind==EnemyKind.Shooter?new Color(.75f,.7f,1):Color.white;
            Vector2 p=transform.position, delta=(Vector2)game.Player.transform.position-p;
            float dist=delta.magnitude;
            Vector2 dir=delta.normalized;
            float speed=Kind==EnemyKind.Boss?s.bossSpeed:Kind==EnemyKind.Shooter?s.shooterSpeed:s.meleeSpeed;
            if(slowTime>0)speed*=1-s.iceSlow;
            float approach=Kind==EnemyKind.Melee? .65f : Kind==EnemyKind.Shooter?4.6f:3.2f;
            Vector2 motion=dist>approach?dir:Kind==EnemyKind.Shooter && dist<3.1f?-dir:Vector2.zero;
            motion+=game.Separation(this)*.75f;
            float step=Mathf.Min(dt,stagger);
            stagger=Mathf.Max(0,stagger-dt);
            // Exponential decay integrates to approximately hitKnockback world units.
            float decay=Mathf.Exp(-14f*dt);
            transform.position=game.ClampPosition(p+Vector2.ClampMagnitude(motion,1)*speed*(dt-step)+push*(1-decay)/14f,Radius);
            push*=decay;
            visual.flipX=dir.x<0;
            contactTimer-=dt;
            attackTimer-=dt;
            if(dist<Radius+.45f && contactTimer<=0) {
                game.Player.Hurt(Kind==EnemyKind.Boss?s.bossProjectileDamage:s.meleeDamage);
                contactTimer=.8f;
            }
            if(Kind!=EnemyKind.Melee && attackTimer<=0) {
                if(Kind==EnemyKind.Shooter) {
                    game.Fire(p,dir,s.projectileSpeed,s.projectileDamage,false);
                    attackTimer=s.shooterInterval;
                }
                else {
                    BossAttack(p,dir);
                    attackTimer=s.bossInterval*(Health<MaxHealth*.4f ? .7f:1);
                }
            }
        }
        void BossAttack(Vector2 p,Vector2 dir) {
            float aim=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            switch(pattern++%3) {
                case 0: for(int i=0;i<18;i++)Shot(p,i*20+pattern*9, .85f);
                break;
                case 1:for(int i=-2;i<=2;i++)Shot(p,aim+i*13,1.3f);
                break;
                default:for(int i=0;i<10;i++) {
                    Shot(p,i*36+pattern*11,1.1f);
                    Shot(p,i*36+18+pattern*11,.65f);
                }break;
            }
        }
        void Shot(Vector2 p,float angle,float speed) {
            float a=angle*Mathf.Deg2Rad;
            game.Fire(p,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),s.projectileSpeed*speed,s.bossProjectileDamage,true);
        }
        public void Hurt(float damage,bool flash=true) {
            if(!Alive)return;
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
