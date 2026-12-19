using System;
using System.Collections.Generic;
using UnityEngine;
namespace DalaRunner {
    public static class GameAudio {
        static AudioSource source;static readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
        public static void Init(){
            if(source!=null)return;GameObject o=new GameObject("Dala audio");source=o.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=.55f;UnityEngine.Object.DontDestroyOnLoad(o);
        }
        static AudioClip Make(string type){
            int rate=22050;float duration=type=="Hit" ? .38f:type=="Coin" ? .19f:.25f;int size=(int)(duration*rate);float[] data=new float[size];var rand=new System.Random(918);
            for(int i=0;i<size;i++){float t=i/(float)rate;float envelope=Mathf.Min(1,t/.006f)*Mathf.Exp(-t*(type=="Hit"?12:18));float a;
                if(type=="Coin")a=Mathf.Sin(2*Mathf.PI*990*t)*.52f+Mathf.Sin(2*Mathf.PI*1490*t)*.32f;
                else if(type=="Power")a=Mathf.Sin(2*Mathf.PI*(390+800*t)*t)*.5f+Mathf.Sin(2*Mathf.PI*(620+600*t)*t)*.2f;
                else if(type=="Hit")a=((float)rand.NextDouble()*2-1)*.45f+Mathf.Sin(2*Mathf.PI*84*t)*.35f;
                else a=Mathf.Sin(2*Mathf.PI*(type=="Jump"?230+500*t:300-450*t)*t)*.32f+((float)rand.NextDouble()*2-1)*.1f;
                data[i]=a*envelope;
            }
            var clip=AudioClip.Create(type,size,1,rate,false);clip.SetData(data,0);return clip;
        }
        public static void Play(string type){
            if(!ProfileStore.Data.Sound)return;Init();if(!clips.TryGetValue(type,out var clip)){clip=Make(type);clips[type]=clip;}source.PlayOneShot(clip);
        }
        public static void Vibrate(){
#if UNITY_ANDROID || UNITY_IOS
            if(ProfileStore.Data.Vibration)Handheld.Vibrate();
#endif
        }
    }
}
