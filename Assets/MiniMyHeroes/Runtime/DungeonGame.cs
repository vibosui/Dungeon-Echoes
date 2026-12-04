using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public sealed partial class DungeonGame : MonoBehaviour {
        public DungeonSettings settings;
        [Tooltip("Optional FBX exported from the included Blender script")]
        public GameObject artifactModel;
        public DungeonPlayer Player {
            get;
            private set;
        }
        public enum State {
            Combat, Choice, UpgradeChoice, Won, Lost, BossIntro, Menu, Awakening, Reclaim, Loading
        }
        public State Current {
            get;
            private set;
        }
        public int Phase {
            get;
            private set;
        } public int Wave {
            get;
            private set;
        }
        public const float HalfWidth=8.5f, HalfHeight=4.6f;
        readonly List<DungeonEnemy> enemies=new List<DungeonEnemy>();
        readonly List<DungeonProjectile> bullets=new List<DungeonProjectile>();
        readonly List<EnergySlash> energyShots=new List<EnergySlash>();
        sealed class PendingStrike { public Vector2 dir; public bool combo, energy; public int stage; public float remaining,range,angle,multiplier; public Element element; }
        readonly List<PendingStrike> strikes=new List<PendingStrike>();
        public int Room => Phase==1?Wave:Wave+2;
        Transform arena, actors, effects;
        DungeonLayout layout;
        bool exitOpen;
        public bool ExitOpen => exitOpen;
        public const int RoomCount=5;
        Vector2 Center => DungeonLayout.Center(Room);
        public Vector2 ExitDirection => Room<RoomCount?DungeonLayout.Direction(Room):Vector2.zero;
        public string ExitLabel => ExitDirection.x>0?"direita →":ExitDirection.x<0?"esquerda ←":ExitDirection.y>0?"cima ↑":"baixo ↓";
        public Quaternion ActorRotation => cam!=null?cam.transform.rotation:Quaternion.identity;
        public float TransitionRemaining { get; private set; }
        public string RoomTitle => DungeonLayout.Title(Room);
        public bool InRespite => Room==4&&exitOpen&&DungeonLayout.Progress(Room,Player.transform.position)>=DungeonLayout.RespiteStart&&DungeonLayout.Progress(Room,Player.transform.position)<=DungeonLayout.RespiteEnd;
        public bool PassageReady => exitOpen&&layout!=null&&layout.PassageReady(Room);
        public bool ShrineUsed {get;private set;}
        public float BossIntroRemaining {get;private set;}
        public const string BossName="MALAK — O GUARDIÃO DO SANTUÁRIO";
        DungeonEnemy boss;
        public int Difficulty {get;private set;}
        public string DifficultyName=>Difficulty==2?"PESADELO":Difficulty==1?"DIFÍCIL":"NORMAL";
        public float EnemyHealthFactor=>Difficulty==2?1.85f:Difficulty==1?1.38f:1f;
        public float EnemyDamageFactor=>Difficulty==2?1.60f:Difficulty==1?1.25f:1f;
        public float EnemySpeedFactor=>Difficulty==2?1.22f:Difficulty==1?1.10f:1f;
        public float ProjectileSpeedFactor=>Difficulty==2?1.32f:Difficulty==1?1.15f:1f;
        public float EnemyIntervalFactor=>Difficulty==2?.68f:Difficulty==1?.83f:1f;
        bool elementalArtReady;
        float artWarmProgress;
        bool ReadyToPlay=>elementalArtReady&&previews.Count==3;
        void StartDifficulty(int index) { if(!ReadyToPlay)return; Difficulty=Mathf.Clamp(index,0,2);Restart(); }
        void ShowMenu() { Current=State.Menu; }
        float IntroWeight {
            get {
                if(!IsCinematic)return 0;
                float total=CinematicDuration;
                float passed=total-BossIntroRemaining;
                return Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(passed,BossIntroRemaining)/.65f));
            }
        }
        Vector2 cameraVelocity;
        public const float WallInset=.12f;
        Vector2 cameraFocus;
        int basicStage, specialStage;
        float lastBasic=-100f;
        public int NextBasicStage => Time.time-lastBasic>settings.comboResetWindow?0:basicStage;
        readonly List<OrbDrop> drops=new List<OrbDrop>();
        readonly CombatFeedback feedback=new CombatFeedback();
        readonly DungeonHud hud=new DungeonHud();
        float breakRemaining=-1;
        int swingCount;
        public float BreakRemaining => breakRemaining;
        public int EnemyCount => enemies.Count;
        Camera cam;
        GameObject choiceModel;
        ElementalCompanion companion;
        readonly List<ElementalCrystal> previews=new List<ElementalCrystal>();
        GUIStyle header, small, center, button;
        void Awake() {
            if(settings==null)settings=ScriptableObject.CreateInstance<DungeonSettings>();
            cam=Camera.main;
            if(cam==null) {
                var go=new GameObject("Main Camera");
                go.tag="MainCamera";
                cam=go.AddComponent<Camera>();
            }cam.transform.position=new Vector3(0,0,-10);
            cam.transform.rotation=Quaternion.Euler(-Mathf.Clamp(settings.viewTilt,0,55),0,0);
            cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.035f,.045f,.075f);
            audio=gameObject.AddComponent<EchoAudio>();
            Restart(); ShowMenu(); StartCoroutine(PrewarmElementalArt());
        }
        void Restart() {
            // Menu previews are already built: retain their FBX instances when starting the first run.
            bool keepPreviews=Current==State.Menu&&choiceModel!=null&&previews.Count==3;
            if(keepPreviews)choiceModel.transform.SetParent(transform,false);
            if(arena!=null) {
                arena.gameObject.SetActive(false);
                Destroy(arena.gameObject);
            }if(actors!=null) {
                actors.gameObject.SetActive(false);
                Destroy(actors.gameObject);
            }if(effects!=null) {
                effects.gameObject.SetActive(false);
                Destroy(effects.gameObject);
            }enemies.Clear();
            bullets.Clear();
            energyShots.Clear(); strikes.Clear();
            drops.Clear();
            feedback.Clear();
            breakRemaining=-1; swingCount=0; basicStage=0; specialStage=0; lastBasic=-100f; exitOpen=false;
            arena=null;
            if(!keepPreviews){choiceModel=null;previews.Clear();} companion=null;
            ShrineUsed=false; BossIntroRemaining=0; boss=null;
            ResetPresentation();
            actors=Root("Actors");
            effects=Root("Effects");
            var p=new GameObject("Warrior");
            p.transform.SetParent(actors,false);
            Player=p.AddComponent<DungeonPlayer>();
            Player.Init(this);
            Phase=1;
            Wave=1;
            Current=State.Loading;
            BuildArena();
            cameraFocus=Center; cameraVelocity=Vector2.zero; TransitionRemaining=1.4f;
            PositionCamera();
            Player.ResetPosition(new Vector2(0,-2.5f));
            SpawnWave(settings.firstWaveMelee,settings.firstWaveShooters);
            if(keepPreviews)choiceModel.transform.SetParent(arena,false);
            else BeginCrystalPreparation();
            if(ReadyToPlay)Current=State.Combat;
        }
        Transform Root(string name) {
            var g=new GameObject(name);
            g.transform.SetParent(transform,false);
            return g.transform;
        }
        void Update() {
            cam.transform.rotation=Quaternion.Euler(-Mathf.Clamp(settings.viewTilt,0,55),0,0);
            Vector2 half=DungeonLayout.HalfSize(Room);
            float tilt=Mathf.Clamp(settings.viewTilt,0,55)*Mathf.Deg2Rad;
            float fit=Mathf.Max(half.y*Mathf.Cos(tilt)+2.1f,(half.x+1.6f)/Mathf.Max(.1f,cam.aspect));
            float normalSize=Mathf.Max(5.9f,fit);
            cam.orthographicSize=Mathf.Lerp(cam.orthographicSize,Mathf.Lerp(normalSize,Mathf.Min(normalSize,3.1f),IntroWeight),1-Mathf.Exp(-9*Time.deltaTime));
            PositionCamera();
            TickPresentation(Time.deltaTime);
            feedback.Tick(Time.deltaTime);
            TransitionRemaining=Mathf.Max(0,TransitionRemaining-Time.deltaTime);
            if(layout!=null&&Player!=null)layout.Tick(Time.deltaTime,Player.transform.position,Room,settings);
            if(Current==State.Loading){if(ReadyToPlay)Current=State.Combat;return;}
            if(Current==State.Menu) {
                int c=GameInput.Choice;if(c>=1&&c<=3)StartDifficulty(c-1);
                return;
            }
            if(GameInput.Restart) {
                Restart();
                return;
            }if(IsCinematic) {
                TickCinematic(Time.deltaTime);
                return;
            }if(Current==State.Choice) {
                int c=GameInput.Choice;
                if(c>0)Choose((Element)c);
                return;
            }if(Current==State.UpgradeChoice) {
                int c=GameInput.Choice;
                if(c==1||c==2)ChooseUpgrade((AttackUpgrade)c);
                return;
            }if(Current!=State.Combat)return;
            float dt=Time.deltaTime;
            runTime+=dt;
            Player.Tick(dt);
            if(Current!=State.Combat)return;
            if(InRespite&&!ShrineUsed&&Vector2.Distance(Player.transform.position,DungeonLayout.ShrinePosition)<1.25f) {
                ShrineUsed=true; Player.RestoreAtShrine(); layout.ConsumeShrine(); Sound("shrine");
                Pulse(DungeonLayout.ShrinePosition,new Color(.35f,1,.72f,.9f),3.1f);
                StatusText(Player.transform.position,"SANTUÁRIO  ·  VIDA E RECARGAS RESTAURADAS",new Color(.48f,1,.75f));
            }
            // The next encounter starts only after the player physically crosses the corridor.
            if(exitOpen && DungeonLayout.Progress(Room,(Vector2)Player.transform.position)>=DungeonLayout.EntryProgress(Room)-.001f) {
                EnterNextRoom();
                return;
            }
            TickStrikes(dt);
            if(CheckBossTransition())return;
            for(int i=energyShots.Count-1;i>=0;i--) {
                var shot=energyShots[i];
                if(shot==null||!shot.Tick(dt)) { if(shot!=null)Destroy(shot.gameObject); energyShots.RemoveAt(i); }
                if(phase.Pending)break;
            }
            if(CheckBossTransition())return;
            var snapshot=enemies.ToArray();
            foreach(var e in snapshot) {
                if(Current!=State.Combat)break;
                if(e!=null&&e.Alive)e.Tick(dt);
            }
            if(CheckBossTransition())return;
            if(enemies.Count==0)ClearBullets();
            for(int i=bullets.Count-1;i>=0 && Current==State.Combat;i--) {
                var b=bullets[i];
                if(b==null||!b.Tick(dt)) {
                    if(b!=null)Destroy(b.gameObject);
                    bullets.RemoveAt(i);
                }
            }
            if(Current!=State.Combat)return;
            for(int i=drops.Count-1;i>=0;i--) {
                var d=drops[i];
                if(d==null||!d.Tick(dt,Player,this)) {
                    if(d!=null)Destroy(d.gameObject);
                    drops.RemoveAt(i);
                }
            }
            if(enemies.Count==0 && !exitOpen) {
                if(breakRemaining<0) {
                    ClearBullets();
                    breakRemaining=Phase==2&&Wave==3?Mathf.Min(.65f,settings.waveBreak):settings.waveBreak;
                }
                breakRemaining-=dt;
                if(breakRemaining<=0) { breakRemaining=-1; Advance(); }
            }
        }
        void Advance() {
            ClearCombatEffects();
            if(Room==RoomCount) { Current=State.Won; Sound("victory"); return; }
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
            cameraFocus=Vector2.SmoothDamp(cameraFocus,target,ref cameraVelocity,.18f,32f,Time.deltaTime);
            PositionCamera();
            if(Current==State.Combat){float k=Mathf.Clamp01((impactUntil-Time.unscaledTime)/.075f);k*=k;float t=Time.unscaledTime*68;cam.transform.position+=cam.transform.right*(Mathf.Sin(t)*impactStrength*k)+cam.transform.up*(Mathf.Cos(t*1.21f)*impactStrength*k*.55f);}
            if(Current==State.Choice)PlacePreviews();
        }
        void ClearBullets() {
            foreach(var b in bullets)if(b!=null)Destroy(b.gameObject);
            bullets.Clear();
        }
        public void Lose() {
            Current=State.Lost; Sound("defeat");
        }
        public Vector2 ClampPosition(Vector2 p,float r) {
            Vector2 q=p-Center, half=DungeonLayout.HalfSize(Room);
            float margin=r+WallInset;
            if(PassageReady) {
                Vector2 dir=ExitDirection, side=new Vector2(-dir.y,dir.x);
                float forward=Vector2.Dot(q,dir), across=Vector2.Dot(q,side);
                float edge=DungeonLayout.Extent(Room,dir)-margin;
                float limit=Mathf.Max(0,DungeonLayout.PassageHalf(Room,forward)-margin);
                if(forward>edge) {
                    Vector2 previous=Player!=null?(Vector2)Player.transform.position-Center:q;
                    float prevForward=Vector2.Dot(previous,dir);
                    bool inPassage=prevForward>edge;
                    if(inPassage||Mathf.Abs(across)<=limit) {
                        float narrow=DungeonLayout.CorridorHalf-margin;
                        if(Room==4&&DungeonLayout.PassageHalf(Room,prevForward)>DungeonLayout.CorridorHalf&&Mathf.Abs(across)>narrow) {
                            forward=Mathf.Clamp(forward,DungeonLayout.RespiteStart+margin,DungeonLayout.RespiteEnd-margin);
                            limit=3.6f-margin;
                        }
                        return Center+dir*Mathf.Clamp(forward,edge,DungeonLayout.EntryProgress(Room))+side*Mathf.Clamp(across,-limit,limit);
                    }
                }
            }
            return Center+new Vector2(Mathf.Clamp(q.x,-half.x+margin,half.x-margin),Mathf.Clamp(q.y,-half.y+margin,half.y-margin));
        }
        public bool InBounds(Vector2 p,float padding) {
            Vector2 q=p-Center,h=DungeonLayout.HalfSize(Room);
            return Mathf.Abs(q.x)<=h.x+padding&&Mathf.Abs(q.y)<=h.y+padding;
        }
        // During combat, doors are closed. Clip the swept segment to the inner stone face.
        public bool ClipShot(Vector2 from,ref Vector2 to,float radius) {
            float pad=-Mathf.Max(0,radius+WallInset);
            if(!InBounds(from,pad)) { to=from; return true; }
            if(InBounds(to,pad))return false;
            float lo=0,hi=1;
            for(int i=0;i<15;i++) {
                float m=(lo+hi)*.5f;
                if(InBounds(Vector2.Lerp(from,to,m),pad))lo=m;else hi=m;
            }
            to=Vector2.Lerp(from,to,lo);
            return true;
        }
        public Vector2 WorldMouse() {
            Ray ray=cam.ScreenPointToRay(GameInput.Mouse);
            if(new Plane(Vector3.forward,Vector3.zero).Raycast(ray,out float distance))
                return ray.GetPoint(distance);
            return Player!=null?(Vector2)Player.transform.position:Center;
        }
        void BuildArena() {
            arena=Root("Dungeon — connected rooms");
            layout=new DungeonLayout(arena,settings);
        }
        void SpawnWave(int melee,int shooters) {
            int total=melee+shooters;
            for(int i=0;i<total;i++) {
                float angle=2*Mathf.PI*i/Mathf.Max(1,total)+.25f;
                Vector2 h=DungeonLayout.HalfSize(Room)-Vector2.one*1.15f;
                Vector2 p=Center+new Vector2(Mathf.Cos(angle)*h.x,Mathf.Sin(angle)*h.y);
                if(Vector2.Distance(p,Player.transform.position)<2.6f)p=Center-(p-Center);
                Spawn(i<melee?EnemyKind.Melee:EnemyKind.Shooter,p);
            }
        }
        void Spawn(EnemyKind kind,Vector2 pos) {
            var g=new GameObject(kind.ToString());
            g.transform.SetParent(actors,false);
            g.transform.position=pos;
            var e=g.AddComponent<DungeonEnemy>();
            e.Init(this,kind);
            enemies.Add(e);
            if(kind==EnemyKind.Boss)boss=e;
        }
        public void RemoveEnemy(DungeonEnemy e) {
            if(!enemies.Remove(e))return;
            if(e.Kind!=EnemyKind.Boss) {
                kills++; Sound("kill");
                int xp=Mathf.Max(1,e.Kind==EnemyKind.Melee?settings.meleeXP:settings.shooterXP);
                Player.GainXP(xp);
            }
            if(e.Kind!=EnemyKind.Boss && Random.value<settings.orbDropChance) {
                float total=settings.healthOrbWeight+settings.speedOrbWeight;
                if(total<=0)return;
                float roll=Random.value*total;
                OrbKind kind=roll<settings.healthOrbWeight?OrbKind.Health:OrbKind.Speed;
                var g=new GameObject("Orb "+kind);
                g.transform.SetParent(effects,false);
                g.transform.position=e.transform.position;
                var drop=g.AddComponent<OrbDrop>();
                drop.Init(settings,kind);
                drops.Add(drop);
            }
        }
        void ClearDrops() {
            foreach(var d in drops)if(d!=null)Destroy(d.gameObject);
            drops.Clear();
        }
        public void Feedback(Vector2 pos,float amount,FeedbackKind kind,float height) {
            if(settings.showDamageNumbers)feedback.Add(pos+Vector2.up*height,amount,kind,settings.damageTextDuration);
        }
        public void StatusText(Vector2 pos,string text,Color tint) {
            feedback.AddText(pos+Vector2.up*.8f,text,tint,settings.damageTextDuration);
        }
        public Vector2 Separation(DungeonEnemy e) {
            Vector2 force=Vector2.zero;
            foreach(var other in enemies) {
                if(other==e||other==null)continue;
                Vector2 d=(Vector2)e.transform.position-(Vector2)other.transform.position;
                float gap=e.Radius+other.Radius+.18f;
                float l=d.magnitude;
                if(l<gap && l>.001f)force+=d/l*(1-l/gap);
            }return Vector2.ClampMagnitude(force,1);
        }
        public void Fire(Vector2 p,Vector2 dir,float speed,float damage,bool boss) {
            if(Current!=State.Combat)return;
            var g=new GameObject("Enemy projectile");
            g.transform.SetParent(actors,false);
            g.transform.position=p;
            var projectile=g.AddComponent<DungeonProjectile>();
            projectile.Init(this,dir,speed*ProjectileSpeedFactor,damage,boss);
            Sound(boss?"bossShot":"arrow");
            bullets.Add(projectile);
        }
        public float BasicCadence => settings.basicCooldown*(NextBasicStage==2?1.22f:.89f);
        public void Strike(DungeonPlayer player,bool combo) {
            Sound(combo?"heavy":player.Element==Element.None?"slash":player.Element.ToString());
            int stage;
            if(combo) { stage=specialStage; specialStage=(specialStage+1)%3; }
            else { stage=NextBasicStage; basicStage=(stage+1)%3; lastBasic=Time.time; }
            bool energy=player.Upgrade==AttackUpgrade.Energy;
            float baseRange=combo?settings.comboRange:settings.basicRange;
            float range=baseRange*(stage==0?.95f:stage==1?1f:1.22f);
            float angle=(combo?settings.comboAngle:settings.basicAngle)*(stage==0?.83f:stage==1?1.18f:.48f);
            if(player.Upgrade==AttackUpgrade.Wide)angle+=settings.wideBonusAngle;
            angle=Mathf.Clamp(angle,10,360);
            float multiplier=stage==0?.85f:stage==1?.95f:1.2f;
            float duration=Mathf.Max(.05f,settings.slashDuration*(stage==0?.85f:stage==1?1f:1.14f));
            if(combo)duration=Mathf.Min(duration,Mathf.Max(.05f,settings.comboInterval*.92f));
            Color color=player.Element==Element.None&&combo?new Color(1,.75f,.35f):ElementColor(player.Element);
            SlashEffect.Play(effects,player.transform,player.Aim,energy?range*.72f:range,angle,color,duration,stage==1,stage,combo,player.Element);
            if(combo)DungeonVisuals.Burst(effects,player.transform.position,color,.65f+stage*.20f,.23f,stage==2);
            strikes.Add(new PendingStrike{dir=player.Aim,combo=combo,energy=energy,stage=stage,range=range,angle=angle,multiplier=multiplier,element=player.Element,remaining=duration*(stage==2?.51f:.44f)});
        }
        public void BeginSpecialCombo() { specialStage=0; }
        void TickStrikes(float dt) {
            for(int i=strikes.Count-1;i>=0;i--) {
                var hit=strikes[i]; hit.remaining-=dt;
                if(hit.remaining>0)continue;
                strikes.RemoveAt(i); ResolveStrike(hit); if(phase.Pending)break;
            }
        }
        void ResolveStrike(PendingStrike hit) {
            Vector2 origin=Player.transform.position;
            if(hit.energy) {
                energyShots.Add(EnergySlash.Launch(this,effects,origin,hit.dir,ElementColor(hit.element),hit.combo,hit.multiplier,hit.stage,hit.element));
                return;
            }
            if(Player.Upgrade==AttackUpgrade.Wide)BlockProjectiles(origin,hit.dir,hit.range,hit.angle);
            var hits=new List<DungeonEnemy>();
            foreach(var e in enemies) {
                if(e==null||!e.Targetable)continue;
                Vector2 delta=(Vector2)e.transform.position-origin;
                if(delta.magnitude<=hit.range+e.Radius && (delta.sqrMagnitude<.02f || Vector2.Angle(hit.dir,delta)<=hit.angle*.5f))hits.Add(e);
            }
            foreach(var e in hits) {
                if(!e.Alive||phase.Pending)continue;
                float dmg=(hit.combo?settings.comboFlatDamage+settings.comboMaxHealthFraction*e.MaxHealth:settings.basicDamage)*hit.multiplier;
                ApplyDirectHit(e,origin,dmg,hit.combo,hits,hit.element);
            }
        }
        void BlockProjectiles(Vector2 origin,Vector2 direction,float range,float angle) {
            for(int i=bullets.Count-1;i>=0;i--) {
                var b=bullets[i];if(b==null){bullets.RemoveAt(i);continue;}
                Vector2 delta=(Vector2)b.transform.position-origin;
                float distance=delta.magnitude;
                float tolerance=Mathf.Asin(Mathf.Clamp01(b.Radius/Mathf.Max(.001f,distance)))*Mathf.Rad2Deg;
                if(distance>range+b.Radius||(distance>.02f&&Vector2.Angle(direction,delta)>angle*.5f+tolerance))continue;
                DungeonVisuals.Burst(effects,b.transform.position,new Color(.87f,.97f,1,.9f),.48f,.17f,true);
                Destroy(b.gameObject);bullets.RemoveAt(i); Sound("parry");
            }
        }
        public void EnergyHit(Vector2 from,Vector2 to,HashSet<DungeonEnemy> already,Element element,bool combo,float multiplier,float width) {
            var hits=new List<DungeonEnemy>();
            Vector2 seg=to-from;
            foreach(var e in enemies) {
                if(e==null||!e.Targetable||already.Contains(e))continue;
                Vector2 target=e.transform.position;
                float t=seg.sqrMagnitude>0?Mathf.Clamp01(Vector2.Dot(target-from,seg)/seg.sqrMagnitude):0;
                if(Vector2.Distance(from+seg*t,target)<=width*.5f+e.Radius)hits.Add(e);
            }
            foreach(var e in hits)already.Add(e);
            foreach(var e in hits)if(e.Alive&&!phase.Pending) {
                float dmg=(combo?settings.comboFlatDamage+settings.comboMaxHealthFraction*e.MaxHealth:settings.basicDamage)*settings.energyDamageMultiplier*settings.energyBalanceFactor*multiplier;
                ApplyDirectHit(e,from,dmg,combo,hits,element);
            }
        }
        void ApplyDirectHit(DungeonEnemy e,Vector2 origin,float dmg,bool combo,List<DungeonEnemy> direct,Element element) {
            Vector2 pos=e.transform.position;
            float applied=e.Hurt(dmg);
            if(applied<=0)return;
            e.Impact((pos-origin).normalized);
            PunchFeedback(combo);
            Player.Leech(applied); if(!combo)Player.GainImpact(applied); totalDamage+=applied; Sound(element==Element.None?"hit":element.ToString()+"Hit");
            if(applied>0)AttackImpact.Play(effects,pos,combo&&element==Element.None?new Color(1,.75f,.35f):ElementColor(element),combo,element,(pos-origin).normalized);
            if(element!=Element.None) {
                if(e.Alive)e.ApplyElement(element);
                if(element==Element.Lightning)Chain(e,direct,dmg);
            }
        }
        void Chain(DungeonEnemy source,List<DungeonEnemy> direct,float dmg) {
            DungeonEnemy best=null;
            float distance=settings.lightningRadius;
            foreach(var e in enemies) {
                if(e==null||!e.Targetable||direct.Contains(e))continue;
                float d=Vector2.Distance(e.transform.position,source.transform.position);
                if(d<distance) {
                    distance=d;
                    best=e;
                }
            }if(best!=null) {
                Vector2 from=source.transform.position,to=best.transform.position;
                float chained=best.Hurt(dmg*settings.lightningFraction); Player.Leech(chained); totalDamage+=chained;
                ElementalVfx.Bolt(effects,from,to,.20f,true);
                ElementalVfx.Impact(effects,to,Element.Lightning,false);
            }
        }
        static Color ElementColor(Element e) {
            switch(e) {
                case Element.Fire:return new Color(1,.43f,.19f);
                case Element.Ice:return new Color(.38f,.85f,1);
                case Element.Lightning:return new Color(.85f,.62f,1);
                default:return new Color(.88f,.93f,1);
            }
        }
        public void Pulse(Vector2 p,Color c,float size) {
            DungeonVisuals.Burst(effects,p,c,size,.25f,false);
        }
        System.Collections.IEnumerator PrewarmElementalArt() {
            yield return null;
            // All main-thread texture generation runs behind the menu/loading gate, never during combat.
            int warmed=0;
            const int total=16*4+16+14*2;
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
        void Styles() {
            if(header!=null)return;
            header=new GUIStyle(GUI.skin.label) {
                fontSize=22,fontStyle=FontStyle.Bold
            };
            small=new GUIStyle(GUI.skin.label) {
                fontSize=15
            };
            center=new GUIStyle(header) {
                alignment=TextAnchor.MiddleCenter
            };
            button=new GUIStyle(GUI.skin.button) {
                fontSize=18,wordWrap=true
            };
        }
        void DrawMenu() {
            DungeonHud.Fill(new Rect(0,0,960,540),new Color(.025f,.035f,.06f,.94f));
            DungeonHud.Fill(new Rect(90,95,780,2),new Color(.78f,.60f,.32f,.8f));
            var large=new GUIStyle(center){fontSize=43};
            large.normal.textColor=new Color(1,.83f,.54f);
            GUI.Label(new Rect(0,35,960,65),"DUNGEON ECHOES",large);
            GUI.Label(new Rect(0,110,960,42),ReadyToPlay?"ESCOLHA SUA DIFICULDADE":"PREPARANDO O SANTUÁRIO...",center);
            bool wasEnabled=GUI.enabled;GUI.enabled=wasEnabled&&ReadyToPlay;
            string[] names={"1  ·  NORMAL","2  ·  DIFÍCIL","3  ·  PESADELO"};
            string[] descriptions={"Uma jornada equilibrada","Inimigos implacáveis","Apenas para os dignos"};
            Color[] accents={new Color(.40f,.75f,.65f),new Color(.92f,.65f,.32f),new Color(.92f,.29f,.43f)};
            for(int i=0;i<3;i++) {
                float x=95+i*260;
                DungeonHud.Fill(new Rect(x,182,250,190),new Color(.09f,.12f,.18f,.98f));
                DungeonHud.Fill(new Rect(x,182,250,3),accents[i]);
                var heading=new GUIStyle(center);heading.normal.textColor=accents[i];
                GUI.Label(new Rect(x,195,250,45),names[i],heading);
                if(GUI.Button(new Rect(x+14,248,222,104),descriptions[i],button))StartDifficulty(i);
            }
            GUI.enabled=wasEnabled;
            if(!ReadyToPlay)DrawWarmProgress(407);
            else GUI.Label(new Rect(0,412,960,35),"WASD  ·  Mouse  ·  Q Fúria  ·  E Combo",center);
            GUI.Label(new Rect(0,472,960,25),"v0.7  —  Echoes of the Abyss",center);
        }
        void DrawWarmProgress(float y){
            float progress=.90f*artWarmProgress+.10f*Mathf.Clamp01(previews.Count/3f);
            DungeonHud.Fill(new Rect(310,y,340,7),new Color(.13f,.16f,.21f));
            DungeonHud.Fill(new Rect(310,y,340*Mathf.Clamp01(progress),7),new Color(.78f,.60f,.32f));
            GUI.Label(new Rect(0,y+10,960,28),"Preparando recursos  ·  "+Mathf.RoundToInt(progress*100)+"%",center);
        }
        void DrawBossIntro() { DrawCinematic(); }
        void OnGUI() {
            if(Player==null)return;
            Styles();
            float scale=Mathf.Min(Screen.width/960f,Screen.height/540f);
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-960*scale)/2,(Screen.height-540*scale)/2,0),Quaternion.identity,new Vector3(scale,scale,1));
            if(Current==State.Menu) {
                DrawMenu();DrawAudioControls();GUI.matrix=old;return;
            }
            if(Current==State.Loading){DungeonHud.Fill(new Rect(0,0,960,540),new Color(.025f,.035f,.06f,.98f));GUI.Label(new Rect(0,205,960,42),"PREPARANDO O SANTUÁRIO...",center);DrawWarmProgress(275);GUI.matrix=old;return;}
            if(Current==State.Combat)feedback.Draw(cam,scale,settings.showEnemyHealth,enemies);
            if(IsCinematic) {
                DrawBossIntro();GUI.matrix=old;return;
            }
            hud.Draw(this,enemies); DrawSpeech(); DrawAudioControls();

            if(Current==State.Choice) {
                GUI.Box(new Rect(120,103,720,46),"");
                GUI.Label(new Rect(130,103,700,44),"ESCOLHA SEU CRISTAL ELEMENTAL",center);
                GUI.Box(new Rect(120,253,720,144),"");
                GUI.Label(new Rect(148,257,670,28),"O cristal acompanha o guerreiro e imbui seus golpes até o fim da partida.",small);
                if(GUI.Button(new Rect(145,289,210,91),"1 - FOGO\nQueimadura",button))Choose(Element.Fire);
                else if(GUI.Button(new Rect(375,289,210,91),"2 - GELO\nLentidão",button))Choose(Element.Ice);
                else if(GUI.Button(new Rect(605,289,210,91),"3 - RAIO\nDano em cadeia",button))Choose(Element.Lightning);
            }
            if(Current==State.UpgradeChoice) {
                GUI.Box(new Rect(155,142,650,258),"");
                GUI.Label(new Rect(165,153,630,40),"NÍVEL 2 — APRIMORE SEUS GOLPES",center);
                GUI.Label(new Rect(180,197,600,25),"Aprimora o ataque básico e o combo. Seu elemento continua ativo.",small);
                if(GUI.Button(new Rect(180,235,285,130),"1 - CORTE AMPLO\n+"+settings.wideBonusAngle.ToString("0")+"° de abertura\nDestrói projéteis",button))ChooseUpgrade(AttackUpgrade.Wide);
                else if(GUI.Button(new Rect(495,235,285,130),"2 - LÂMINA DE ENERGIA\nPerfura inimigos à distância\nAlcance base: "+settings.energyRange.ToString("0.#"),button))ChooseUpgrade(AttackUpgrade.Energy);
            }
            if(Current==State.Won||Current==State.Lost)DrawEndgame();
            GUI.matrix=old;
        }
    }
}
