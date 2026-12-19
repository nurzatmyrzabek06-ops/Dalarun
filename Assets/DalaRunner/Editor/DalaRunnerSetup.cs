#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

namespace DalaRunner.Editor {
    // No paid asset store plugins are necessary. Model/normal import is automatic.
    public class DalaAssetImporter : AssetPostprocessor {
        void OnPreprocessTexture(){
            if(!assetPath.StartsWith("Assets/Resources/Dala/Textures/"))return;
            var t=(TextureImporter)assetImporter;t.maxTextureSize=512;t.mipmapEnabled=true;t.wrapMode=TextureWrapMode.Repeat;
            t.filterMode=FilterMode.Bilinear;t.anisoLevel=2;t.textureCompression=TextureImporterCompression.Compressed;
            if(assetPath.EndsWith("_N.png")){t.textureType=TextureImporterType.NormalMap;t.sRGBTexture=false;}
            else{t.textureType=TextureImporterType.Default;t.sRGBTexture=true;}
        }
        void OnPreprocessModel(){
            if(!assetPath.StartsWith("Assets/Resources/Dala/Models/"))return;
            var m=(ModelImporter)assetImporter;m.globalScale=1;m.useFileScale=true;m.importCameras=false;m.importLights=false;m.importAnimation=false;
            m.importBlendShapes=false;m.isReadable=false;m.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;m.meshCompression=ModelImporterMeshCompression.Low;m.preserveHierarchy=true;
        }
    }
    public static class DalaRunnerSetup {
        static readonly string[] Scenes={"MainMenu","Shop","Records","Game"};
        static readonly string[] Models={"Erzhan","Aiganym","Batyr","Rock","Cart","Arch","Coin","Shield","Magnet","Yurt","GrassTuft","Mountains","Altyn","Arlan","Horse","Cow","Sheep","Fence","Sign"};
        const string SceneDir="Assets/DalaRunner/Scenes";
        const string PrefabDir="Assets/Resources/Dala/Prefabs";
        const string MaterialDir="Assets/Resources/Dala/Materials";
        static readonly string[] MaterialNames={"Stone","Sandstone","Path","Grass","Wood","DarkWood","Canvas","Teal","Indigo","Wine","Cream","Leather","Fur","Rug","Gold","Brass","Iron","Skin","SkinLight","Hair","Eye","EyeWhite","Tile","RedEnamel","Ivory","Mountain","Snow","GrassBlade"};
        static void CreateMaterials(){
            Directory.CreateDirectory(MaterialDir);AssetDatabase.Refresh();
            foreach(string name in MaterialNames){
                string path=MaterialDir+"/DR_"+name+".mat";
                if(AssetDatabase.LoadAssetAtPath<Material>(path)==null){var m=new Material(ArtLibrary.MaterialFor(name)){name="DR_"+name};AssetDatabase.CreateAsset(m,path);}
            }
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Dala Runner/1. Configure project and scenes")]
        public static void Configure(){
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            PlayerSettings.companyName="Dala Studio";PlayerSettings.productName="Dala Runner";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"kz.dalarunner.runner");
            PlayerSettings.bundleVersion="1.1.0";PlayerSettings.Android.bundleVersionCode=2;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.colorSpace=ColorSpace.Linear;
            AssetDatabase.Refresh();
            foreach(string id in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/Dala/Textures"}))
                AssetDatabase.ImportAsset(AssetDatabase.GUIDToAssetPath(id),ImportAssetOptions.ForceUpdate);
            CreateMaterials();
            Directory.CreateDirectory(SceneDir);
            foreach(string n in Scenes){
                string p=SceneDir+"/"+n+".unity";
                if(File.Exists(p))continue;
                var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("Dala Scene Bootstrap").AddComponent<SceneBootstrap>();EditorSceneManager.SaveScene(s,p);
            }
            EditorBuildSettings.scenes=Scenes.Select(n=>new EditorBuildSettingsScene(SceneDir+"/"+n+".unity",true)).ToArray();
            AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(SceneDir+"/MainMenu.unity");
            Debug.Log("Dala Runner: project configured. Press Play. Use menu item 2 for editable model prefabs.");
        }
        [MenuItem("Dala Runner/2. Create editable 3D prefabs and art scene")]
        public static void MakePrefabs(){
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(Directory.Exists(PrefabDir)&&Directory.GetFiles(PrefabDir,"*.prefab").Length>0&&!EditorUtility.DisplayDialog("Refresh prefabs","Overwrite existing prefabs from their original FBX?","Refresh","Cancel"))return;
            Directory.CreateDirectory(PrefabDir);CreateMaterials();
            AssetDatabase.Refresh();
            // Export persistent material copies, so artists can edit them in Inspector.
            var map=new System.Collections.Generic.Dictionary<string,Material>();
            foreach(string name in Models){
                GameObject o=Object.Instantiate(Resources.Load<GameObject>("Dala/Models/"+name));o.name=name;ArtLibrary.ApplyMaterials(o);
                foreach(Renderer r in o.GetComponentsInChildren<Renderer>(true)){
                    Material[] ms=r.sharedMaterials;
                    for(int i=0;i<ms.Length;i++){
                        if(ms[i]==null)continue;string n=ms[i].name;
                        if(!map.TryGetValue(n,out var m)){
                            string p=MaterialDir+"/"+n+".mat";m=AssetDatabase.LoadAssetAtPath<Material>(p);
                            if(m==null){m=new Material(ms[i]);AssetDatabase.CreateAsset(m,p);}map[n]=m;
                        }
                        ms[i]=m;
                    }r.sharedMaterials=ms;
                }
                PrefabUtility.SaveAsPrefabAsset(o,PrefabDir+"/"+name+".prefab");Object.DestroyImmediate(o);
            }
            // ArtPreview is an editable scene, excluded from production Build Profiles.
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var light=new GameObject("Directional Light").AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.3f;light.color=new Color(1,.89f,.73f);light.transform.rotation=Quaternion.Euler(42,-37,0);light.shadows=LightShadows.Soft;
            RenderSettings.ambientLight=new Color(.56f,.62f,.65f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.7f,.75f,.73f);RenderSettings.fogStartDistance=70;RenderSettings.fogEndDistance=210;RenderSettings.fogMode=FogMode.Linear;
            var cam=new GameObject("Art Preview Camera").AddComponent<Camera>();cam.tag="MainCamera";cam.transform.position=new Vector3(0,3.4f,-6.2f);cam.transform.LookAt(new Vector3(0,1.2f,11));cam.fieldOfView=58;
            string[] modelNames={"Erzhan","Aiganym","Batyr","Cart","Rock","Arch","Coin","Shield","Magnet","Yurt","GrassTuft","Mountains"};
            Vector3[] positions={new Vector3(0,0,0),new Vector3(-2.4f,0,1),new Vector3(2.4f,0,1),new Vector3(-2.65f,0,13),new Vector3(0,0,18),new Vector3(2.65f,0,24),new Vector3(2.65f,.7f,7),new Vector3(-2.65f,.7f,8),new Vector3(0,.7f,10),new Vector3(-9,0,19),new Vector3(5,0,10),new Vector3(0,0,90)};
            for(int i=0;i<modelNames.Length;i++){
                var asset=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabDir+"/"+modelNames[i]+".prefab");
                var obj=(GameObject)PrefabUtility.InstantiatePrefab(asset);obj.transform.position=positions[i];if(modelNames[i]=="Mountains")obj.transform.localScale=Vector3.one*1.5f;
            }
            var floor=GameObject.CreatePrimitive(PrimitiveType.Plane);floor.name="Steppe ground";floor.transform.position=new Vector3(0,-.05f,25);floor.transform.localScale=new Vector3(7,1,9);
            var path=GameObject.CreatePrimitive(PrimitiveType.Plane);path.name="Dirt path";path.transform.position=new Vector3(0,0,25);path.transform.localScale=new Vector3(.85f,1,9);
            foreach(string materialName in new[]{"Grass","Path"}){
                string file=MaterialDir+"/DR_"+materialName+".mat";
                var groundMaterial=AssetDatabase.LoadAssetAtPath<Material>(file);
                if(groundMaterial==null){groundMaterial=new Material(ArtLibrary.MaterialFor(materialName));AssetDatabase.CreateAsset(groundMaterial,file);}
                var previewGround=new Material(groundMaterial);
                string previewPath="Assets/DalaRunner/DR_"+materialName+"_Preview.mat";
                var existing=AssetDatabase.LoadAssetAtPath<Material>(previewPath);
                if(existing!=null){Object.DestroyImmediate(previewGround);previewGround=existing;}else AssetDatabase.CreateAsset(previewGround,previewPath);
                if(materialName=="Grass"){previewGround.mainTextureScale=new Vector2(19,25);floor.GetComponent<Renderer>().sharedMaterial=previewGround;}
                else{previewGround.mainTextureScale=new Vector2(3,30);path.GetComponent<Renderer>().sharedMaterial=previewGround;}
            }
            EditorSceneManager.SaveScene(scene,SceneDir+"/ArtPreview.unity");AssetDatabase.SaveAssets();
            Debug.Log("Editable prefabs and ArtPreview created. Gameplay scenes are constructed by SceneBootstrap from the Resources art.");
        }
        [MenuItem("Dala Runner/3. Open Main Menu")]
        static void OpenMain(){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(SceneDir+"/MainMenu.unity");}
        [MenuItem("Dala Runner/4. Test profile and scene configuration")]
        public static void Validate(){
            foreach(string n in Models)if(Resources.Load<GameObject>("Dala/Models/"+n)==null)throw new System.Exception("Missing model "+n);
            foreach(string n in Scenes)if(!File.Exists(SceneDir+"/"+n+".unity"))throw new System.Exception("Missing scene "+n);
            if(Catalog.Cost(Upgrade.Magnet,0)!=150||Catalog.Cost(Upgrade.Coins,3)!=0)throw new System.Exception("Catalog mismatch");
            foreach(var hero in Catalog.Heroes)if(Resources.Load<GameObject>("Dala/Models/"+hero.Id)==null)throw new System.Exception("Hero asset missing");
            var test=new Profile{Wallet=1000};
            if(!EconomyRules.BuyHero(test,"Aiganym",out _)||test.Wallet!=650||test.Equipped!="Aiganym")throw new System.Exception("Hero purchase");
            if(EconomyRules.BuyHero(test,"Batyr",out _)||test.Wallet!=650)throw new System.Exception("Insufficient funds");
            if(!EconomyRules.BuyHero(test,"Aiganym",out _)||test.Wallet!=650)throw new System.Exception("Equip without duplicate charge");
            if(!EconomyRules.BuyUpgrade(test,Upgrade.Magnet,out _)||test.MagnetLevel!=1||test.Wallet!=500)throw new System.Exception("Upgrade purchase");
            if(!EconomyRules.BuyUpgrade(test,Upgrade.Revive,out _)||test.Wallet!=380||!EconomyRules.ConsumeRevive(test)||test.Revives!=0)throw new System.Exception("Revive");
            for(int i=0;i<14;i++)EconomyRules.Record(test,i*10,i,i*2);
            if(test.Records.Count!=10||test.Records[0].Score!=130)throw new System.Exception("Leaderboard");
            Debug.Log("Dala Runner resource, catalog, in-memory economy and leaderboard validation passed. Real save was not modified. Test actual gameplay in Play Mode.");
        }
        [MenuItem("Dala Runner/5. Build Android APK")]
        public static void BuildAndroid(){
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android){EditorUtility.DisplayDialog("Android platform","Install Android Build Support, then switch to Android in File > Build Profiles.","OK");return;}
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;Configure();Validate();EditorUserBuildSettings.buildAppBundle=false;Directory.CreateDirectory("Builds");
            var options=new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName="Builds/DalaRunner.apk",target=BuildTarget.Android,options=BuildOptions.Development};
            var report=BuildPipeline.BuildPlayer(options);Debug.Log("APK build: "+report.summary.result+" | "+report.summary.outputPath);
        }
    }
}
#endif
