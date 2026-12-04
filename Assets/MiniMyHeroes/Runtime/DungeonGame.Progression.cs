using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        void Advance() {
            ClearCombatEffects();
            if(Room==RoomCount) { Current=State.Won; ScheduleVictoryCredits(); Sound("victory"); return; }
            if(Room==2) {
                Current=State.Choice;
                ShowArtifact();
                return;
            }
            if(Room==4) {
                Current=State.UpgradeChoice;
                return;
            }
            OpenExit();
        }
        void ClearCombatEffects() {
            ClearBullets();
            foreach(var shot in energyShots)if(shot!=null)Destroy(shot.gameObject);
            energyShots.Clear(); strikes.Clear();
        }
        void OpenExit() {
            if(Room>=RoomCount)return;
            Current=State.Combat;
            exitOpen=true;
            breakRemaining=-1;
            layout.SetPassage(Room,true); Sound("door");
        }
        void EnterNextRoom() {
            if(!exitOpen||Room>=RoomCount)return;
            int previous=Room, next=previous+1;
            ClearCombatEffects();
            ClearDrops();
            feedback.Clear();
            layout.SetPassage(previous,false);
            exitOpen=false;
            breakRemaining=-1;
            Phase=next<=2?1:2;
            Wave=next<=2?next:next-2;
            Vector2 arrival=Player.transform.position;
            // Preserve health, cooldowns, experience, buffs and both choices.
            Player.ResetPosition(ClampPosition(arrival,.4f));
            TransitionRemaining=1.4f;
            Current=State.Combat;
            basicStage=0; specialStage=0; lastBasic=-100f;
            if(next==RoomCount) {
                Spawn(EnemyKind.Boss,Center+new Vector2(2.5f,2.2f));
                StartCinematic(State.BossIntro,5.2f);TransitionRemaining=0;
            }
            else SpawnWave(settings.secondWaveMelee,settings.secondWaveShooters);
        }
        void ChooseUpgrade(AttackUpgrade upgrade) {
            if(Current!=State.UpgradeChoice || upgrade==AttackUpgrade.None)return;
            Player.SelectUpgrade(upgrade); Sound("level");
            OpenExit();
        }
        void Choose(Element e) {
            if(Current!=State.Choice)return;
            int index=(int)e-1;
            if(index<0||index>=3)return;
            Player.Element=e; Sound("crystal");
            ElementalCrystal chosen=index<previews.Count?previews[index]:null;
            if(companion!=null)Destroy(companion.gameObject);
            companion=ElementalCompanion.Attach(Player.transform,e,settings,chosen);
            if(choiceModel!=null){choiceModel.SetActive(false);Destroy(choiceModel);choiceModel=null;}
            previews.Clear();
            ElementalVfx.Impact(effects,Player.transform.position,e,true);
            OpenExit();
        }

    }
}
