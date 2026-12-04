using UnityEngine;
namespace MiniMyHeroes {
    // Shared, deterministic combat calculations. No Unity objects or presentation dependencies.
    public static class CombatRules {
        public static float RecoverFraction(float health,float max,float fraction)=>Mathf.Min(max,health+max*Mathf.Clamp01(fraction));
        public static float ClampDamage(float health,float amount)=>Mathf.Min(Mathf.Max(0,health),Mathf.Max(0,amount));
        public static float StrikeDamage(float basic,float comboFlat,float comboFraction,float targetMax,bool combo,float multiplier)=>(combo?comboFlat+comboFraction*targetMax:basic)*multiplier;
        public static bool InArc(Vector2 delta,Vector2 direction,float range,float angle)=>delta.magnitude<=range&&(delta.sqrMagnitude<.02f||Vector2.Angle(direction,delta)<=angle*.5f);
        // Planar solid obstacle. Remove only the inward component of the remaining movement.
        public static Vector2 AvoidCircle(Vector2 from,Vector2 to,Vector2 center,float radius){
            Vector2 delta=to-center,start=from-center,step=to-from;
            float r=Mathf.Max(.001f,radius);
            if(delta.sqrMagnitude<r*r){
                Vector2 dir=delta.sqrMagnitude>.000001f?delta.normalized:start.sqrMagnitude>.000001f?start.normalized:Vector2.up;
                if(start.sqrMagnitude>=r*r&&Vector2.Dot(dir,start)<0)dir=start.normalized;
                return center+dir*r;
            }
            if(start.sqrMagnitude>=r*r&&step.sqrMagnitude>.000001f){
                float a=step.sqrMagnitude,b=2*Vector2.Dot(start,step),c=start.sqrMagnitude-r*r;
                float disc=b*b-4*a*c;
                if(disc>0&&b<0){
                    float t=(-b-Mathf.Sqrt(disc))/(2*a);
                    if(t>=0&&t<1){
                        Vector2 hit=start+step*t,n=hit.normalized,remain=step*(1-t);
                        Vector2 slide=remain-n*Mathf.Min(0,Vector2.Dot(remain,n));
                        return center+n*r+slide;
                    }
                }
            }
            return to;
        }
        public static float SegmentDistance(Vector2 from,Vector2 to,Vector2 target){
            Vector2 segment=to-from;
            float t=segment.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-from,segment)/segment.sqrMagnitude):0;
            return Vector2.Distance(from+segment*t,target);
        }
    }
}
