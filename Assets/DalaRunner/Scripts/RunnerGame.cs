using UnityEngine;
using UnityEngine.SceneManagement;

namespace DalaRunner {
    public enum RunState { Running,Quiz,Paused,Crashed,Finished }
    public partial class RunnerGame : MonoBehaviour {
        public RunnerController Player {get;private set;}
        public RunState State {get;private set;}=RunState.Running;
        public int Coins {get;private set;}
        public int Score=>Mathf.FloorToInt(Distance*2)+Coins*25;
        public float Distance {get;private set;}
        public float Speed {get;private set;}=9.0f;
        public float ShieldRemaining {get;private set;}
        public float MagnetRemaining {get;private set;}
        public bool CanRevive=>!revived&&ProfileStore.Data.Revives>0;
        float time,invincible;bool revived,recorded;TrackSpawner track;Camera cameraRig;GameUI ui;
        GameObject shieldVisual;
        public void Init(GameUI gameUI){
            ui=gameUI;State=RunState.Running;ArtLibrary.Lighting();
            var world=new GameObject("Dala - generated geometry").transform;ArtLibrary.DistantLandscape(world);
            track=new TrackSpawner(world);
            var p=new GameObject("Player");Player=p.AddComponent<RunnerController>();Player.SetHero(ProfileStore.Data.Equipped);
            cameraRig=ArtLibrary.CreateCamera("Runner camera",new Vector3(0,3.5f,-6.4f),new Vector3(0,1.1f,12),58);
            var swipe=gameObject.AddComponent<SwipeInput>();swipe.Received=a=>{if(State==RunState.Running)Player.Move(a);};
            shieldVisual=GameObject.CreatePrimitive(PrimitiveType.Sphere);shieldVisual.name="Tumar protective glow";Destroy(shieldVisual.GetComponent<Collider>());shieldVisual.transform.SetParent(p.transform,false);shieldVisual.transform.localPosition=new Vector3(0,.94f,0);shieldVisual.transform.localScale=new Vector3(1.35f,2.0f,1.2f);
            var mat=new Material(Shader.Find("Standard"));mat.name="Tumar glow";mat.SetFloat("_Mode",3);mat.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.One);mat.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);mat.SetInt("_ZWrite",0);mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");mat.renderQueue=3000;mat.color=new Color(.16f,.82f,.71f,.13f);shieldVisual.GetComponent<Renderer>().sharedMaterial=mat;shieldVisual.SetActive(false);
            ui.ShowGame(this);
        }
        void Update(){
            if(Player==null)return;
            if(Input.GetKeyDown(KeyCode.Escape)){if(State==RunState.Running)Pause();else if(State==RunState.Paused)Resume();}
            if(State!=RunState.Running)return;
            float dt=Mathf.Min(Time.deltaTime,.065f);time+=dt;Distance+=dt*Speed;Speed=9+Mathf.Min(13,time*.10f);
            ShieldRemaining=Mathf.Max(0,ShieldRemaining-dt);MagnetRemaining=Mathf.Max(0,MagnetRemaining-dt);invincible=Mathf.Max(0,invincible-dt);
            Player.Tick(dt,Speed);track.Tick(dt,Speed,time,this);
            if(shieldVisual!=null)shieldVisual.SetActive(ShieldRemaining>0);
            Vector3 pos=cameraRig.transform.position;pos.x=Mathf.Lerp(pos.x,Player.X*.22f,dt*4.5f);cameraRig.transform.position=pos;cameraRig.transform.LookAt(new Vector3(Player.X*.18f,1.0f,13));
            ui.RefreshGame(this);
        }
        public void Collect(ItemKind kind){
            if(kind==ItemKind.Coin){int reward=ProfileStore.CoinValue;Coins+=reward;ProfileStore.Credit(reward);GameAudio.Play("Coin");}
            else if(kind==ItemKind.Magnet){MagnetRemaining=ProfileStore.MagnetSeconds;GameAudio.Play("Power");ui.Toast("Магнит қосылды");}
            else if(kind==ItemKind.Shield){ShieldRemaining=ProfileStore.ShieldSeconds;GameAudio.Play("Power");ui.Toast("Тұмар қосылды");}
        }
        // Return true when this obstacle must be removed.
        public bool Hit(ItemKind kind){
            if(invincible>0)return true;
            bool cleared=(kind==ItemKind.Rock&&Player.JumpHeight>.78f)||(kind==ItemKind.Arch&&Player.Sliding&&Player.JumpHeight<.25f);
            if(cleared)return false;
            if(ShieldRemaining>0){ShieldRemaining=0;invincible=1.5f;GameAudio.Play("Power");ui.Toast("Тұмар қорғады");return true;}
            GameAudio.Play("Hit");GameAudio.Vibrate();
            if(CanRevive){State=RunState.Crashed;ui.ShowCrash(this);}else Finish();
            return true;
        }
        public void Pause(){if(State!=RunState.Running)return;State=RunState.Paused;ProfileStore.Save();ui.ShowPause(this);}
        public void Resume(){if(State!=RunState.Paused)return;State=RunState.Running;ui.CloseModal();}
        public void Revive(){
            if(State!=RunState.Crashed||!CanRevive||!ProfileStore.UseRevive())return;
            revived=true;invincible=2.5f;track.ClearNearPlayer();Player.ResetPose();State=RunState.Running;ui.CloseModal();ui.Toast("Жалғастыр!");
        }
        public void Finish(){
            if(State==RunState.Finished)return;State=RunState.Finished;
            bool best=Score>ProfileStore.Best;
            if(!recorded){ProfileStore.AddRecord(Score,Coins,Mathf.FloorToInt(Distance));recorded=true;}
            ui.RefreshGame(this);ui.ShowResult(this,best);
        }
        public void QuitRun(){
            if(!recorded){ProfileStore.AddRecord(Score,Coins,Mathf.FloorToInt(Distance));recorded=true;}ProfileStore.Save();SceneManager.LoadScene("MainMenu");
        }
        public void RestartRun(){if(!recorded){ProfileStore.AddRecord(Score,Coins,Mathf.FloorToInt(Distance));recorded=true;}ProfileStore.Save();SceneManager.LoadScene("Game");}
        void OnApplicationPause(bool paused){if(paused){ProfileStore.Save();if(State==RunState.Running&&ui!=null)Pause();}}
        void OnApplicationQuit(){ProfileStore.Save();}
    }
}
