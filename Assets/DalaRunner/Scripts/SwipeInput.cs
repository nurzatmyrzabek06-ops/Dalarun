using UnityEngine;
using UnityEngine.EventSystems;

namespace DalaRunner {
    public enum MoveAction { Left,Right,Jump,Slide }
    public class SwipeInput : MonoBehaviour {
        public System.Action<MoveAction> Received;
        Vector2 begin; int finger=-1; bool mouseActive,sent;
        void Down(Vector2 p){begin=p;sent=false;}
        void Move(Vector2 p){
            if(sent)return;Vector2 d=p-begin;float min=Mathf.Max(24,Screen.width*.075f);
            if(d.sqrMagnitude<min*min)return;
            sent=true;Received?.Invoke(Mathf.Abs(d.x)>Mathf.Abs(d.y)?(d.x>0?MoveAction.Right:MoveAction.Left):(d.y>0?MoveAction.Jump:MoveAction.Slide));
        }
        void Update(){
            if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))Received?.Invoke(MoveAction.Left);
            if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))Received?.Invoke(MoveAction.Right);
            if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)||Input.GetKeyDown(KeyCode.Space))Received?.Invoke(MoveAction.Jump);
            if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))Received?.Invoke(MoveAction.Slide);
            if(Input.touchCount>0){
                for(int i=0;i<Input.touchCount;i++){Touch t=Input.GetTouch(i);
                    if(t.phase==TouchPhase.Began&&finger<0){if(EventSystem.current!=null&&EventSystem.current.IsPointerOverGameObject(t.fingerId))continue;finger=t.fingerId;Down(t.position);}
                    if(t.fingerId!=finger)continue;
                    if(t.phase==TouchPhase.Moved||t.phase==TouchPhase.Ended)Move(t.position);
                    if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)finger=-1;
                }return;
            }
#if UNITY_EDITOR || UNITY_STANDALONE
            if(Input.GetMouseButtonDown(0)&&!(EventSystem.current!=null&&EventSystem.current.IsPointerOverGameObject())){mouseActive=true;Down(Input.mousePosition);}
            if(mouseActive&&Input.GetMouseButton(0))Move(Input.mousePosition);
            if(Input.GetMouseButtonUp(0)){if(mouseActive)Move(Input.mousePosition);mouseActive=false;}
#endif
        }
    }
}
