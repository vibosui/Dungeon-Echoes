using UnityEngine;
namespace MiniMyHeroes {
    public sealed class DungeonPlayer : MonoBehaviour {
        DungeonGame game;
        DungeonSettings s;
        SpriteRenderer visual;
        public float Health {
            get;
            private set;
        }
        public float BasicReady {
            get;
            private set;
        }
        public float FuryReady {
            get;
            private set;
        }
        public float ComboReady {
            get;
            private set;
        }
        public Element Element {
            get;
            set;
        }
        public Vector2 Aim {
            get;
            private set;
        } = Vector2.right;
        float invulnerable, nextCombo, animationClock;
        public float SpeedBuff { get; private set; }
        public float HasteBuff { get; private set; }
        public float MaxHealth => s.playerHealth+(Level==2?Mathf.Max(0,s.levelHealthBonus):0);
        public float FuryRemaining { get; private set; }
        float furyEffectClock;
        int comboHits;
        float attackPose;
        Vector2 moveVelocity;
        float stepClock;
        float enemyBurn,enemySlow,shockTimer;
        Vector2 shockPosition;
        public SecondaryResource Resource {get;private set;}
        float impactLock;
        public void GainImpact(float applied) { if(applied<=0||impactLock>0)return; Resource.Gain(Mathf.Min(4,applied*.16f)); impactLock=.24f; }
        public void CancelCombo(){comboHits=0;nextCombo=0;attackPose=0;}
        public void EnemyElement(Element e) {
            if(e==Element.Fire)enemyBurn=2.5f;
            if(e==Element.Ice)enemySlow=1.8f;
            if(e==Element.Lightning){shockTimer=.65f;shockPosition=transform.position;game.Pulse(shockPosition,new Color(.75f,.42f,1,.8f),1.7f);}
        }
        public AttackUpgrade Upgrade { get; private set; }
        public int XP { get; private set; }
        public int Level => Upgrade==AttackUpgrade.None?1:2;
        public int XPGoal => Mathf.Max(1, (s.firstWaveMelee+3*s.secondWaveMelee)*Mathf.Max(1,s.meleeXP)+(s.firstWaveShooters+3*s.secondWaveShooters)*Mathf.Max(1,s.shooterXP));
        public void GainXP(int amount) { if(Level==1)XP=Mathf.Min(XPGoal,XP+Mathf.Max(0,amount)); }
        public void SelectUpgrade(AttackUpgrade upgrade) {
            if(Upgrade!=AttackUpgrade.None||upgrade==AttackUpgrade.None)return;
            float previous=MaxHealth;
            Upgrade=upgrade; XP=XPGoal;
            float gained=MaxHealth-previous;
            Health=Mathf.Min(MaxHealth,Health+gained);
            game.StatusText(transform.position,"NÍVEL 2  ·  +"+gained.ToString("0")+" HP MÁX.",new Color(.76f,.59f,1));
        }
        public void RestoreAtShrine() {
            Recover(1);
            BasicReady=FuryReady=ComboReady=0;
            comboHits=0; nextCombo=0; Resource.Refill(); enemyBurn=enemySlow=shockTimer=0;
        }
        public void Leech(float damage) {
            if(FuryRemaining<=0||damage<=0||Health<=0)return;
            float before=Health;
            Health=Mathf.Min(MaxHealth,Health+damage*Mathf.Clamp01(s.furyLifesteal));
            if(Health>before)game.Feedback(transform.position,Health-before,FeedbackKind.Heal,.65f);
        }
        public void Init(DungeonGame g) {
            game=g;
            s=g.settings;
            Health=s.playerHealth; Resource=new SecondaryResource(100,65,3.5f);
            visual=DungeonVisuals.Actor(transform,WarriorArt.Frame(false,0),Color.white,1f,.42f,game.ActorRotation);
        }
        public void ResetPosition(Vector2 pos) {
            transform.position=pos;
            comboHits=0; moveVelocity=Vector2.zero;
        }
        public void Tick(float dt) {
            if(Health<=0)return;
            DungeonVisuals.Pose(visual,game.ActorRotation,.42f);
            Vector2 move=GameInput.Move;
            Resource.Tick(dt); impactLock=Mathf.Max(0,impactLock-dt);
            enemySlow=Mathf.Max(0,enemySlow-dt);
            if(enemyBurn>0){float burn=Mathf.Min(dt,enemyBurn);enemyBurn-=burn;Health=Mathf.Max(0,Health-3.5f*burn*game.EnemyDamageFactor);if(Health<=0){game.Lose();return;}}
            if(shockTimer>0){shockTimer-=dt;if(shockTimer<=0){game.Pulse(shockPosition,new Color(.8f,.5f,1,.9f),1.7f);if(Vector2.Distance(transform.position,shockPosition)<.85f)Hurt(5);}}
            float speed=s.moveSpeed*(1+(SpeedBuff>0?s.speedOrbBonus:0))*(enemySlow>0?.72f:1);
            moveVelocity=Vector2.MoveTowards(moveVelocity,move*speed,dt*(move.sqrMagnitude>.01f?45:65));
            bool moving=moveVelocity.sqrMagnitude>.04f;
            if(moving){stepClock-=dt;if(stepClock<=0){stepClock=.32f;game.Sound("step");}}else stepClock=0;
            transform.position=game.ClampPosition((Vector2)transform.position+moveVelocity*dt,.4f);
            if(Mathf.Abs(move.x)>.01f)visual.flipX=move.x<0;
            animationClock+=dt;
            attackPose=Mathf.Max(0,attackPose-dt);
            visual.sprite=attackPose>0?EnemyArt.Hero(false,0,Mathf.Clamp(Mathf.FloorToInt((.18f-attackPose)/.18f*4),0,3)):WarriorArt.Frame(moving,Mathf.FloorToInt(animationClock*(moving?9:2.5f)));
            float sway=moving?Mathf.Sin(animationClock*15)*.035f:Mathf.Sin(animationClock*3)*.018f;
            visual.transform.localScale=new Vector3(1+sway,1-sway,1);
            visual.transform.rotation=game.ActorRotation*Quaternion.Euler(0,0,attackPose>0?Mathf.Sin(attackPose/.18f*Mathf.PI)*9*(visual.flipX?-1:1):sway*75);
            float cooldownDt=dt;
            SpeedBuff=Mathf.Max(0,SpeedBuff-dt);
            HasteBuff=Mathf.Max(0,HasteBuff-dt);
            Vector2 mouse=game.WorldMouse();
            Vector2 aim=mouse-(Vector2)transform.position;
            if(aim.sqrMagnitude>.01f)Aim=aim.normalized;
            invulnerable=Mathf.Max(0,invulnerable-dt);
            visual.color=invulnerable>0 && Mathf.FloorToInt(invulnerable*20)%2==0 ? new Color(1,1,1,.4f):Color.white;
            BasicReady=Mathf.Max(0,BasicReady-dt);
            FuryReady=Mathf.Max(0,FuryReady-cooldownDt);
            FuryRemaining=Mathf.Max(0,FuryRemaining-dt);
            ComboReady=Mathf.Max(0,ComboReady-cooldownDt);
            if(GameInput.Heal && FuryReady<=0 && FuryRemaining<=0 && Resource.Spend(s.furyCost)) {
                FuryRemaining=Mathf.Max(.1f,s.furyDuration);
                FuryReady=Mathf.Max(.1f,s.furyMinimumCooldown); game.Say(transform,"RRRAAAAH!",1.2f,false,"warcryFury"); game.Sound("fury");
                game.StatusText(transform.position,"FÚRIA",new Color(1,.25f,.39f));
                game.Pulse(transform.position,new Color(1,.18f,.32f,.7f),1.9f);
            }
            if(FuryRemaining>0) {
                furyEffectClock-=dt;
                if(furyEffectClock<=0) {
                    furyEffectClock=.24f;
                    game.Pulse(transform.position,new Color(1,.18f,.32f,.40f),1.45f);
                }
            }
            if(GameInput.Combo && ComboReady<=0 && comboHits==0 && Resource.Spend(s.comboCost)) {
                ComboReady=s.comboMinimumCooldown; game.Say(transform,"HARRRGHH!",1.0f,false,"warcryCombo"); game.Sound("cast");
                game.BeginSpecialCombo();
                comboHits=3;
                nextCombo=0;
            }
            if(comboHits>0) {
                nextCombo-=dt;
                if(nextCombo<=0) {
                    attackPose=.18f;visual.flipX=Aim.x<0;
                    game.Strike(this,true);
                    comboHits--;
                    nextCombo=s.comboInterval;
                }
            }
            else if(GameInput.Basic && BasicReady<=0) {
                BasicReady=game.BasicCadence;
                attackPose=.18f;visual.flipX=Aim.x<0;
                game.Strike(this,false);
            }
        }
        public void Recover(float fraction) {
            float before=Health;
            Health=Mathf.Min(MaxHealth,Health+MaxHealth*Mathf.Max(0,fraction));
            if(Health>before)game.Feedback(transform.position,Health-before,FeedbackKind.Heal,.65f);
        }
        public bool CanCollect(OrbKind kind) => kind!=OrbKind.Health || Health<MaxHealth-.001f;
        public void Collect(OrbKind kind) {
            switch(kind) {
                case OrbKind.Health: Recover(s.healthOrbFraction); break;
                case OrbKind.Speed: SpeedBuff=Mathf.Max(SpeedBuff,s.speedOrbDuration); game.StatusText(transform.position,"VELOCIDADE",OrbDrop.Tint(kind)); break;
                case OrbKind.Haste: break;
            }
            game.Sound("pickup");
            game.Pulse(transform.position,OrbDrop.Tint(kind)*new Color(1,1,1,.45f),1.3f);
        }
        public void Hurt(float amount) {
            if(invulnerable>0 || Health<=0)return;
            float applied=Mathf.Min(Health,Mathf.Max(0,amount*game.EnemyDamageFactor));
            Health-=applied; if(applied>0){Resource.Gain(Mathf.Min(4,applied*.12f));game.Sound("hurt");}
            if(applied>0)game.Feedback(transform.position,applied,FeedbackKind.PlayerDamage,.7f);
            invulnerable=s.invulnerability;
            if(Health<=0)game.Lose();
        }
    }
}
