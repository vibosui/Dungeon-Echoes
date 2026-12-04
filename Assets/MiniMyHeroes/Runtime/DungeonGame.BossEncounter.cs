using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        void StartCinematic(State state,float duration) {
            cinematicLine=state==State.BossIntro?Pick(IntroLines,ref lastIntro):state==State.Awakening?Pick(TheftLines,ref lastTheft):ReclaimLines[Mathf.Clamp(lastTheft,0,ReclaimLines.Length-1)];
            Current=state;cinematicDuration=duration;BossIntroRemaining=duration;voiceAt=0;spoken=0;cinematicBurst=0;transformed=false; speechTime=0;
            ClearCombatEffects();Player.CancelCombo();if(boss!=null)boss.CancelPattern();
            Sound(state==State.BossIntro?"charge":"crystal");
        }
        bool CheckBossTransition() {
            if(!phase.Pending||boss==null||Current!=State.Combat)return false;
            if(phase.Stage==0)selectedElement=Player.Element;
            phase.Advance(selectedElement);
            Player.Element=Element.None;
            StartCinematic(phase.Stage==1?State.Awakening:State.Reclaim,phase.Stage==1?4.4f:2.8f);
            if(companion!=null){
                companion.BeginTransfer(effects,settings.crystalSize*1.35f);
                transferCrystal=companion.Crystal;
            }else if(selectedElement!=Element.None)transferCrystal=ElementalCrystal.Spawn(effects,selectedElement,settings.crystalSize*1.35f);
            if(phase.Stage==1&&selectedElement!=Element.None)awakeningVfx=AwakeningVfx.Create(effects,boss.transform,selectedElement);
            return true;
        }
        string CinematicLine=>cinematicLine;
        void TickCinematic(float dt) {
            BossIntroRemaining=Mathf.Max(0,BossIntroRemaining-dt);
            float elapsed=CinematicDuration-BossIntroRemaining;
            string line=CinematicLine;
            int count=Mathf.Clamp(Mathf.FloorToInt((elapsed-.35f)*19),0,line.Length);
            if(count>spoken){spoken=count;if(elapsed>=voiceAt){voiceAt=elapsed+.065f;Sound(Current==State.Reclaim?"voice":"voiceLow");}}
            if(boss!=null)boss.CinematicPose(elapsed,Current==State.Awakening&&transformed,Current==State.BossIntro&&elapsed>3.2f);
            if(transferCrystal!=null&&boss!=null){
                float travel=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/(Current==State.Awakening?1.45f:1.0f)));
                Vector3 start=Current==State.Awakening?Player.transform.position:boss.transform.position;
                Vector3 finish=Current==State.Awakening?boss.transform.position:Player.transform.position;
                Vector3 pos=Vector3.Lerp(start,finish,travel)+Vector3.back*(.9f+Mathf.Sin(travel*Mathf.PI)*1.25f);
                transferCrystal.SetPose(pos,ActorRotation,elapsed*220,150);
            }
            if(awakeningVfx!=null)awakeningVfx.Animate(elapsed);
            if(Current==State.Awakening&&elapsed>1.45f) {
                if(!transformed){
                    transformed=true;
                    if(boss!=null&&phase.TryConsumeAwakeningHeal())boss.RestoreForAwakening(settings.bossAwakeningHeal);
                    if(boss!=null&&StolenElement!=Element.None){
                        if(companion!=null)companion.FinishTransfer(boss.transform);
                        else companion=ElementalCompanion.Attach(boss.transform,StolenElement,settings,transferCrystal);
                        transferCrystal=null;
                    }
                    Sound("awaken");
                }
                cinematicBurst-=dt;
                if(cinematicBurst<=0&&boss!=null&&elapsed<3.65f) {
                    cinematicBurst=.42f;
                    Vector2 at=boss.transform.position;
                    ElementalVfx.Impact(effects,at,StolenElement,true);
                    DungeonVisuals.Burst(effects,at,ElementalVfx.Tint(StolenElement),3.1f,.38f,true);
                }
            }
            if(Current==State.Reclaim&&!transformed&&elapsed>1.0f){
                transformed=true;Player.Element=selectedElement;
                if(selectedElement!=Element.None){
                    if(companion!=null)companion.FinishTransfer(Player.transform);
                    else companion=ElementalCompanion.Attach(Player.transform,selectedElement,settings,transferCrystal);
                    transferCrystal=null;
                }
                ElementalVfx.Impact(effects,Player.transform.position,selectedElement,true);Sound("awaken");
            }
            if(BossIntroRemaining<=0){if(awakeningVfx!=null){Destroy(awakeningVfx.gameObject);awakeningVfx=null;}if(transferCrystal!=null){if(companion!=null)companion.FinishTransfer(Current==State.Awakening&&boss!=null?boss.transform:Player.transform);else Destroy(transferCrystal.gameObject);transferCrystal=null;}Current=State.Combat;Sound("door");}
        }

    }
}
