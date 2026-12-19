using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

namespace DalaRunner {
 public partial class RunnerGame {
    readonly List<string> bag=new List<string>();
    int asked;
    public void Ask(){
        if(State!=RunState.Running)return;
        State=RunState.Quiz;
        int tier=Math.Min(2,asked/3);
        if(asked==3||asked==6)bag.Clear();
        if(bag.Count==0){
            foreach(var line in Resources.Load<TextAsset>("Dala/Questions").text.Split('\n'))
                if(line.StartsWith(tier+"|"))bag.Add(line.Trim());
        }
        int index=UnityEngine.Random.Range(0,bag.Count);
        string[] question=bag[index].Split('|');bag.RemoveAt(index);
        asked++;
        ui.Question(question,tier,amount=>{
            if(State!=RunState.Quiz)return;
            if(amount>0){Coins+=amount;ProfileStore.Credit(amount);GameAudio.Play("Power");}
            ui.RefreshGame(this);
        },()=>{State=RunState.Running;invincible=Mathf.Max(invincible,.7f);});
    }
 }
 public partial class GameUI {
    public void Question(string[] q,int tier,Action<int> award,Action resume){
        int reward=25*(tier+1);
        var card=Modal(new[]{"Бастапқы","Орташа","Күрделі"}[tier]+"  ·  "+reward+" ₸");
        Label(card,q[1],.055f,.60f,.945f,.79f,40,Cream,TextAnchor.MiddleCenter,true);
        var buttons=new Button[3];
        bool done=false;
        int offset=UnityEngine.Random.Range(0,3);
        for(int j=0;j<3;j++){
            int slot=j,answer=(offset+j)%3;
            float top=.58f-j*.129f;
            buttons[j]=Btn(card,q[2+answer],.055f,top-.113f,.945f,top,()=>{
                if(done)return;done=true;
                foreach(var b in buttons)b.enabled=false;
                bool right=answer==0;
                buttons[(3-offset)%3].GetComponent<Image>().color=new Color(.07f,.46f,.31f);
                if(!right)buttons[slot].GetComponent<Image>().color=new Color(.57f,.16f,.13f);
                award(right?reward:0);
                Label(card,right?"Дұрыс!  +"+reward+" ₸":"Дұрыс жауап — "+q[2],.04f,.114f,.96f,.205f,33,Gold,TextAnchor.MiddleCenter,true);
                Btn(card,"ЖАЛҒАСТЫРУ",.055f,.014f,.945f,.111f,()=>{CloseModal();resume();},true,true,36);
            },false,true,36);
        }
    }
    void MenuButton(string icon,string title,float x,float y,float end,float top,Action action,bool gold=false){
        var b=Btn(screen,"",x,y,end,top,action,gold);
        b.name=title;
        var r=Rect(b.transform,icon, .115f,.21f,.115f,.79f);
        var fit=r.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.HeightControlsWidth;fit.aspectRatio=1;
        var im=r.gameObject.AddComponent<RawImage>();im.texture=Resources.Load<Texture2D>("Dala/Icons/"+icon);
        im.color=gold?Deep:Gold;im.raycastTarget=false;
        Label(b.transform,title,.25f,.05f,.98f,.95f,gold?49:32,gold?Deep:Cream,TextAnchor.MiddleCenter,true);
    }
    public void ShowMenu(){
        NewScreen();
        var header=Panel(screen,"Title",0,.82f,1,1,Deep);
        Label(header,"DALA RUNNER",.055f,.40f,.96f,.96f,95,Cream,TextAnchor.MiddleLeft,true);
        Label(header,"БІЛІМ ЖОЛЫ",.061f,.11f,.60f,.46f,38,Gold,TextAnchor.MiddleLeft,true);
        wallet=Label(header,"₸ "+N(ProfileStore.Data.Wallet),.57f,.10f,.94f,.48f,38,Gold,TextAnchor.MiddleRight,true);
        Panel(screen,"Gold seam",0,.819f,1,.823f,Gold);
        var bottom=Panel(screen,"Controls",0,0,1,.365f,Deep);
        Label(bottom,"Үздік ұпай   "+N(ProfileStore.Best),.04f,.82f,.96f,.98f,36,Cream,TextAnchor.MiddleCenter,true);
        MenuButton("Run","ОЙНАУ",.05f,.21f,.95f,.293f,()=>Open("Game"),true);
        MenuButton("Bag","Дүкен",.05f,.117f,.49f,.194f,()=>Open("Shop"));
        MenuButton("Cup","Рекордтар",.51f,.117f,.95f,.194f,()=>Open("Records"));
        MenuButton("Book","Басқару",.05f,.025f,.49f,.102f,ShowHelp);
        MenuButton("Gear","Баптаулар",.51f,.025f,.95f,.102f,ShowSettings);
    }
 }
}
