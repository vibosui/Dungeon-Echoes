using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonPlayer {
        void TickAbilities(float dt){
            abilities.Tick(dt);
            if(GameInput.Heal&&abilities.TryFury(Resource,s.furyCost,s.furyDuration,s.furyMinimumCooldown)){
                game.Say(transform,"RRRAAAAH!",1.2f,false,"warcryFury"); game.Sound("fury");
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
            if(GameInput.Combo&&abilities.TryCombo(Resource,s.comboCost,s.comboMinimumCooldown)){
                game.Say(transform,"HARRRGHH!",1.0f,false,"warcryCombo"); game.Sound("cast");
                game.BeginSpecialCombo();
            }
            if(abilities.HasCombo){
                if(abilities.TryComboHit(dt,s.comboInterval)){
                    attackPose=.18f;visual.flipX=Aim.x<0;
                    game.Strike(this,true);
                }
            }
            else if(GameInput.Basic&&abilities.TryBasic(game.BasicCadence)){
                attackPose=.18f;visual.flipX=Aim.x<0;
                game.Strike(this,false);
            }
        }

    }
}
