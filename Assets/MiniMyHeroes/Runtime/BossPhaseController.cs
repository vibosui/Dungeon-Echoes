using UnityEngine;
namespace MiniMyHeroes {
    // Thresholds cannot be skipped by overkill, chains, or damage-over-time.
    public sealed class BossPhaseController {
        public int Stage {get;private set;}
        public bool Pending {get;private set;}
        public Element Stolen {get;private set;}
        bool awakeningHealPending;
        public bool TryConsumeAwakeningHeal(){if(Stage!=1||!awakeningHealPending)return false;awakeningHealPending=false;return true;}
        public float Limit(float hp,float max,float damage) {
            if(Pending)return 0;
            if(Stage>=2)return damage;
            float threshold=max*(Stage==0?.5f:.25f);
            float allowed=Mathf.Max(0,hp-threshold);
            if(damage>=allowed){Pending=true;return allowed;}
            return damage;
        }
        public void Advance(Element e){if(!Pending)return;Stage++;Pending=false;Stolen=Stage==1?e:Element.None;awakeningHealPending=Stage==1;}
        public void Reset(){Stage=0;Pending=false;Stolen=Element.None;awakeningHealPending=false;}
    }
}
