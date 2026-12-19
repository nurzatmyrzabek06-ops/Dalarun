using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace DalaRunner {
    public partial class GameUI : MonoBehaviour {
        static readonly Color Deep=new Color(.045f,.103f,.112f,.96f), Card=new Color(.085f,.17f,.175f,.96f),
            Gold=new Color(.94f,.74f,.38f), Cream=new Color(.98f,.95f,.88f), Soft=new Color(.72f,.82f,.80f),
            Line=new Color(.31f,.42f,.38f,.58f), Dim=new Color(.02f,.05f,.057f,.68f);
        RectTransform root,safe,screen,modal;
        Font normal,bold;Text wallet,score,runCoins,speedText,powerText,toast,shopMessage;
        Image magnetFill,shieldFill;
        float toastFor;Rect oldSafe;int oldWidth,oldHeight;int heroIndex;bool upgradeTab;SceneBootstrap scene;
        static Vector2 V(float x,float y)=>new Vector2(x,y);
        static string N(int value)=>value.ToString("N0").Replace(",", " ");
        public void Init(SceneBootstrap bootstrap){
            scene=bootstrap;heroIndex=Mathf.Max(0,Array.FindIndex(Catalog.Heroes,h=>h.Id==ProfileStore.Data.Equipped));normal=Resources.Load<Font>("Dala/Fonts/DalaSans");bold=Resources.Load<Font>("Dala/Fonts/DalaSansBold");
            if(normal==null)normal=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(bold==null)bold=normal;
            var go=new GameObject("Portrait canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            root=go.GetComponent<RectTransform>();var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=10;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=V(1080,1920);scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;scaler.matchWidthOrHeight=.55f;
            safe=Rect(root,"Safe area",0,0,1,1);RefreshSafe();
            if(EventSystem.current==null){var o=new GameObject("EventSystem");o.AddComponent<EventSystem>();o.AddComponent<StandaloneInputModule>();}
            ProfileStore.Changed+=OnProfileChange;
        }
        void OnDestroy(){ProfileStore.Changed-=OnProfileChange;}
        void Update(){if(safe!=null&&(Screen.safeArea!=oldSafe||Screen.width!=oldWidth||Screen.height!=oldHeight))RefreshSafe();if(toastFor>0){toastFor-=Time.unscaledDeltaTime;if(toastFor<=0&&toast!=null)toast.gameObject.SetActive(false);}}
        void OnProfileChange(){if(wallet!=null)wallet.text="₸  "+N(ProfileStore.Data.Wallet);}
        void RefreshSafe(){oldSafe=Screen.safeArea;oldWidth=Screen.width;oldHeight=Screen.height;if(oldWidth<=0||oldHeight<=0)return;
            safe.anchorMin=V(oldSafe.xMin/oldWidth,oldSafe.yMin/oldHeight);safe.anchorMax=V(oldSafe.xMax/oldWidth,oldSafe.yMax/oldHeight);safe.offsetMin=safe.offsetMax=Vector2.zero;}
        RectTransform Rect(Transform p,string name,float x,float y,float x2,float y2){
            var go=new GameObject(name,typeof(RectTransform));var r=go.GetComponent<RectTransform>();r.SetParent(p,false);r.anchorMin=V(x,y);r.anchorMax=V(x2,y2);r.offsetMin=r.offsetMax=Vector2.zero;return r;
        }
        RectTransform Panel(Transform p,string name,float x,float y,float x2,float y2,Color color,bool hit=false){
            var r=Rect(p,name,x,y,x2,y2);var img=r.gameObject.AddComponent<Image>();img.color=color;img.raycastTarget=hit;return r;
        }
        Text Label(Transform p,string value,float x,float y,float x2,float y2,int size,Color color,TextAnchor align=TextAnchor.MiddleLeft,bool heavy=false){
            var r=Rect(p,value.Length>35?"Text":value,x,y,x2,y2);var t=r.gameObject.AddComponent<Text>();t.font=heavy?bold:normal;t.text=value;t.fontSize=size;t.resizeTextForBestFit=true;t.resizeTextMinSize=Mathf.Max(15,size*2/3);t.resizeTextMaxSize=size;t.alignment=align;t.color=color;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;t.raycastTarget=false;return t;
        }
        Button Btn(Transform p,string text,float x,float y,float x2,float y2,Action fn,bool primary=false,bool enabled=true,int size=42){
            var r=Panel(p,text,x,y,x2,y2,primary?Gold:Card,true);var b=r.gameObject.AddComponent<Button>();b.navigation=new Navigation{mode=Navigation.Mode.None};b.targetGraphic=r.GetComponent<Image>();ColorBlock c=b.colors;c.highlightedColor=new Color(1,1,1,.88f);c.pressedColor=new Color(.75f,.81f,.76f,1);c.disabledColor=new Color(.48f,.54f,.52f,.74f);b.colors=c;b.interactable=enabled;
            Label(r,text,.045f,.08f,.955f,.92f,size,primary?Deep:Cream,TextAnchor.MiddleCenter,true);if(fn!=null)b.onClick.AddListener(()=>{GameAudio.Play("Tap");fn();});return b;
        }
        void NewScreen(){
            CloseModal();if(screen!=null){screen.gameObject.SetActive(false);Destroy(screen.gameObject);}screen=Rect(safe,"Screen",0,0,1,1);
            wallet=null;score=null;runCoins=null;speedText=null;powerText=null;toast=null;magnetFill=null;shieldFill=null;
        }
        void Header(string title,bool back=true){
            Panel(screen,"Top shade",0,.87f,1,1,Deep);
            if(back)Btn(screen,"‹",.035f,.907f,.15f,.978f,()=>Open("MainMenu"),false,true,64);
            Label(screen,title,back ? .18f:.045f,.90f,.66f,.98f,50,Cream,TextAnchor.MiddleLeft,true);
            var chip=Panel(screen,"Wallet",.70f,.915f,.96f,.973f,Card);
            wallet=Label(chip,"₸  "+N(ProfileStore.Data.Wallet),.05f,0,.95f,1,38,Gold,TextAnchor.MiddleCenter,true);
        }
        static void Open(string name){ProfileStore.Save();SceneManager.LoadScene(name);}
        public void ShowShop(){
            NewScreen();Header("Дүкен");
            Btn(screen,"КЕЙІПКЕРЛЕР",.045f,.805f,.495f,.865f,()=>{upgradeTab=false;ShowShop();},!upgradeTab,true,36);
            Btn(screen,"ЖАҢАРТУЛАР",.505f,.805f,.955f,.865f,()=>{upgradeTab=true;ShowShop();},upgradeTab,true,36);
            if(upgradeTab){
                scene.ShowPreview(false);var body=Panel(screen,"Upgrade catalog",.035f,.075f,.965f,.795f,Deep);
                for(int i=0;i<4;i++){
                    Upgrade u=(Upgrade)i;int lvl=ProfileStore.Level(u);float top=.97f-i*.236f;float bottom=top-.218f;var card=Panel(body,Catalog.UpgradeName(u),.034f,bottom,.966f,top,Card);
                    Label(card,Catalog.UpgradeName(u),.04f,.59f,.66f,.96f,39,Cream,TextAnchor.MiddleLeft,true);
                    Label(card,Catalog.UpgradeDescription(u,lvl)+(u!=Upgrade.Revive&&lvl<Catalog.MaxLevel?" → "+Catalog.UpgradeDescription(u,lvl+1):""),.04f,.08f,.65f,.60f,29,Soft,TextAnchor.MiddleLeft);
                    bool max=u!=Upgrade.Revive&&lvl>=Catalog.MaxLevel;int price=Catalog.Cost(u,lvl);
                    Label(card,u==Upgrade.Revive?"Қор: "+lvl:"Деңгей "+lvl+"/3",.67f,.65f,.96f,.95f,29,Gold,TextAnchor.MiddleRight,true);
                    Btn(card,max?"ТОЛЫҚ":"₸ "+price,.69f,.16f,.96f,.62f,()=>{ProfileStore.PurchaseUpgrade(u,out var msg);ShowShop();ToastShop(msg);},true,!max,37);
                }
                shopMessage=Label(screen,"",.06f,.013f,.94f,.071f,36,Gold,TextAnchor.MiddleCenter,true);
            }else{
                var hero=Catalog.Heroes[heroIndex];scene.SetPreview(hero.Id);scene.ShowPreview(true);
                Btn(screen,"‹",.035f,.425f,.16f,.50f,()=>{heroIndex=(heroIndex+Catalog.Heroes.Length-1)%Catalog.Heroes.Length;ShowShop();},false,true,68);
                Btn(screen,"›",.84f,.425f,.965f,.50f,()=>{heroIndex=(heroIndex+1)%Catalog.Heroes.Length;ShowShop();},false,true,68);
                var card=Panel(screen,"Character info",0,0,1,.33f,Deep);
                bool owned=ProfileStore.Data.Owned.Contains(hero.Id),equipped=ProfileStore.Data.Equipped==hero.Id;
                Label(card,hero.Name,.055f,.74f,.94f,.96f,70,Cream,TextAnchor.MiddleLeft,true);Label(card,hero.Title,.06f,.61f,.94f,.76f,37,Soft);
                Label(card,(heroIndex+1)+" / "+Catalog.Heroes.Length,.68f,.81f,.94f,.95f,31,Gold,TextAnchor.MiddleRight);
                Label(card,owned?"Қолжетімді":"Бағасы: "+N(hero.Price)+" ₸",.06f,.44f,.94f,.60f,39,Gold,TextAnchor.MiddleLeft,true);
                Btn(card,equipped?"ТАҢДАЛҒАН":owned?"ТАҢДАУ":"САТЫП АЛУ",.055f,.21f,.945f,.42f,()=>{ProfileStore.PurchaseHero(hero.Id,out var msg);ShowShop();ToastShop(msg);},true,!equipped,48);
                shopMessage=Label(card,"",.06f,.015f,.94f,.19f,35,Gold,TextAnchor.MiddleCenter,true);
            }
        }
        void ToastShop(string msg){if(shopMessage!=null)shopMessage.text=msg;}
        public void ShowRecords(){
            NewScreen();Header("Рекордтар");var card=Panel(screen,"Top 10",.035f,.115f,.965f,.85f,Deep);
            Label(card,"TOP 10",.055f,.894f,.95f,.98f,54,Gold,TextAnchor.MiddleLeft,true);
            Label(card,"ОРЫН         ҰПАЙ             ТЕҢГЕ            МЕТР",.055f,.826f,.95f,.895f,29,Soft,TextAnchor.MiddleLeft,true);
            Panel(card,"Divider",.055f,.819f,.945f,.823f,Line);
            var records=ProfileStore.Data.Records;if(records.Count==0){Label(card,"Әзірге рекорд жоқ.\nАлғашқы жүгіруді баста!",.08f,.32f,.92f,.74f,44,Soft,TextAnchor.MiddleCenter);}
            for(int i=0;i<records.Count;i++){float t=.818f-i*.076f,b=t-.074f;Color c=i==0?Gold:Cream;var item=Panel(card,"Result "+(i+1),.04f,b,.96f,t,i%2==0?Card:new Color(.04f,.12f,.14f,0));
                Label(item,(i+1).ToString(),.02f,0,.18f,1,37,c,TextAnchor.MiddleCenter,true);Label(item,N(records[i].Score),.20f,0,.49f,1,38,c,TextAnchor.MiddleCenter,true);
                Label(item,N(records[i].Coins),.51f,0,.73f,1,35,c,TextAnchor.MiddleCenter);Label(item,N(records[i].Metres),.74f,0,.98f,1,33,c,TextAnchor.MiddleCenter);}
            Btn(screen,"ОЙНАУ",.055f,.025f,.945f,.095f,()=>Open("Game"),true,true,48);
        }
        public void ShowGame(RunnerGame game){
            NewScreen();var bar=Panel(screen,"HUD",.035f,.896f,.965f,.98f,Deep);
            Label(bar,"ҰПАЙ",.03f,.55f,.33f,.95f,27,Soft,TextAnchor.MiddleLeft,true);
            score=Label(bar,"0",.03f,.04f,.34f,.60f,56,Cream,TextAnchor.MiddleLeft,true);
            runCoins=Label(bar,"₸ 0",.35f,.08f,.63f,.92f,44,Gold,TextAnchor.MiddleCenter,true);
            Btn(bar,"Ⅱ",.83f,.08f,.975f,.92f,game.Pause,false,true,55);
            speedText=Label(screen,"",.04f,.85f,.95f,.89f,32,Cream,TextAnchor.MiddleLeft,true);
            powerText=Label(screen,"",.04f,.785f,.96f,.849f,33,Gold,TextAnchor.MiddleLeft,true);
            toast=Label(screen,"",.07f,.67f,.93f,.76f,47,Gold,TextAnchor.MiddleCenter,true);toast.gameObject.SetActive(false);
            RefreshGame(game);Toast("? белгісінен өт те, теңге ұт!",4);
        }
        public void RefreshGame(RunnerGame game){
            if(score==null)return;score.text=N(game.Score);runCoins.text="₸ "+N(game.Coins);
            speedText.text=Mathf.FloorToInt(game.Distance)+" м  •  "+(game.Speed*3.6f).ToString("0")+" км/сағ";
            string p="";if(game.MagnetRemaining>0)p+="Магнит "+game.MagnetRemaining.ToString("0")+" с   ";if(game.ShieldRemaining>0)p+="Тұмар "+game.ShieldRemaining.ToString("0")+" с";powerText.text=p;
        }
        public void Toast(string message,float seconds=1.6f){if(toast==null)return;toast.text=message;toast.gameObject.SetActive(true);toastFor=seconds;}
        RectTransform Modal(string title,string sub=null){
            CloseModal();modal=Panel(safe,"Modal shade",0,0,1,1,Dim,true);var p=Panel(modal,title,.055f,.23f,.945f,.78f,Deep,true);
            Panel(p,"Gold accent",.035f,.974f,.965f,.982f,Gold);
            Label(p,title,.06f,.78f,.94f,.96f,59,Gold,TextAnchor.MiddleCenter,true);
            if(!string.IsNullOrEmpty(sub))Label(p,sub,.065f,.62f,.935f,.79f,36,Soft,TextAnchor.MiddleCenter);
            return p;
        }
        public void CloseModal(){if(modal!=null){modal.gameObject.SetActive(false);Destroy(modal.gameObject);modal=null;}}
        public void ShowPause(RunnerGame g){
            var p=Modal("Кідіріс","Ұпай  "+N(g.Score)+"     |     "+Mathf.FloorToInt(g.Distance)+" м");
            Btn(p,"ЖАЛҒАСТЫРУ",.07f,.43f,.93f,.59f,g.Resume,true,true,49);
            Btn(p,"ҚАЙТА БАСТАУ",.07f,.24f,.93f,.40f,g.RestartRun,false,true,42);
            Btn(p,"БАСТЫ МӘЗІР",.07f,.06f,.93f,.21f,g.QuitRun,false,true,42);
        }
        public void ShowCrash(RunnerGame g){
            var p=Modal("Кедергіге соғылдың","Қолдағы жетон: "+ProfileStore.Data.Revives);
            Label(p,"Бір жүгіруде бір рет қайта тірілуге болады.",.07f,.45f,.93f,.62f,34,Soft,TextAnchor.MiddleCenter);
            Btn(p,"ЖАЛҒАСТЫРУ  (1 жетон)",.07f,.24f,.93f,.43f,g.Revive,true,g.CanRevive,40);
            Btn(p,"ЖҮГІРУДІ АЯҚТАУ",.07f,.06f,.93f,.21f,g.Finish,false,true,40);
        }
        public void ShowResult(RunnerGame g,bool best){
            var p=Modal(best?"ЖАҢА РЕКОРД!":"Жүгіру аяқталды");
            Label(p,N(g.Score),.05f,.60f,.95f,.80f,108,Gold,TextAnchor.MiddleCenter,true);
            Label(p,"ТЕҢГЕ  "+N(g.Coins)+"     |     "+Mathf.FloorToInt(g.Distance)+" м",.06f,.49f,.94f,.62f,39,Cream,TextAnchor.MiddleCenter,true);
            Btn(p,"ҚАЙТА ОЙНАУ",.07f,.31f,.93f,.47f,()=>Open("Game"),true,true,48);
            Btn(p,"ДҮКЕН  (₸ "+N(ProfileStore.Data.Wallet)+")",.07f,.15f,.93f,.29f,()=>Open("Shop"),false,true,42);
            Btn(p,"БАСТЫ МӘЗІР",.07f,.015f,.93f,.135f,()=>Open("MainMenu"),false,true,37);
        }
        void ShowSettings(){
            var p=Modal("Баптаулар","Дыбыс пен дірілді өзгерту");
            Btn(p,"Дыбыс: "+(ProfileStore.Data.Sound?"қосулы":"өшірулі"),.07f,.40f,.93f,.58f,()=>{ProfileStore.SetSound(!ProfileStore.Data.Sound);ShowSettings();});
            Btn(p,"Діріл: "+(ProfileStore.Data.Vibration?"қосулы":"өшірулі"),.07f,.22f,.93f,.38f,()=>{ProfileStore.SetVibration(!ProfileStore.Data.Vibration);ShowSettings();});
            Btn(p,"АРТҚА",.07f,.04f,.93f,.20f,CloseModal,true);
        }
        void ShowHelp(){
            var p=Modal("Басқару","Бір саусақпен экранды сырғыт");
            Label(p,"←  →   Жолақты ауыстыр\n↑   Тастан секір\n↓   Арканың астынан сырғана\nАрбаны айналып өт\n? — сұраққа жауап беріп, теңге ұт",.07f,.22f,.93f,.64f,38,Cream,TextAnchor.MiddleLeft);
            Btn(p,"ТҮСІНІКТІ",.07f,.035f,.93f,.19f,CloseModal,true);
        }
    }
}
