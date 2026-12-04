using UnityEngine;
using System.Collections.Generic;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        void PositionCamera() {
            cam.transform.position=(Vector3)cameraFocus-cam.transform.forward*14f;
        }
        void LateUpdate() {
            if(Player==null||cam==null)return;
            Vector2 target=Center;
            if(exitOpen) {
                float distance=Vector2.Distance(Center,DungeonLayout.Center(Room+1));
                float progress=Mathf.Clamp(DungeonLayout.Progress(Room,Player.transform.position),0,distance);
                target=Center+ExitDirection*progress;
            }
            if(IsCinematic&&boss!=null)target=Vector2.Lerp(Center,(Vector2)(Current==State.Reclaim?Player.transform.position:boss.transform.position)+Vector2.up*.45f,IntroWeight);
            if(Current==State.ShrineBlessing)target=Vector2.Lerp(target,DungeonLayout.ShrinePosition+Vector2.up*.55f,ShrineWeight);
            cameraFocus=Vector2.SmoothDamp(cameraFocus,target,ref cameraVelocity,.18f,32f,Time.deltaTime);
            PositionCamera();
            if(Current==State.Combat){float k=Mathf.Clamp01((impactUntil-Time.unscaledTime)/.075f);k*=k;float t=Time.unscaledTime*68;cam.transform.position+=cam.transform.right*(Mathf.Sin(t)*impactStrength*k)+cam.transform.up*(Mathf.Cos(t*1.21f)*impactStrength*k*.55f);}
            if(Current==State.Choice)PlacePreviews();
        }

    }
}
