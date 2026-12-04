using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonEnemy {
        void BossAttack(Vector2 p,Vector2 dir) {
            float aim=Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg;
            int pattern=attackDirector.Next(game.StolenElement!=Element.None);
            if(pattern<0){elementalAttack=BossElementalAttack.Create(game,transform,game.StolenElement,settings);return;}
            int rotation=attackDirector.NormalCount;
            switch(pattern) {
                case 0: for(int i=0;i<18;i++)Shot(p,i*20+rotation*9, .85f);
                break;
                case 1:for(int i=-2;i<=2;i++)Shot(p,aim+i*13,1.3f);
                break;
                case 2:for(int i=0;i<10;i++) {
                    Shot(p,i*36+rotation*11,1.1f);
                    Shot(p,i*36+18+rotation*11,.65f);
                }break;
                case 3:BeginLeap();break;
                case 4:BeginSpecial(1,dir);break;
                default:BeginSpecial(2,dir);break;
            }
        }
        void BeginLeap() {
            game.Sound("jump");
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
            visual.sprite=EnemyArt.Guardian(false,0,0,game.StolenElement);
            DungeonVisuals.Pose(visual,game.ActorRotation,.87f+Mathf.Sin(flight*Mathf.PI)*2.4f);
            if(leapTime>0)return;
            airborne=false;transform.position=leapTarget;
            if(warning!=null){Destroy(warning);warning=null;}
            game.Pulse(leapTarget,new Color(1,.24f,.38f,.95f),s.bossLeapRadius*2);
            game.Pulse(leapTarget,new Color(1,.72f,.36f,.85f),s.bossLeapRadius*1.2f);
            if(Vector2.Distance(game.Player.transform.position,leapTarget)<=s.bossLeapRadius+.28f)game.BossHit(s.bossLeapDamage);
            game.BossImpact(leapTarget,s.bossLeapRadius);
            attackTimer=Mathf.Max(.45f,s.bossInterval*.85f*game.EnemyIntervalFactor);contactTimer=.55f;
        }
        void BeginSpecial(int type,Vector2 dir) {
            specialAttack=type; specialFrom=transform.position;
            specialTarget=type==1?game.ClampPosition(specialFrom+dir*6.7f,Radius):specialFrom;
            specialTotal=type==1?1.10f:1.18f;specialTime=specialTotal;dashHit=false;
            warning=new GameObject("Guardian attack telegraph");warning.transform.SetParent(transform.parent,false);
            if(type==1) {
                Vector2 d=specialTarget-specialFrom;
                var go=PrototypeArt.Shape("Dash lane",warning.transform,(specialFrom+specialTarget)*.5f,new Vector2(d.magnitude,1.6f),PrototypeArt.Square,new Color(1,.15f,.22f,.32f),42);
                go.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);
            }else {
                PrototypeArt.Shape("Slam circle",warning.transform,specialFrom,Vector2.one*6.2f,EnemyArt.Disc,new Color(1,.13f,.20f,.22f),40);
                PrototypeArt.Shape("Slam edge",warning.transform,specialFrom,Vector2.one*6.2f,EnemyArt.Outline,new Color(1,.32f,.25f,.9f),41);
            }
            game.Sound("charge");
            game.BossTaunt(type);
        }
        void TickSpecial(float dt) {
            specialTime=Mathf.Max(0,specialTime-dt);
            float t=1-specialTime/specialTotal;
            visual.sprite=EnemyArt.Guardian(false,0,t<.60f?0:2,game.StolenElement);
            if(specialAttack==1&&t>.60f) {
                Vector2 prev=transform.position;
                Vector2 next=Vector2.Lerp(specialFrom,specialTarget,Mathf.InverseLerp(.60f,1,t));
                transform.position=next;
                Vector2 seg=next-prev,target=game.Player.transform.position;
                float u=Mathf.Clamp01(Vector2.Dot(target-prev,seg)/Mathf.Max(.0001f,seg.sqrMagnitude));
                if(!dashHit&&Vector2.Distance(prev+seg*u,target)<1.10f){dashHit=true;game.BossHit(20);}
                trailAt-=dt;if(trailAt<=0){trailAt=.09f;game.BossTrail(next,seg.normalized);}
            }
            if(specialTime>0)return;
            if(specialAttack==2) {
                if(Vector2.Distance(game.Player.transform.position,specialFrom)<3.1f)game.BossHit(26);
                game.BossImpact(specialFrom,3.1f);
                for(int i=0;i<12;i++)Shot(specialFrom,i*30+15,1.25f);
            } else game.BossImpact(specialTarget,1.2f);
            if(warning!=null){Destroy(warning);warning=null;}
            specialAttack=0;contactTimer=.6f;attackTimer=.65f*game.EnemyIntervalFactor;
        }
        void CancelElementalAttack(){if(elementalAttack!=null){elementalAttack.Cancel();elementalAttack=null;}}
        void OnDestroy(){CancelElementalAttack();if(warning!=null)Destroy(warning);}
        void Shot(Vector2 p,float angle,float speed) {
            float a=angle*Mathf.Deg2Rad;
            game.Fire(p,new Vector2(Mathf.Cos(a),Mathf.Sin(a)),s.projectileSpeed*speed,s.bossProjectileDamage,true);
        }

    }
}
