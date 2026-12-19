using UnityEngine;
using UnityEngine.SceneManagement;

namespace DalaRunner {
    public class SceneBootstrap : MonoBehaviour {
        GameUI ui;GameObject preview;CharacterPose pose;float phase;string heroId;bool shop;
        void Awake(){
            Application.targetFrameRate=60;Screen.orientation=ScreenOrientation.Portrait;QualitySettings.vSyncCount=0;
            ProfileStore.Load();GameAudio.Init();
            ui=gameObject.AddComponent<GameUI>();ui.Init(this);
            string name=SceneManager.GetActiveScene().name;
            if(name=="Game"){var game=gameObject.AddComponent<RunnerGame>();game.Init(ui);return;}
            shop=name=="Shop";CreateBackdrop();
            if(name=="Shop")ui.ShowShop();else if(name=="Records"){ShowPreview(false);ui.ShowRecords();}else ui.ShowMenu();
        }
        void CreateBackdrop(){
            ArtLibrary.Lighting();var world=new GameObject("Menu landscape").transform;
            ArtLibrary.Segment(0,world,3);ArtLibrary.Segment(40,world,6);ArtLibrary.Segment(80,world,9);ArtLibrary.DistantLandscape(world);
            if(shop){
                // A camera in front of the model lets players inspect the actual purchased mesh.
                ArtLibrary.CreateCamera("Character preview camera",new Vector3(0,1.65f,5.8f),new Vector3(0,.62f,0),49);
                ArtLibrary.Segment(-40,world,12);var y=ArtLibrary.Spawn("Yurt",world);y.transform.position=new Vector3(5,0,-11);
            }else{
                ArtLibrary.CreateCamera("Menu camera",new Vector3(.45f,1.62f,-5.8f),new Vector3(0,.53f,0),49);
                var gate=ArtLibrary.Spawn("Arch",world);gate.transform.position=new Vector3(0,0,10);
            }
            SetPreview(ProfileStore.Data.Equipped);
        }
        public void SetPreview(string id){
            if(preview!=null&&heroId==id){preview.SetActive(true);return;}
            if(preview!=null){preview.SetActive(false);Destroy(preview);}
            preview=ArtLibrary.Spawn(id);heroId=id;preview.transform.position=new Vector3(0,0,0);preview.transform.rotation=Quaternion.Euler(0,shop?0:163,0);
            pose=preview.AddComponent<CharacterPose>();pose.Bind();pose.Pose(0,false,false,false);
        }
        public void ShowPreview(bool show){if(preview!=null)preview.SetActive(show);}
        void Update(){
            if(pose!=null&&preview!=null&&preview.activeSelf){
                phase+=Time.deltaTime*2.2f;pose.Pose(phase,false,false,false);
                if(shop)preview.transform.rotation=Quaternion.Euler(0,Mathf.Sin(phase*.3f)*22,0);
            }
            if(Input.GetKeyDown(KeyCode.Escape)&&SceneManager.GetActiveScene().name!="Game"&&SceneManager.GetActiveScene().name!="MainMenu")SceneManager.LoadScene("MainMenu");
        }
    }
}
