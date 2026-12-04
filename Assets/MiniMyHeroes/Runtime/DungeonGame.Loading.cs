using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        System.Collections.IEnumerator PrewarmElementalArt() {
            yield return null;
            // All main-thread texture generation runs behind the menu/loading gate, never during combat.
            int warmed=0;
            const int total=16*4+16+14*2+13+14;
            for(int i=0;i<4;i++){
                EnemyArt.Hero(false,i);artWarmProgress=++warmed/(float)total;yield return null;
            }
            for(int i=0;i<8;i++){
                EnemyArt.Hero(true,i);artWarmProgress=++warmed/(float)total;yield return null;
            }
            for(int i=0;i<4;i++){
                EnemyArt.Hero(false,0,i);artWarmProgress=++warmed/(float)total;yield return null;
            }
            foreach(var kind in new[]{EnemyKind.Melee,EnemyKind.Shooter}){
                for(int i=0;i<4;i++){EnemyArt.Frame(kind,false,i);artWarmProgress=++warmed/(float)total;yield return null;}
                for(int i=0;i<8;i++){EnemyArt.Frame(kind,true,i);artWarmProgress=++warmed/(float)total;yield return null;}
                for(int i=0;i<2;i++){EnemyArt.Attack(kind,i);artWarmProgress=++warmed/(float)total;yield return null;}
            }
            for(int i=0;i<=3;i++){
                var e=(Element)i;
                for(int k=0;k<4;k++)ElementalVfx.ParticleArt(e,k);
                ElementalVfx.EnergyArt(e);
                yield return null;
                var job=EnemyArt.PrewarmGuardian(e);
                while(job.MoveNext()){artWarmProgress=++warmed/(float)total;yield return null;}
            }
            var spells=BossSpellArt.Prewarm();while(spells.MoveNext()){artWarmProgress=++warmed/(float)total;yield return null;}
            var upgrades=UpgradeArt.Prewarm();while(upgrades.MoveNext()){artWarmProgress=++warmed/(float)total;yield return null;}
            artWarmProgress=1;elementalArtReady=true;
        }
        void BeginCrystalPreparation() {
            choiceModel=new GameObject("Prepared elemental previews");
            choiceModel.transform.SetParent(arena,false);
            StartCoroutine(PrepareCrystalPreviews(choiceModel));
        }
        System.Collections.IEnumerator PrepareCrystalPreviews(GameObject owner) {
            yield return null;
            while(owner!=null&&owner==choiceModel&&(Current==State.Menu||Current==State.Loading)&&previews.Count<3){
                AddCrystalPreview(false);
                yield return null;
            }
        }
        void AddCrystalPreview(bool visible) {
            var crystal=ElementalCrystal.Spawn(choiceModel.transform,(Element)(previews.Count+1),1.55f);
            crystal.gameObject.SetActive(visible);
            previews.Add(crystal);
        }
        void ShowArtifact() {
            if(choiceModel==null)BeginCrystalPreparation();
            while(previews.Count<3)AddCrystalPreview(false);
            PlacePreviews();
            foreach(var crystal in previews)if(crystal!=null)crystal.gameObject.SetActive(true);
        }
        void PlacePreviews() {
            if(cam==null)return;
            float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
            for(int i=0;i<previews.Count;i++) {
                if(previews[i]==null)continue;
                Vector2 gui=new Vector2(250+i*230,197);
                Vector2 pixel=new Vector2((Screen.width-960*scale)*.5f+gui.x*scale,
                    Screen.height-(Screen.height-540*scale)*.5f-gui.y*scale);
                Ray ray=cam.ScreenPointToRay(pixel);
                if(new Plane(Vector3.forward,new Vector3(0,0,-1.6f)).Raycast(ray,out float distance))
                    previews[i].SetPose(ray.GetPoint(distance),cam.transform.rotation,Time.time*55+i*45,145);
            }
        }

    }
}
