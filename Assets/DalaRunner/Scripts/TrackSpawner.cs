using System;
using System.Collections.Generic;
using UnityEngine;

namespace DalaRunner {
    public enum ItemKind { Coin,Rock,Cart,Arch,Magnet,Shield,Sign }
    public class TrackItem {
        public ItemKind Kind;public int Lane;public GameObject Object;public float Z,BaseY,Phase;public bool Tested;
    }
    public class TrackSpawner {
        readonly Transform root;readonly List<Transform> segments=new List<Transform>();readonly List<TrackItem> active=new List<TrackItem>();
        readonly Dictionary<ItemKind,Stack<GameObject>> pool=new Dictionary<ItemKind,Stack<GameObject>>();
        readonly System.Random random;float rowDistance;int row;
        public IReadOnlyList<TrackItem> Active=>active;
        public TrackSpawner(Transform parent,int seed=0){
            root=parent;random=new System.Random(seed==0?Environment.TickCount:seed);
            for(int i=0;i<5;i++)segments.Add(ArtLibrary.Segment(i*40-15,parent,i+1));
            foreach(ItemKind k in Enum.GetValues(typeof(ItemKind)))pool[k]=new Stack<GameObject>();
            // Early coin trail teaches movement; first hazard gives ample reaction time.
            for(int i=0;i<5;i++)Spawn(ItemKind.Coin,0,12+i*3.1f);
            Spawn(ItemKind.Rock,0,34);for(int i=0;i<4;i++)Spawn(ItemKind.Coin,-1,36+i*3);
            Spawn(ItemKind.Shield,1,49);Spawn(ItemKind.Sign,0,28);rowDistance=105;row=0;
            for(int i=0;i<3;i++)SpawnRow(63+i*21,9);
        }
        public void Spawn(ItemKind kind,int lane,float z){
            GameObject go=pool[kind].Count>0?pool[kind].Pop():ArtLibrary.Spawn(kind.ToString(),root);
            go.SetActive(true);go.transform.localRotation=Quaternion.identity;
            float y=kind==ItemKind.Coin ? .76f:kind==ItemKind.Shield||kind==ItemKind.Magnet ? .66f:0;
            go.transform.localPosition=new Vector3(lane*RunnerController.LaneWidth,y,z);
            float scale=kind==ItemKind.Coin ? .86f:kind==ItemKind.Magnet||kind==ItemKind.Shield?1.15f:1;
            go.transform.localScale=Vector3.one*scale;active.Add(new TrackItem{Kind=kind,Lane=lane,Z=z,Object=go,BaseY=y,Phase=(float)random.NextDouble()*6.28f});
        }
        public static bool IsHazard(ItemKind kind)=>kind==ItemKind.Rock||kind==ItemKind.Cart||kind==ItemKind.Arch;
        void Recycle(int index){
            TrackItem item=active[index];item.Object.SetActive(false);pool[item.Kind].Push(item.Object);active.RemoveAt(index);
        }
        void SpawnRow(float z,float speed){
            row++;int safe=random.Next(-1,2);var blocked=new List<int>();for(int l=-1;l<=1;l++)if(l!=safe)blocked.Add(l);
            int first=blocked[random.Next(0,2)];Spawn((ItemKind)(1+random.Next(0,3)),first,z);
            if(row>4&&random.NextDouble()<Mathf.Min(.57f,.15f+speed*.012f))Spawn((ItemKind)(1+random.Next(0,3)),blocked[0]==first?blocked[1]:blocked[0],z);
            for(int i=0;i<4;i++)Spawn(ItemKind.Coin,safe,z-5+i*3.0f);
            if(row%2==1)Spawn(ItemKind.Sign,safe,z+10);else Spawn(row%4==0?ItemKind.Shield:ItemKind.Magnet,safe,z+10);
        }
        // Fixed player at z=0; sweeping previous to next position prevents tunnelling.
        public void Tick(float dt,float speed,float time,RunnerGame game){
            float amount=dt*speed;
            for(int i=0;i<segments.Count;i++){
                Transform seg=segments[i];seg.localPosition-=Vector3.forward*amount;
                if(seg.localPosition.z<-45){float far=float.MinValue;foreach(var t in segments)far=Mathf.Max(far,t.localPosition.z);seg.localPosition=new Vector3(0,0,far+40);}
            }
            rowDistance-=amount;
            if(rowDistance<88){rowDistance+=Mathf.Max(22,speed*1.55f);SpawnRow(rowDistance,speed);}
            bool ask=false;
            for(int i=active.Count-1;i>=0;i--){
                TrackItem item=active[i];float previous=item.Z;item.Z-=amount;Vector3 p=item.Object.transform.localPosition;
                p.z=item.Z;
                if(!IsHazard(item.Kind)){p.y=item.BaseY+Mathf.Sin(time*3+item.Phase)*.12f;if(item.Kind!=ItemKind.Sign)item.Object.transform.Rotate(0,dt*(item.Kind==ItemKind.Coin?125:65),0,Space.World);}
                item.Object.transform.localPosition=p;
                if(item.Kind==ItemKind.Coin&&game.MagnetRemaining>0&&item.Z<=7&&item.Z>=-1.2f){game.Collect(item.Kind);Recycle(i);continue;}
                float contact=item.Kind==ItemKind.Cart ? .85f:item.Kind==ItemKind.Rock ? .58f:item.Kind==ItemKind.Arch ? .25f:0;
                if(!item.Tested&&previous>=contact&&item.Z<=contact){
                    item.Tested=true;
                    if(game.Player.NearLane(item.Lane)){
                        if(item.Kind==ItemKind.Sign){ask=true;Recycle(i);continue;}
                        if(IsHazard(item.Kind)){
                            if(game.Hit(item.Kind)){Recycle(i);if(game.State!=RunState.Running)return;continue;}
                        }else{game.Collect(item.Kind);Recycle(i);continue;}
                    }
                }
                if(item.Z<-12)Recycle(i);
            }
            if(ask)game.Ask();
        }
        public void ClearNearPlayer(){for(int i=active.Count-1;i>=0;i--)if(IsHazard(active[i].Kind)&&active[i].Z<20)Recycle(i);}
    }
}
