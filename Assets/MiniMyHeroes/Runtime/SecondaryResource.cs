using UnityEngine;
namespace MiniMyHeroes {
    // Pure state: future class definitions can supply their own cap, regeneration and gain policy.
    public sealed class SecondaryResource {
        public float Current {get;private set;}
        public float Max {get;}
        public float Regen {get;}
        public SecondaryResource(float max,float initial,float regen){Max=Mathf.Max(1,max);Current=Mathf.Clamp(initial,0,Max);Regen=Mathf.Max(0,regen);}
        public bool CanSpend(float cost)=>Current>=Mathf.Max(0,cost);
        public bool Spend(float cost){if(!CanSpend(cost))return false;Current-=Mathf.Max(0,cost);return true;}
        public void Gain(float value){Current=Mathf.Clamp(Current+Mathf.Max(0,value),0,Max);}
        public void Tick(float dt)=>Gain(Regen*Mathf.Max(0,dt));
        public void Refill()=>Current=Max;
    }
}
