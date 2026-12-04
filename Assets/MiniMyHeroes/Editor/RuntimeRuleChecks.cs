using System;
using UnityEditor;
using UnityEngine;
namespace MiniMyHeroes.Editor {
    // No NUnit/package dependencies: available from the editor even outside Play mode.
    public static class RuntimeRuleChecks {
        [MenuItem("Tools/Dungeon Echoes/Validate v0.8 Rules")]
        public static void Run(){
            int n=0;
            void Check(bool ok,string label){if(!ok)throw new InvalidOperationException("Dungeon Echoes rule failed: "+label);n++;}
            void Near(float a,float b,string label)=>Check(Mathf.Abs(a-b)<.001f,label+" ("+a+" != "+b+")");
            var phase=new BossPhaseController();
            Near(phase.Limit(100,100,90),50,"First threshold clamps overkill");
            Check(phase.Pending,"First threshold pending");Near(phase.Limit(50,100,100),0,"Pending rejects damage");
            phase.Advance(Element.Fire);Check(phase.Stage==1&&phase.Stolen==Element.Fire,"Elemental stage");
            Check(phase.TryConsumeAwakeningHeal(),"One-time heal available");Check(!phase.TryConsumeAwakeningHeal(),"Heal cannot repeat");
            Near(CombatRules.RecoverFraction(50,100,.25f),75,"Awakening heals 25% maximum");
            Near(phase.Limit(75,100,90),50,"Elemental stage requires another 50% maximum HP");
            phase.Advance(Element.Fire);Check(phase.Stage==2&&phase.Stolen==Element.None,"Reclaim clears stolen element");
            Check(!phase.TryConsumeAwakeningHeal(),"No heal on reclaim");Near(phase.Limit(25,100,25),25,"Final phase can die");
            phase.Reset();Check(phase.Stage==0&&!phase.Pending&&phase.Stolen==Element.None,"Restart clears phase");
            var director=new BossAttackDirector();
            for(int i=0;i<6;i++)Check(director.Next(false)==i,"Normal attack "+i);
            Check(director.Next(true)==-1,"First elemental attack is signature");
            for(int i=0;i<3;i++)Check(director.Next(true)==i,"Normal pattern between signatures "+i);
            Check(director.Next(true)==-1,"Signature repeats every three normal attacks");
            Check(director.Next(false)==3,"Normal sequence resumes after reclaim");
            var resource=new SecondaryResource(100,65,3.5f);var ability=new WarriorAbilityState();
            Check(ability.TryFury(resource,35,6,2),"Fury spends resource");Near(resource.Current,30,"Fury cost");
            Check(!ability.TryFury(resource,35,6,2),"Fury cannot stack");Check(!ability.TryCombo(resource,45,1.5f),"Insufficient resource blocks combo");
            resource.Refill();Check(ability.TryCombo(resource,45,1.5f),"Combo activation");Near(resource.Current,55,"Combo cost");
            Check(ability.TryComboHit(.01f,.22f),"First combo hit");
            Check(!ability.TryComboHit(.10f,.22f),"Wait between hits");
            Check(ability.TryComboHit(.13f,.22f),"Second combo hit");
            Check(ability.TryComboHit(.23f,.22f)&&!ability.HasCombo,"Third combo hit ends sequence");
            Check(!ability.TryComboHit(1,.22f),"No fourth hit");
            Check(ability.TryBasic(.42f),"Basic available");Check(!ability.TryBasic(.42f),"Basic cooldown");
            ability.Tick(.42f);Check(ability.TryBasic(.42f),"Basic cooldown elapsed");
            ability.ResetCooldowns();Near(ability.ComboReady,0,"Shrine resets combo");Check(ability.FuryRemaining>0,"Shrine preserves active fury");
            resource.Refill();resource.Gain(100);Near(resource.Current,100,"Resource capped");
            Near(CombatRules.StrikeDamage(18,12,.03f,650,true,1),31.5f,"Combo damage formula");
            Near(CombatRules.StrikeDamage(18,12,.03f,650,false,1.2f),21.6f,"Basic damage formula");
            Near(CombatRules.ClampDamage(10,50),10,"Damage clamps to remaining HP");
            Near(CombatRules.SegmentDistance(Vector2.zero,new Vector2(4,0),new Vector2(2,1)),1,"Swept collision");
            Check(CombatRules.InArc(Vector2.right,Vector2.right,2,120),"Arc front");
            Check(!CombatRules.InArc(Vector2.left,Vector2.right,2,120),"Arc rear");
            Debug.Log("Dungeon Echoes v0.8: "+n+" rule checks passed.");
        }
    }
}
