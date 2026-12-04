using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame {
        readonly BossPhaseController phase=new BossPhaseController();
        EchoAudio audio;
        Element selectedElement;
        float cinematicDuration,voiceAt,cinematicBurst,runTime,totalDamage;
        int kills,spoken;
        bool transformed;
        float impactUntil,impactStrength,nextImpactShake;
        public void PunchFeedback(bool heavy){
            float now=Time.unscaledTime;
            // Do not extend an active shake on repeated hits. Audio remains independent.
            if(now>=impactUntil&&now>=nextImpactShake){impactUntil=now+.075f;impactStrength=heavy?.035f:.012f;nextImpactShake=now+.18f;}
            if(audio!=null)audio.HitWeight(heavy);
        }
        string cinematicLine="";
        int lastIntro=-1,lastTheft=-1,lastTaunt=-1;
        float nextTaunt;
        static readonly string[] IntroLines={"Seu fim ecoará nestas pedras.","O santuário será seu túmulo.","Outro mortal diante do abismo.","Até sua coragem será esquecida."};
        static readonly string[] TheftLines={"Você acha que é digno?","Esse poder nunca lhe pertenceu.","Observe a verdadeira força do cristal!"};
        // Each reply corresponds to the provocation chosen at the 50% threshold.
        static readonly string[] ReclaimLines={"Minha força fala por mim.","Então venha tomá-lo de novo!","Agora conheça a minha força!"};
        static readonly string[] Taunts={"Defenda-se!","Ajoelhe-se!","Não pode fugir para sempre.","Conheça a ruína!","Ainda resiste?"};
        static string Pick(string[] bank,ref int last){int k=Random.Range(0,bank.Length-(last>=0?1:0));if(k>=last&&last>=0)k++;last=k;return bank[k];}
        public void BossTaunt(int type){if(boss==null||Time.time<nextTaunt)return;nextTaunt=Time.time+6;Say(boss.transform,Pick(Taunts,ref lastTaunt),1.5f,true);}
        ElementalCrystal transferCrystal;
        AwakeningVfx awakeningVfx;
        Transform speaker;
        string speech="";
        float speechTime;
        public Element StolenElement=>phase.Stolen;
        public bool PhasePending=>phase.Pending;
        public bool IsCinematic=>Current==State.BossIntro||Current==State.Awakening||Current==State.Reclaim;
        float CinematicDuration=>Mathf.Max(.5f,cinematicDuration);
        public float LimitBossDamage(float hp,float max,float damage)=>phase.Limit(hp,max,damage);
        public void Sound(string name){if(audio!=null)audio.Play(name);}
        void ResetPresentation(){phase.Reset();impactUntil=impactStrength=nextImpactShake=0;nextTaunt=0;selectedElement=Element.None;runTime=totalDamage=0;kills=0;speechTime=0;speaker=null;transformed=false;transferCrystal=null;awakeningVfx=null;if(audio!=null)audio.ResetRun();}
        public void Say(Transform who,string text,float duration,bool low,string voiceKey=null){speaker=who;speech=text;speechTime=duration;if(audio!=null)audio.Play(voiceKey??(low?"voiceLow":"warcry"));}
        void TickPresentation(float dt) {
            speechTime=Mathf.Max(0,speechTime-dt);
            if(audio!=null)audio.Mix(Current==State.Menu,Room==RoomCount&&Current==State.Combat,IsCinematic,Current==State.Won||Current==State.Lost,dt);
        }
        void StartCinematic(State state,float duration) {
            cinematicLine=state==State.BossIntro?Pick(IntroLines,ref lastIntro):state==State.Awakening?Pick(TheftLines,ref lastTheft):ReclaimLines[Mathf.Clamp(lastTheft,0,ReclaimLines.Length-1)];
            Current=state;cinematicDuration=duration;BossIntroRemaining=duration;voiceAt=0;spoken=0;cinematicBurst=0;transformed=false; speechTime=0;
            ClearCombatEffects();Player.CancelCombo();if(boss!=null)boss.CancelPattern();
            Sound(state==State.BossIntro?"charge":"crystal");
        }
        bool CheckBossTransition() {
            if(!phase.Pending||boss==null||Current!=State.Combat)return false;
            if(phase.Stage==0)selectedElement=Player.Element;
            phase.Advance(selectedElement);
            Player.Element=Element.None;
            StartCinematic(phase.Stage==1?State.Awakening:State.Reclaim,phase.Stage==1?4.4f:2.8f);
            if(companion!=null){
                companion.BeginTransfer(effects,settings.crystalSize*1.35f);
                transferCrystal=companion.Crystal;
            }else if(selectedElement!=Element.None)transferCrystal=ElementalCrystal.Spawn(effects,selectedElement,settings.crystalSize*1.35f);
            if(phase.Stage==1&&selectedElement!=Element.None)awakeningVfx=AwakeningVfx.Create(effects,boss.transform,selectedElement);
            return true;
        }
        string CinematicLine=>cinematicLine;
        void TickCinematic(float dt) {
            BossIntroRemaining=Mathf.Max(0,BossIntroRemaining-dt);
            float elapsed=CinematicDuration-BossIntroRemaining;
            string line=CinematicLine;
            int count=Mathf.Clamp(Mathf.FloorToInt((elapsed-.35f)*19),0,line.Length);
            if(count>spoken){spoken=count;if(elapsed>=voiceAt){voiceAt=elapsed+.065f;Sound(Current==State.Reclaim?"voice":"voiceLow");}}
            if(boss!=null)boss.CinematicPose(elapsed,Current==State.Awakening&&transformed,Current==State.BossIntro&&elapsed>3.2f);
            if(transferCrystal!=null&&boss!=null){
                float travel=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/(Current==State.Awakening?1.45f:1.0f)));
                Vector3 start=Current==State.Awakening?Player.transform.position:boss.transform.position;
                Vector3 finish=Current==State.Awakening?boss.transform.position:Player.transform.position;
                Vector3 pos=Vector3.Lerp(start,finish,travel)+Vector3.back*(.9f+Mathf.Sin(travel*Mathf.PI)*1.25f);
                transferCrystal.SetPose(pos,ActorRotation,elapsed*220,150);
            }
            if(awakeningVfx!=null)awakeningVfx.Animate(elapsed);
            if(Current==State.Awakening&&elapsed>1.45f) {
                if(!transformed){
                    transformed=true;
                    if(boss!=null&&StolenElement!=Element.None){
                        if(companion!=null)companion.FinishTransfer(boss.transform);
                        else companion=ElementalCompanion.Attach(boss.transform,StolenElement,settings,transferCrystal);
                        transferCrystal=null;
                    }
                    Sound("awaken");
                }
                cinematicBurst-=dt;
                if(cinematicBurst<=0&&boss!=null&&elapsed<3.65f) {
                    cinematicBurst=.42f;
                    Vector2 at=boss.transform.position;
                    ElementalVfx.Impact(effects,at,StolenElement,true);
                    DungeonVisuals.Burst(effects,at,ElementalVfx.Tint(StolenElement),3.1f,.38f,true);
                }
            }
            if(Current==State.Reclaim&&!transformed&&elapsed>1.0f){
                transformed=true;Player.Element=selectedElement;
                if(selectedElement!=Element.None){
                    if(companion!=null)companion.FinishTransfer(Player.transform);
                    else companion=ElementalCompanion.Attach(Player.transform,selectedElement,settings,transferCrystal);
                    transferCrystal=null;
                }
                ElementalVfx.Impact(effects,Player.transform.position,selectedElement,true);Sound("awaken");
            }
            if(BossIntroRemaining<=0){if(awakeningVfx!=null){Destroy(awakeningVfx.gameObject);awakeningVfx=null;}if(transferCrystal!=null){if(companion!=null)companion.FinishTransfer(Current==State.Awakening&&boss!=null?boss.transform:Player.transform);else Destroy(transferCrystal.gameObject);transferCrystal=null;}Current=State.Combat;Sound("door");}
        }
        public void BossHit(float amount)=>BossHit(amount,StolenElement);
        public void BossHit(float amount,Element element) {
            float old=Player.Health;Player.Hurt(amount);
            if(Player.Health<old&&Player.Health>0&&element!=Element.None){Player.EnemyElement(element);ElementalVfx.Impact(effects,Player.transform.position,element,false);}
        }
        public void BossImpact(Vector2 pos,float radius) {
            Sound("slam");PunchFeedback(true);DungeonVisuals.Burst(effects,pos,StolenElement==Element.None?new Color(1,.46f,.22f,.8f):ElementalVfx.Tint(StolenElement),radius*2,.85f,true);
            if(StolenElement!=Element.None)ElementalVfx.Impact(effects,pos,StolenElement,true);
        }
        public void BossTrail(Vector2 pos,Vector2 direction) {
            DungeonVisuals.Burst(effects,pos,StolenElement==Element.None?new Color(.94f,.35f,.32f,.52f):ElementalVfx.Tint(StolenElement),1.65f,.55f,false);
            if(StolenElement!=Element.None)ElementalVfx.Trail(effects,pos,direction,StolenElement,.85f,true);
        }
        void DrawCinematic() {
            float a=Mathf.Clamp01(IntroWeight*1.6f),elapsed=CinematicDuration-BossIntroRemaining;
            Color tint=Current==State.Awakening?ElementalVfx.Tint(StolenElement):new Color(.85f,.3f,.2f);
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(tint.r,tint.g,tint.b,.09f*a));
            float flash=Current==State.Awakening?Mathf.Clamp01(1-Mathf.Abs(elapsed-1.45f)*4)*.48f:0;
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(tint.r,tint.g,tint.b,flash));
            DungeonHud.Fill(new Rect(0,0,960,62*a),new Color(.025f,.019f,.029f,.98f));
            DungeonHud.Fill(new Rect(0,540-125*a,960,125*a),new Color(.025f,.019f,.029f,.98f));
            GUI.Label(new Rect(0,428,960,32),Current==State.Reclaim?"O GUERREIRO":BossName,center);
            string line=CinematicLine;int n=Mathf.Clamp(spoken,0,line.Length);
            var dialog=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontSize=20};
            dialog.normal.textColor=new Color(.98f,.88f,.74f);
            GUI.Label(new Rect(80,472,800,42),line.Substring(0,n),dialog);
            DungeonHud.Fill(new Rect(200,465,560,1),new Color(.76f,.55f,.32f,a));
        }
        void DrawSpeech(){
            if(speechTime<=0||speaker==null||Current!=State.Combat)return;
            Vector3 v=cam.WorldToScreenPoint(speaker.position+cam.transform.up*1.35f);
            float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
            float x=(v.x-(Screen.width-960*scale)*.5f)/scale,y=(Screen.height-v.y-(Screen.height-540*scale)*.5f)/scale;
            float width=Mathf.Clamp(speech.Length*8+28,144,330);
            var style=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
            DungeonHud.Fill(new Rect(x-width*.5f,y-23,width,25),new Color(.045f,.025f,.035f,.85f));
            GUI.Label(new Rect(x-width*.5f,y-23,width,25),speech,style);
        }
        void DrawAudioControls(){
            if(audio==null)return;
            if(Current!=State.Menu&&Current!=State.Won&&Current!=State.Lost)return;
            GUI.Label(new Rect(20,495,85,20),"Música",small);
            audio.MusicVolume=GUI.HorizontalSlider(new Rect(90,503,110,14),audio.MusicVolume,0,1);
            GUI.Label(new Rect(222,495,60,20),"SFX",small);
            audio.SfxVolume=GUI.HorizontalSlider(new Rect(265,503,110,14),audio.SfxVolume,0,1);
        }
        void DrawEndgame(){
            bool won=Current==State.Won;
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.025f,.019f,.035f,.95f));
            var headline=new GUIStyle(center){fontSize=38};headline.normal.textColor=won?new Color(1,.83f,.48f):new Color(.95f,.38f,.42f);
            GUI.Label(new Rect(0,75,960,62),won?"OS ECOS FORAM SILENCIADOS":"A MASMORRA AINDA ECOA",headline);
            GUI.Label(new Rect(0,150,960,36),DifficultyName+"  ·  "+Mathf.FloorToInt(runTime/60)+":"+Mathf.FloorToInt(runTime%60).ToString("00")+"  ·  "+kills+" inimigos",center);
            GUI.Label(new Rect(0,195,960,30),"Dano total: "+totalDamage.ToString("0")+"   |   Cristal: "+(selectedElement==Element.None?Player.Element:selectedElement),center);
            if(GUI.Button(new Rect(275,265,195,54),"Nova jornada",button))Restart();
            if(GUI.Button(new Rect(490,265,195,54),"Menu",button))ShowMenu();
            var credits=new GUIStyle(small){alignment=TextAnchor.MiddleCenter};
            GUI.Label(new Rect(0,346,960,35),"DUNGEON ECHOES  ·  Projeto acadêmico",center);
            GUI.Label(new Rect(0,384,960,84),"Unity & Blender\nMúsica: Paul Wortmann · Vehicle · Emma_MA (CC0)\nVozes: Welvyn Z Porter (CC0) · VoiceBosch (CC BY-SA 4.0)\nModelos elementais personalizados · Arte e efeitos procedurais",credits);
        }
    }
}
