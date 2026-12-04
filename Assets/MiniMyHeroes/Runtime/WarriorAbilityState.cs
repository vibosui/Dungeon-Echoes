using UnityEngine;
namespace MiniMyHeroes {
    // Pure gameplay state; input, rendering, audio and hit resolution belong to the caller.
    public sealed class WarriorAbilityState {
        public float BasicReady{get;private set;}
        public float FuryReady{get;private set;}
        public float FuryRemaining{get;private set;}
        public float ComboReady{get;private set;}
        int comboHits;
        float nextCombo;
        public bool HasCombo=>comboHits>0;
        public void Tick(float dt){
            dt=Mathf.Max(0,dt);
            BasicReady=Mathf.Max(0,BasicReady-dt);
            FuryReady=Mathf.Max(0,FuryReady-dt);
            FuryRemaining=Mathf.Max(0,FuryRemaining-dt);
            ComboReady=Mathf.Max(0,ComboReady-dt);
        }
        public bool TryFury(SecondaryResource resource,float cost,float duration,float cooldown){
            if(FuryReady>0||FuryRemaining>0||!resource.Spend(cost))return false;
            FuryRemaining=Mathf.Max(.1f,duration);FuryReady=Mathf.Max(.1f,cooldown);return true;
        }
        public bool TryCombo(SecondaryResource resource,float cost,float cooldown){
            if(ComboReady>0||HasCombo||!resource.Spend(cost))return false;
            ComboReady=cooldown;comboHits=3;nextCombo=0;return true;
        }
        public bool TryComboHit(float dt,float interval){
            if(!HasCombo)return false;
            nextCombo-=Mathf.Max(0,dt);
            if(nextCombo>0)return false;
            comboHits--;nextCombo=interval;return true;
        }
        public bool TryBasic(float cadence){
            if(HasCombo||BasicReady>0)return false;
            BasicReady=cadence;return true;
        }
        public void CancelCombo(){comboHits=0;nextCombo=0;}
        // Preserve the existing active Fury duration when visiting the shrine.
        public void ResetCooldowns(){BasicReady=FuryReady=ComboReady=0;CancelCombo();}
    }
}
