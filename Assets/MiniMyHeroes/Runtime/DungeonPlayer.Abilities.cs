using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonPlayer {
        void TickAbilities(float dt,float cooldownDt){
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

    }
}
