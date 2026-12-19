using System.Collections.Generic;
using UnityEngine;

namespace DalaRunner {
    public class CharacterPose : MonoBehaviour {
        readonly Dictionary<string,Transform> joints=new Dictionary<string,Transform>();
        readonly Dictionary<string,Quaternion> bind=new Dictionary<string,Quaternion>();
        public void Bind(){
            foreach(Transform t in GetComponentsInChildren<Transform>(true)){
                if(!t.name.StartsWith("Rig_"))continue;
                string n=t.name.Split('.')[0];if(!joints.ContainsKey(n)){joints[n]=t;bind[n]=t.localRotation;}
            }
        }
        void Joint(string n,float x,float y=0,float z=0){if(joints.TryGetValue(n,out var t))t.localRotation=bind[n]*Quaternion.Euler(x,y,z);}
        public void Pose(float phase,bool running,bool jumping,bool sliding){
            float a=running?Mathf.Sin(phase):Mathf.Sin(phase*.35f)*.10f;
            Joint("Rig_Torso",sliding?62:running?-7:-2,0,running?2*a:0);
            Joint("Rig_ThighL",sliding?-63:jumping?-32:44*a);Joint("Rig_ThighR",sliding?-65:jumping?12:-44*a);
            Joint("Rig_ShinL",sliding?85:jumping?50:Mathf.Max(0,-a)*65);Joint("Rig_ShinR",sliding?85:jumping?21:Mathf.Max(0,a)*65);
            Joint("Rig_FootL",-Mathf.Max(0,-a)*15);Joint("Rig_FootR",-Mathf.Max(0,a)*15);
            Joint("Rig_UpperArmL",sliding?-20:jumping?-35:-38*a,0,-9);Joint("Rig_UpperArmR",sliding?-20:jumping?25:38*a,0,9);
            Joint("Rig_ForearmL",-36-Mathf.Max(0,a)*24);Joint("Rig_ForearmR",-36-Mathf.Max(0,-a)*24);Joint("Rig_Head",sliding?-22:5);
        }
    }
}
