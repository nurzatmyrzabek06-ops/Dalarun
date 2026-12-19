using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DalaRunner
{
    // All artwork lives in Resources/Dala and is included in the build.
    // Material name mapping keeps the FBX editable independently of its source .blend.
    public static class ArtLibrary
    {
        static readonly Dictionary<string,Material> materials = new Dictionary<string,Material>();
        static readonly Dictionary<string,GameObject> models = new Dictionary<string,GameObject>();
        static readonly string[] maps={"Stone","Sandstone","Path","Grass","Wood","DarkWood","Canvas","Teal","Indigo","Wine","Cream","Leather","Fur","Rug"};
        static Color C(float r,float g,float b)=>new Color(r,g,b);
        static Color Tint(string id) {
            switch(id){case "Gold":return C(.83f,.48f,.105f);case "Brass":return C(.51f,.29f,.08f);
                case "Iron":return C(.22f,.23f,.24f);case "Tile":return C(.035f,.30f,.27f);
                case "RedEnamel":return C(.56f,.05f,.03f);case "Skin":return C(.62f,.39f,.26f);case "SkinLight":return C(.76f,.52f,.35f);
                case "Hair":return C(.055f,.036f,.026f);case "Eye":return C(.06f,.04f,.024f);case "EyeWhite":return C(.89f,.85f,.77f);
                case "Mountain":return C(.29f,.34f,.33f);case "Snow":return C(.82f,.87f,.88f);case "GrassBlade":return C(.33f,.39f,.15f);
                case "Ivory":return C(.83f,.72f,.52f);default:return Color.white;}
        }
        public static Material MaterialFor(string id){
            if(id.StartsWith("DR_"))id=id.Substring(3);
            var saved=Resources.Load<Material>("Dala/Materials/DR_"+id);
            if(saved!=null)return saved;
            if(materials.TryGetValue(id,out var material)&&material!=null)return material;
            Shader shader=Shader.Find("Standard")??Shader.Find("Diffuse");
            material=new Material(shader){name="DR_"+id,color=Tint(id),enableInstancing=true};
            bool map=Array.IndexOf(maps,id)>=0;
            if(map||id=="Mountain"){
                string texId=id=="Mountain"?"Stone":id; if(id=="Mountain")material.color=new Color(.78f,.85f,.84f);
                material.mainTexture=Resources.Load<Texture2D>("Dala/Textures/"+texId);
                Texture2D normal=Resources.Load<Texture2D>("Dala/Textures/"+texId+"_N");
                if(normal!=null&&material.HasProperty("_BumpMap")){material.SetTexture("_BumpMap",normal);material.SetFloat("_BumpScale",.28f);material.EnableKeyword("_NORMALMAP");}
            }
            if(material.HasProperty("_Metallic")){float metal=id=="Gold" ? .78f:id=="Brass" ? .64f:id=="Iron" ? .60f:id=="Tile" ? .14f:0f;material.SetFloat("_Metallic",metal);material.SetFloat("_Glossiness",metal>.4f ? .68f:id=="Tile" ? .55f:.22f);}
            materials[id]=material;return material;
        }
        public static GameObject Spawn(string model,Transform parent=null){
            if(!models.TryGetValue(model,out var asset)||asset==null){asset=Resources.Load<GameObject>("Dala/Prefabs/"+model);if(asset==null)asset=Resources.Load<GameObject>("Dala/Models/"+model);models[model]=asset;}
            if(asset==null){Debug.LogError("Missing Dala model: "+model);var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=model+" (missing asset)";g.transform.SetParent(parent,false);return g;}
            var result=UnityEngine.Object.Instantiate(asset,parent,false);result.name=model;
            ApplyMaterials(result);return result;
        }
        public static void ApplyMaterials(GameObject result) {
            foreach(Renderer renderer in result.GetComponentsInChildren<Renderer>(true)){
                Material[] shared=renderer.sharedMaterials;
                for(int i=0;i<shared.Length;i++){
                    string n=shared[i]!=null?shared[i].name:"Stone";int ix=n.IndexOf("DR_",StringComparison.Ordinal);
                    if(ix>=0){n=n.Substring(ix+3).Replace(" (Instance)","").Trim();int dot=n.IndexOf('.');if(dot>=0)n=n.Substring(0,dot);shared[i]=MaterialFor(n);}
                    else if(Array.IndexOf(maps,n)>=0)shared[i]=MaterialFor(n);
                }
                renderer.sharedMaterials=shared;
                renderer.shadowCastingMode=ShadowCastingMode.On;renderer.receiveShadows=true;
            }
        }
        public static GameObject Ground(string name,float width,float length,float y,Material material,Vector2 tile,Transform parent){
            var obj=new GameObject(name);obj.transform.SetParent(parent,false);obj.transform.localPosition=new Vector3(0,y,0);
            Mesh mesh=new Mesh{name=name};
            mesh.vertices=new[]{new Vector3(-width/2,0,-length/2),new Vector3(-width/2,0,length/2),new Vector3(width/2,0,length/2),new Vector3(width/2,0,-length/2)};
            mesh.uv=new[]{Vector2.zero,new Vector2(0,tile.y),tile,new Vector2(tile.x,0)};mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateNormals();mesh.RecalculateBounds();
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=material;return obj;
        }
        public static Camera CreateCamera(string name,Vector3 pos,Vector3 look,float fov){
            var go=new GameObject(name);go.tag="MainCamera";Camera cam=go.AddComponent<Camera>();cam.transform.position=pos;cam.transform.LookAt(look);cam.fieldOfView=fov;cam.nearClipPlane=.1f;cam.farClipPlane=280;cam.clearFlags=CameraClearFlags.Skybox;go.AddComponent<AudioListener>();return cam;
        }
        public static void Lighting(){
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=C(.69f,.75f,.80f);RenderSettings.ambientEquatorColor=C(.53f,.50f,.39f);RenderSettings.ambientGroundColor=C(.27f,.25f,.19f);
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=C(.70f,.75f,.73f);RenderSettings.fogStartDistance=70;RenderSettings.fogEndDistance=210;
            Shader skyShader=Shader.Find("Skybox/Procedural");if(skyShader!=null){var sky=new Material(skyShader);sky.SetColor("_SkyTint",C(.58f,.69f,.78f));sky.SetColor("_GroundColor",C(.63f,.59f,.47f));sky.SetFloat("_AtmosphereThickness",.9f);sky.SetFloat("_SunSize",.03f);sky.SetFloat("_Exposure",1.15f);RenderSettings.skybox=sky;}
            var sun=new GameObject("Sun - evening");var light=sun.AddComponent<Light>();light.type=LightType.Directional;light.color=C(1,.89f,.70f);light.intensity=1.32f;light.shadows=LightShadows.Soft;light.shadowStrength=.82f;sun.transform.rotation=Quaternion.Euler(42,-37,0);RenderSettings.sun=light;
            QualitySettings.shadowDistance=42;QualitySettings.shadowResolution=ShadowResolution.Medium;
        }
        public static void DistantLandscape(Transform parent){
            var mt=Spawn("Mountains",parent);mt.transform.position=new Vector3(0,-.4f,140);mt.transform.localScale=new Vector3(1.7f,1.5f,1.7f);
            var left=Spawn("Mountains",parent);left.transform.position=new Vector3(-115,0,121);left.transform.localRotation=Quaternion.Euler(0,-12,0);left.transform.localScale=Vector3.one*1.35f;
            var right=Spawn("Mountains",parent);right.transform.position=new Vector3(115,0,130);right.transform.localRotation=Quaternion.Euler(0,12,0);right.transform.localScale=Vector3.one*1.35f;
        }
        public static Transform Segment(float z,Transform parent,int seed){
            var root=new GameObject("Steppe section");root.transform.SetParent(parent,false);root.transform.localPosition=new Vector3(0,0,z);
            Ground("Steppe soil",65,40,-.045f,MaterialFor("Grass"),new Vector2(19,12),root.transform);
            Ground("Packed dirt trail",8.5f,40,0,MaterialFor("Path"),new Vector2(3,14),root.transform);
            var random=new System.Random(seed);
            for(int i=0;i<20;i++){
                float side=random.Next(2)==0?-1:1;var g=Spawn("GrassTuft",root.transform);g.transform.localPosition=new Vector3(side*(4.5f+(float)random.NextDouble()*9f),-.01f,(float)random.NextDouble()*39-19.5f);
                g.transform.localRotation=Quaternion.Euler(0,(float)random.NextDouble()*360,0);g.transform.localScale=Vector3.one*(.65f+(float)random.NextDouble()*.7f);
                // Grass has very small triangles; turn off costly per-blade shadows.
                foreach(var renderer in g.GetComponentsInChildren<Renderer>())renderer.shadowCastingMode=ShadowCastingMode.Off;
            }
            for(int i=0;i<2;i++){
                var rock=Spawn("Rock",root.transform);rock.transform.localPosition=new Vector3((i==0?-1:1)*(5.8f+(float)random.NextDouble()*6f),0,(float)random.NextDouble()*35-17.5f);
                rock.transform.localScale=Vector3.one*(.20f+(float)random.NextDouble()*.13f);rock.transform.localRotation=Quaternion.Euler(0,(float)random.NextDouble()*360,0);
            }
            float sideA=seed%2==0?1:-1;
            void Place(string id,float x,float depth,float angle,float scale=1f){
                var t=Spawn(id,root.transform).transform;t.localPosition=new Vector3(x,0,depth);
                t.localRotation=Quaternion.Euler(0,angle,0);t.localScale*=scale;
            }
            Place("Horse",sideA*7,12,sideA*28);
            Place("Cow",-sideA*8,-6,sideA*154);
            Place("Sheep",-sideA*6.3f,14,12);
            Place("Sheep",-sideA*7.9f,16,145,.88f);
            for(int k=0;k<3;k++)Place("Fence",sideA*5.5f,-10+k*4,90);
            if(seed%2==1){var yurt=Spawn("Yurt",root.transform);yurt.transform.localPosition=new Vector3(seed%2==0?-10:11,0,8);yurt.transform.localRotation=Quaternion.Euler(0,seed%2==0?25:-30,0);yurt.transform.localScale=Vector3.one*1.2f;}
            return root.transform;
        }
    }
}
