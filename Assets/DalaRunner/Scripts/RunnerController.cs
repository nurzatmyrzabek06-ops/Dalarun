using UnityEngine;

namespace DalaRunner {
    public class RunnerController : MonoBehaviour {
        public const float LaneWidth=2.65f;
        public int Lane {get;private set;}
        public float JumpHeight {get;private set;}
        public bool Sliding=>slide>0;
        public float X=>transform.position.x;
        float velocity,slide,phase;GameObject model;CharacterPose pose;
        public void SetHero(string id){
            if(model!=null){model.SetActive(false);Destroy(model);}
            model=ArtLibrary.Spawn(id,transform);model.transform.localPosition=Vector3.zero;
            pose=model.AddComponent<CharacterPose>();pose.Bind();
        }
        public void Move(MoveAction action){
            if(action==MoveAction.Left)Lane=Mathf.Max(-1,Lane-1);
            if(action==MoveAction.Right)Lane=Mathf.Min(1,Lane+1);
            if(action==MoveAction.Jump&&JumpHeight<=.02f&&!Sliding){velocity=7.3f;JumpHeight=.025f;GameAudio.Play("Jump");}
            if(action==MoveAction.Slide){slide=.88f;if(JumpHeight>.02f)velocity=-12;GameAudio.Play("Slide");}
        }
        public void Tick(float dt,float speed){
            slide=Mathf.Max(0,slide-dt);
            if(JumpHeight>0||velocity>0){velocity-=17.5f*dt;JumpHeight=Mathf.Max(0,JumpHeight+velocity*dt);if(JumpHeight==0)velocity=0;}
            float x=Mathf.MoveTowards(transform.position.x,Lane*LaneWidth,dt*13.0f);
            transform.position=new Vector3(x,JumpHeight,0);
            phase+=dt*(8.4f+speed*.62f);if(pose!=null){pose.Pose(phase,true,JumpHeight>.08f,Sliding);model.transform.localPosition=new Vector3(0,Sliding?-.48f:0,0);}
        }
        public bool NearLane(int lane)=>Mathf.Abs(X-lane*LaneWidth)<LaneWidth*.48f;
        public void ResetPose(){velocity=slide=JumpHeight=0;Lane=0;transform.position=Vector3.zero;}
    }
}
