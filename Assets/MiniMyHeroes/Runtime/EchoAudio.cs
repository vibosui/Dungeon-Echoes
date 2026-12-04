using System.Collections.Generic;
using UnityEngine;
namespace MiniMyHeroes {
    public sealed class EchoAudio : MonoBehaviour {
        AudioSource cave,music,boss,sfx;
        readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,float> last=new Dictionary<string,float>();
        readonly Dictionary<string,AudioClip[]> recordings=new Dictionary<string,AudioClip[]>();
        readonly Dictionary<string,int> previous=new Dictionary<string,int>();
        public float MusicVolume=.75f,SfxVolume=.70f;
        bool bossStarted;
        public void ResetRun(){bossStarted=false;if(boss!=null){boss.Stop();boss.volume=0;}}
        AudioSource Source(string name,string asset=null){
            var go=new GameObject(name);go.transform.SetParent(transform,false);
            var a=go.AddComponent<AudioSource>();a.playOnAwake=false;a.spatialBlend=0;
            if(asset!=null){a.clip=Resources.Load<AudioClip>("Music/"+asset);a.loop=true;a.volume=0;if(a.clip!=null)a.Play();else Debug.LogWarning("Optional music missing: Resources/Music/"+asset);}
            return a;
        }
        void Awake(){
            if(FindFirstObjectByType<AudioListener>()==null&&Camera.main!=null)Camera.main.gameObject.AddComponent<AudioListener>();
            cave=Source("Cavern ambience","DarkCavern");music=Source("Exploration score","ColLegno");boss=Source("Guardian score","DeterminedPursuit");sfx=Source("Gameplay sound");
            foreach(string key in new[]{"slash","heavy","hit","parry","hurt","warcryFury","warcryCombo"})recordings[key]=Resources.LoadAll<AudioClip>("Sfx/"+key);
            foreach(string key in new[]{"hit","slash","heavy","parry","hurt","warcryFury","warcryCombo","voice","voiceLow","awaken","slam","FireHit","IceHit","LightningHit","bossShot","charge"})clips[key]=Build(key);
        }
        public void Mix(bool menu,bool battle,bool cinematic,bool end,float dt){
            if(battle&&!bossStarted){bossStarted=true;if(boss.clip!=null){boss.Stop();boss.Play();}}
            float v=MusicVolume;
            float c=end?.05f:battle?.07f:cinematic?.20f:menu?.34f:.60f;
            float m=end?0:battle?0:cinematic?.025f:menu?.12f:.30f;
            float b=battle&&!cinematic?.64f:0;
            cave.volume=Mathf.MoveTowards(cave.volume,c*v,dt*.65f);
            music.volume=Mathf.MoveTowards(music.volume,m*v,dt*.65f);
            boss.volume=Mathf.MoveTowards(boss.volume,b*v,dt*.95f);
        }
        public void Play(string key){
            float now=Time.unscaledTime;
            float min=key.Contains("Hit")||key=="hit"?.045f:key=="voice"||key=="voiceLow"?.045f:.07f;
            if(last.TryGetValue(key,out var t)&&now-t<min)return;last[key]=now;
            string bank=key.EndsWith("Hit")?"hit":key=="Fire"||key=="Ice"||key=="Lightning"?"slash":key;
            if(recordings.TryGetValue(bank,out var choices)&&choices.Length>0){
                int lastIndex=previous.TryGetValue(bank,out var prev)?prev:-1;
                int idx=choices.Length==1?0:Random.Range(0,choices.Length-(lastIndex>=0?1:0));
                if(choices.Length>1&&lastIndex>=0&&idx>=lastIndex)idx++;
                previous[bank]=idx;sfx.pitch=Random.Range(.94f,1.06f);sfx.PlayOneShot(choices[idx],SfxVolume*.72f);
                if(bank==key)return;
            }
            if(!clips.TryGetValue(key,out var clip)){clip=Build(key);clips[key]=clip;}
            sfx.pitch=1; sfx.PlayOneShot(clip,SfxVolume*(bank==key?.66f:.24f));
        }
        static AudioClip Build(string key){
            bool voice=key=="voiceLow"||key=="voice",war=key.StartsWith("warcry");
            bool metal=key=="hit"||key=="parry"||key=="heavy"||key=="hurt";
            bool ice=key.Contains("Ice"),fire=key.Contains("Fire"),electric=key.Contains("Lightning");
            bool boom=key=="slam"||key=="awaken"||key=="fury"||key=="charge"||key=="bossShot"||key=="defeat";
            bool chime=key=="pickup"||key=="shrine"||key=="crystal"||key=="level"||key=="victory";
            bool foot=key=="step";
            float dur=foot?.095f:voice?.085f:war?.59f:boom?.46f:chime?.48f:metal?.18f:ice||fire||electric?.23f:.15f;
            int rate=22050,n=Mathf.RoundToInt(rate*dur);
            var data=new float[n];var rng=new System.Random(key.GetHashCode());float phase=0,low=0;
            for(int i=0;i<n;i++){
                float time=i/(float)rate,t=i/(float)n;
                float noise=(float)rng.NextDouble()*2-1;low=Mathf.Lerp(low,noise,.18f);
                float freq=voice?(key=="voiceLow"?112:210):war?105+65*Mathf.Sin(t*3.14f):boom?65+85*(1-t):metal?300+430*(1-t):ice?1200-560*t:fire?100+90*t:electric?430+340*Mathf.Sin(t*38):chime?440*(t<.34f?1:t<.67f?1.25f:1.5f):180+600*(1-t);
                phase+=2*Mathf.PI*freq/rate;
                float env=Mathf.Min(1,t*35)*Mathf.Pow(1-t,boom?1.6f:2.2f);
                float signal;
                if(voice)signal=.44f*Mathf.Sign(Mathf.Sin(phase))+.20f*Mathf.Sin(phase*2.01f);
                else if(war)signal=(.40f*Mathf.Sin(phase)+.25f*Mathf.Sin(phase*2)+.18f*Mathf.Sin(phase*3.02f)+low*.27f)*(.6f+.4f*Mathf.Sin(time*28));
                else if(foot)signal=low*.52f+Mathf.Sin(phase*.35f)*.22f;
                else if(boom)signal=.65f*Mathf.Sin(phase)+low*.36f;
                else if(chime)signal=.62f*Mathf.Sin(phase)+.18f*Mathf.Sin(phase*2.01f);
                else if(metal)signal=.24f*Mathf.Sin(time*6.283185f*187)*Mathf.Exp(-time*31)+.19f*Mathf.Sin(time*6.283185f*1249)*Mathf.Exp(-time*45)+.46f*noise*Mathf.Exp(-time*18)+.31f*low;
                else if(ice)signal=.18f*Mathf.Sin(phase*2.71f)+noise*.52f;
                else if(electric)signal=.16f*Mathf.Sign(Mathf.Sin(phase))+noise*.46f;
                else if(fire)signal=.68f*low+.12f*Mathf.Sin(phase);
                else signal=.32f*noise+.34f*low+.15f*Mathf.Sin(phase);
                data[i]=Mathf.Clamp(signal*env,-.85f,.85f);
            }
            var clip=AudioClip.Create("Echoes "+key,n,1,rate,false);clip.SetData(data,0);return clip;
        }
        void OnDestroy(){foreach(var clip in clips.Values)if(clip!=null)Destroy(clip);}
    }
}
