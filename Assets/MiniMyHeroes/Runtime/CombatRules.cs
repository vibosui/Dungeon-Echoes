using UnityEngine;
namespace MiniMyHeroes {
    // Shared, deterministic combat calculations. No Unity objects or presentation dependencies.
    public static class CombatRules {
        public static float RecoverFraction(float health,float max,float fraction)=>Mathf.Min(max,health+max*Mathf.Clamp01(fraction));
        public static float ClampDamage(float health,float amount)=>Mathf.Min(Mathf.Max(0,health),Mathf.Max(0,amount));
        public static float StrikeDamage(float basic,float comboFlat,float comboFraction,float targetMax,bool combo,float multiplier)=>(combo?comboFlat+comboFraction*targetMax:basic)*multiplier;
        public static bool InArc(Vector2 delta,Vector2 direction,float range,float angle)=>delta.magnitude<=range&&(delta.sqrMagnitude<.02f||Vector2.Angle(direction,delta)<=angle*.5f);
        public static float SegmentDistance(Vector2 from,Vector2 to,Vector2 target){
            Vector2 segment=to-from;
            float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-from,segment)/segment.sqrMagnitude):0;
            return Vector2.Distance(from+segment*t,target);
        }
    }
}
