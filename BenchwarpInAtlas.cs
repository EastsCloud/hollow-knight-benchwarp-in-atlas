using UnityEngine;
using GlobalEnums;
using System.Collections.Generic;
using Modding;
using InventoryPointer;
using Newtonsoft.Json.Linq;
namespace AtlasWarp {
public sealed class Visits {
 public List<string> scenes = new List<string>();
}
public sealed class BenchwarpInAtlas : Mod, ILocalSettings<Visits>, ITogglableMod {
 internal static Visits visited=new Visits();
 public BenchwarpInAtlas():base("BenchwarpInAtlas"){}
 public override string GetVersion(){return "3.1.0";}
 static bool loadedCurrent;
 public void OnLoadLocal(Visits data){loadedCurrent=true;visited=data??new Visits();if(visited.scenes==null)visited.scenes=new List<string>();}
 public Visits OnSaveLocal(){return visited;}
 static void ResetVisits(){loadedCurrent=false;visited=new Visits();}
 // The API stores local settings under the mod name. Read only this slot,
 // preferring the new name, and let the API handle writes on normal saves.
 static void RestoreVisits(int slot){
  if(loadedCurrent){loadedCurrent=false;return;}
  visited=new Visits();
  string path=System.IO.Path.Combine(Application.persistentDataPath,"user"+slot+".modded.json");
  try{
   if(!System.IO.File.Exists(path))return;
   var mods=JObject.Parse(System.IO.File.ReadAllText(path))["modData"] as JObject;
   if(mods==null)return;
   var record=(mods["BenchwarpInAtlas"] ?? mods["BenchAtlasPad"]) as JObject;
   if(record==null)return;
   var list=record["scenes"] as JArray;
   if(list!=null)foreach(var item in list){
    string scene=(string)item;
    if(!string.IsNullOrEmpty(scene)&&!visited.scenes.Contains(scene))visited.scenes.Add(scene);
   }
  }catch(System.Exception ex){Debug.LogWarning("[BenchwarpInAtlas] Could not import visits: "+ex.Message);}
 }
 public override void Initialize(){
  if(!Pointer.Ready){LogError("CursorInInventory is required");return;}
  BenchAtlas.Install();
  ModHooks.SavegameLoadHook+=RestoreVisits;
  Pointer.InventoryClick+=BenchAtlas.Click;
  InControl.InputManager.OnUpdate+=BenchAtlas.PadInput;
  On.GameMap.WorldMap+=World;
  On.GameMap.CloseQuickMap+=Closed;
  ModHooks.HeroUpdateHook+=BenchAtlas.Track;
  ModHooks.NewGameHook+=ResetVisits;
  Log("Ready: 49 benches, right stick and mouse");
 }
 public void Unload(){
  On.GameMap.WorldMap-=World;
  On.GameMap.CloseQuickMap-=Closed;
  ModHooks.HeroUpdateHook-=BenchAtlas.Track;
  ModHooks.NewGameHook-=ResetVisits;
  InControl.InputManager.OnUpdate-=BenchAtlas.PadInput;
  ModHooks.SavegameLoadHook-=RestoreVisits;
  Pointer.InventoryClick-=BenchAtlas.Click;
  BenchAtlas.Remove();
 }
 static void World(On.GameMap.orig_WorldMap orig,GameMap map){orig(map);BenchAtlas.Open(map);}
 static void Closed(On.GameMap.orig_CloseQuickMap orig,GameMap map){BenchAtlas.Hide();orig(map);}
}
public sealed class BenchAtlas : MonoBehaviour {
 class Pin {
  public string scene,marker,room,label,key;
  public MapZone zone;
  public Transform anchor;
  public Rect rect;
  public Pin(string s,string m,string r,string l,MapZone z){
   scene=s;marker=m;room=r;label=l;zone=z;key="BenchAtlas|"+s+"|";
  }
  public bool Sat(PlayerData p){return BenchwarpInAtlas.visited.scenes.Contains(scene) || (p.scenesEncounteredBench!=null && p.scenesEncounteredBench.Contains(key));}
 }
 static Pin[] pins={
   new Pin("Town","RestBench","Town","德特茅斯",MapZone.TOWN),
   new Pin("Room_nailmaster","RestBench","Cliffs_02","马托",MapZone.CLIFFS),
   new Pin("Crossroads_30","RestBench","Crossroads_30","十字路温泉",MapZone.CROSSROADS),
   new Pin("Crossroads_47","RestBench","Crossroads_47","十字路鹿角站",MapZone.CROSSROADS),
   new Pin("Crossroads_04","RestBench","Crossroads_04","萨鲁巴",MapZone.CROSSROADS),
   new Pin("Crossroads_ShamanTemple","BoneBench","Crossroads_06","祖先山丘",MapZone.SHAMAN_TEMPLE),
   new Pin("Room_Final_Boss_Atrium","RestBench","Crossroads_02","黑卵圣殿",MapZone.FINAL_BOSS),
   new Pin("Fungus1_01b","RestBench","Fungus1_01b","苍绿之径瀑布",MapZone.GREEN_PATH),
   new Pin("Fungus1_37","RestBench","Fungus1_37","石之庇护所",MapZone.GREEN_PATH),
   new Pin("Fungus1_31","RestBench","Fungus1_31","苍绿之径收费椅",MapZone.GREEN_PATH),
   new Pin("Fungus1_16_alt","RestBench","Fungus1_16_alt","苍绿之径鹿角站",MapZone.GREEN_PATH),
   new Pin("Room_Slug_Shrine","RestBench","Fungus1_26","乌恩之湖",MapZone.GREEN_PATH),
   new Pin("Fungus1_15","RestBench","Fungus1_15","席奥",MapZone.GREEN_PATH),
   new Pin("Fungus3_archive","RestBench","Fungus3_47","教师档案馆",MapZone.FOG_CANYON),
   new Pin("Fungus2_02","RestBench","Fungus2_02","王后驿站",MapZone.QUEENS_STATION),
   new Pin("Fungus2_26","RestBench","Fungus2_26","食腿者",MapZone.WASTES),
   new Pin("Fungus2_13","RestBench","Fungus2_13","布蕾塔",MapZone.WASTES),
   new Pin("Fungus2_31","RestBench","Fungus2_31","螳螂村",MapZone.WASTES),
   new Pin("Ruins1_02","RestBench","Ruins1_02","奎若",MapZone.CITY),
   new Pin("Ruins1_31","RestBench","Ruins1_31","泪城收费椅",MapZone.CITY),
   new Pin("Ruins1_29","RestBench","Ruins1_29","城市仓库",MapZone.CITY),
   new Pin("Ruins1_18","RestBench","Ruins1_18","守望者尖塔",MapZone.CITY),
   new Pin("Ruins2_08","RestBench","Ruins2_08","国王驿站",MapZone.CITY),
   new Pin("Ruins_Bathhouse","RestBench","Ruins_Bathhouse","欢乐之屋",MapZone.CITY),
   new Pin("Waterways_02","RestBench","Waterways_02","皇家水道",MapZone.WATERWAYS),
   new Pin("GG_Atrium","RestBench","GG_Waterways","神居中庭",MapZone.GODS_GLORY),
   new Pin("GG_Atrium_Roof","RestBench (1)","GG_Waterways","神居屋顶",MapZone.GODS_GLORY),
   new Pin("GG_Workshop","RestBench (1)","GG_Waterways","诸神堂",MapZone.GODS_GLORY),
   new Pin("Deepnest_30","RestBench","Deepnest_30","深邃巢穴温泉",MapZone.DEEPNEST),
   new Pin("Deepnest_14","RestBench","Deepnest_14","废弃电车轨道",MapZone.DEEPNEST),
   new Pin("Deepnest_Spider_Town","RestBench Return","Deepnest_10","野兽巢穴",MapZone.BEASTS_DEN),
   new Pin("Abyss_18","RestBench","Abyss_18","古老盆地收费椅",MapZone.ABYSS),
   new Pin("Abyss_22","RestBench","Abyss_22","隐藏鹿角站",MapZone.ABYSS),
   new Pin("Deepnest_East_06","RestBench","Deepnest_East_06","奥罗",MapZone.OUTSKIRTS),
   new Pin("Deepnest_East_13","RestBench","Deepnest_East_13","王国边缘营地",MapZone.OUTSKIRTS),
   new Pin("Room_Colosseum_02","RestBench","Deepnest_East_09","愚人斗兽场",MapZone.COLOSSEUM),
   new Pin("Hive_01","RestBench","Hive_01","蜂巢",MapZone.HIVE),
   new Pin("Mines_29","RestBench","Mines_29","水晶山峰暗室",MapZone.MINES),
   new Pin("Mines_18","RestBench","Mines_18","水晶守卫",MapZone.MINES),
   new Pin("RestingGrounds_09","RestBench","RestingGrounds_09","安息之地鹿角站",MapZone.RESTING_GROUNDS),
   new Pin("RestingGrounds_12","RestBench","RestingGrounds_12","灰色哀悼者",MapZone.RESTING_GROUNDS),
   new Pin("Fungus1_24","RestBench","Fungus1_24","王后花园科尼法",MapZone.ROYAL_GARDENS),
   new Pin("Fungus3_50","RestBench","Fungus3_50","王后花园收费椅",MapZone.ROYAL_GARDENS),
   new Pin("Fungus3_40","RestBench","Fungus3_40","王后花园鹿角站",MapZone.ROYAL_GARDENS),
   new Pin("White_Palace_01","WhiteBench","Abyss_05","白色宫殿入口",MapZone.WHITE_PALACE),
   new Pin("White_Palace_03_hub","WhiteBench","Abyss_05","白色宫殿中庭",MapZone.WHITE_PALACE),
   new Pin("White_Palace_06","RestBench","Abyss_05","白色宫殿阳台",MapZone.WHITE_PALACE),
   new Pin("Room_Tram_RG","RestBench","Crossroads_46","上层电车",MapZone.TRAM_UPPER),
   new Pin("Room_Tram","RestBench","Abyss_03_b","下层电车",MapZone.TRAM_LOWER),

 };
 static bool started;
 public static void Track(){
  if(!started){started=true;Debug.Log("[BenchAtlas] ready: "+pins.Length);}
  var p=PlayerData.instance;
  if(p==null || !p.atBench || p.respawnType!=1)return;
  foreach(var b in pins) if(p.respawnScene==b.scene && p.respawnMarkerName==b.marker && !b.Sat(p)){
   BenchwarpInAtlas.visited.scenes.Add(b.scene);
   break;
  }
 }
 static BenchAtlas active;
 bool grid,painted,wasPanning;
 bool pendingA,busy,standalone;
 static string Pane(PlayMakerFSM inv){
  var current=inv.FsmVariables.FindFsmGameObject("Current Pane");
  return current!=null && current.Value?current.Value.name:"";
 }
 static bool MapPane(PlayMakerFSM inv){
  var current=inv.FsmVariables.FindFsmGameObject("Current Pane");
  var world=inv.FsmVariables.FindFsmGameObject("Map Pane");
  if(current==null||!current.Value)return false;
  return (world!=null && world.Value && world.Value==current.Value)||current.Value.name=="Map"||current.Value.name=="World Map"||current.Value.name=="Map Pane";
 }
 bool OwnsInput(GameManager gm){
  if(!gm||gm.IsInSceneTransition||gm.IsGamePaused()||!gm.inventoryFSM)return false;
  var inv=gm.inventoryFSM;
  if(standalone)return inv.ActiveStateName=="Closed";
  return inv.ActiveStateName=="Opened" && MapPane(inv);
 }
 static void Trace(PlayMakerFSM inv,string reason){
  if(!inv)return;
  var gate=inv.FsmVariables.FindFsmBool("Do Not Close");
  Debug.Log("[BenchwarpInAtlas] "+reason+" inventory="+inv.ActiveStateName+" pane="+Pane(inv)+" locked="+(gate!=null&&gate.Value));
 }
 static bool RequestClose(PlayMakerFSM inv,string reason){
  if(!inv||inv.ActiveStateName!="Opened")return false;
  Trace(inv,reason);
  var gate=inv.FsmVariables.FindFsmBool("Do Not Close");
  if(gate!=null)gate.Value=false;
  inv.SendEvent("CLOSE");
  return true;
 }
 void CheckPane(GameManager gm){
  if(!showing)return;
  var inv=gm.inventoryFSM;
  if(!inv || gm.IsInSceneTransition){Close();return;}
  var state=inv.ActiveStateName;
  if(standalone && state!="Closed"){Close();return;}
  if(!standalone && ((state=="Opened" && !MapPane(inv) && Pane(inv)!="") ||
     (state=="Closed" && Time.unscaledTime>ready)))Close();
 }
 string notice;
 float until;
 Texture2D icon,grey;
 static Texture2D ReadIcon(string key){
  foreach(var asm in System.AppDomain.CurrentDomain.GetAssemblies()){
   if(asm.GetName().Name!="MapChanger")continue;
   using(var stream=asm.GetManifestResourceStream("MapChanger.Resources.Sprites.Pins."+key+".png")){
    if(stream==null)continue;
    using(var reader=new System.IO.BinaryReader(stream)){
     var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
     if(tex.LoadImage(reader.ReadBytes((int)stream.Length))){tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;return tex;}
     Destroy(tex);
    }
   }
  }
  return null;
 }
 void OnDestroy(){if(icon)Destroy(icon);if(grey)Destroy(grey);}
 public static void PadInput(ulong tick,float dt){
  var a=active;
  if(!a||!a.showing||a.busy||a.selected<0||a.mouseMode||Time.unscaledTime<a.ready||!Application.isFocused)return;
  var pad=InControl.InputManager.ActiveDevice;
  if(pad==null||!pad.Action1.WasPressed||!a.OwnsInput(GameManager.instance))return;
  var ih=GameManager.instance.inputHandler;
  if(ih && ih.inputActions!=null){
   ih.inputActions.menuSubmit.ClearInputState();
   ih.inputActions.jump.ClearInputState();
  }
  a.pendingA=true;
 }
 void Notify(string info){
  notice=info;until=Time.unscaledTime+2.4f;
  Debug.Log("[BenchwarpInAtlas] "+info);
 }
 GameMap observed;
 public static void Install(){
  if(active)return;
  var go=new GameObject("BenchwarpInAtlas Overlay");
  DontDestroyOnLoad(go);
  active=go.AddComponent<BenchAtlas>();
 }
 public static void Remove(){if(active){Hide();Destroy(active.gameObject);active=null;}}
 void Update(){
  var gm=GameManager.instance;
  if(!gm||!HeroController.instance){Hide();return;}
  var pad=InControl.InputManager.ActiveDevice;
  CheckPane(gm);
  if(!gm.gameMap||gm.IsInSceneTransition||busy)return;
  if(!observed || !observed.transform.IsChildOf(gm.gameMap.transform))observed=gm.gameMap.GetComponentInChildren<GameMap>(true);
  bool panning=observed && observed.isActiveAndEnabled && observed.canPan;
  if(panning && !wasPanning && !showing && gm.inventoryFSM && MapPane(gm.inventoryFSM)){Debug.Log("[BenchwarpInAtlas] pan detected");Open(observed);}
  wasPanning=panning;
  bool toggle=Input.GetKeyDown(KeyCode.F8)||(pad!=null && pad.LeftStickButton.IsPressed && pad.RightStickButton.WasPressed);
  if(!toggle)return;
  if(showing && grid){Close();return;}
  if(!showing){
   if(!gm.inventoryFSM || (gm.inventoryFSM.ActiveStateName!="Closed" && !MapPane(gm.inventoryFSM)))return;
   var m=observed?observed:FindObjectOfType<GameMap>();
   if(!m)return;
   Open(m);
   standalone=gm.inventoryFSM.ActiveStateName=="Closed";
   Pointer.SetExtraPanel(standalone);
  }
  Pointer.SetExtraPanel(true);
  grid=true;ready=Time.unscaledTime+.25f;
  Debug.Log("[BenchwarpInAtlas] list opened");
 }
 public static void Hide(){if(active)active.Close();}
 int selected=-1;
 bool centered;
 float ready;

 bool mouseMode;
 Vector2 lastPoint;
 void Step(int delta){
  int index=selected<0?(delta>0?-1:0):selected;
  for(int n=0;n<pins.Length;n++){
   index=(index+delta+pins.Length)%pins.Length;
   if(pins[index].Sat(PlayerData.instance)){selected=index;mouseMode=false;return;}
  }
  selected=-1;
 }
 GameMap map;
 Camera cam;
 bool showing;

 static float cooldown;
 public static void Open(GameMap m){
  Install();
  var a=active;
  if(a.busy)return;
  if(!a.icon){a.icon=ReadIcon("Bench");a.grey=ReadIcon("Extra.BenchGrey");Debug.Log("[BenchwarpInAtlas] icons="+(a.icon!=null)+"/"+(a.grey!=null));}
  a.standalone=false;a.grid=false;a.painted=false;a.pendingA=false;a.until=0;
  if(!a.showing){a.selected=-1;a.centered=false;a.ready=Time.unscaledTime+.25f;a.mouseMode=true;}
  a.map=m;
  var rooms=new Dictionary<string,Transform>();
  foreach(var t in m.GetComponentsInChildren<Transform>(true))rooms[t.name]=t;
  foreach(var b in pins)rooms.TryGetValue(b.room,out b.anchor);
  a.cam=null;
  foreach(var c in Camera.allCameras)
   if((c.cullingMask & (1<<(pins[0].anchor?pins[0].anchor.gameObject.layer:m.gameObject.layer)))!=0 && c.orthographic && !c.targetTexture && (!a.cam || c.depth>a.cam.depth))a.cam=c;
  if(!a.cam)a.cam=Camera.main;
  if(PlayerData.instance!=null)Track();
  Pointer.SetExtraPanel(false);
  a.showing=true;
  int found=0;foreach(var b in pins)if(b.anchor)found++;
  Debug.Log("[BenchwarpInAtlas] map opened, anchors="+found+", camera="+(a.cam?a.cam.name:"none"));
 }
 void OnDisable(){Close();}
 void Close(){pendingA=false;selected=-1;centered=false;standalone=false;if(showing){Debug.Log("[BenchwarpInAtlas] closed");showing=false;grid=false;Pointer.SetExtraPanel(false);}}
 public static bool Click(Vector2 point){
  var a=active;
  if(!a||!a.showing||!a.painted||!a.OwnsInput(GameManager.instance))return false;
  foreach(var pin in pins)if(pin.rect.Contains(point)){
   a.Warp(pin,PlayerData.instance);
   return true;
  }
  return a.grid;
 }
 void LateUpdate(){
  if(!showing)return;
  if(!HeroController.instance||!GameManager.instance){Close();return;}
  if(!map || GameManager.instance.IsInSceneTransition || (!grid && !map.gameObject.activeInHierarchy && Time.unscaledTime>ready)){Close();return;}
  if(!Application.isFocused||!OwnsInput(GameManager.instance)){pendingA=false;return;}
  if(Pointer.Visible && (Pointer.LeftPressed || (Pointer.Position-lastPoint).sqrMagnitude>9))mouseMode=true;
  lastPoint=Pointer.Position;
  if(Time.unscaledTime<ready)return;
  var pad=InControl.InputManager.ActiveDevice;
  float axis=pad==null?0:pad.RightStickX.Value;
  if(Mathf.Abs(axis)<.32f)centered=true;
  if(centered && Mathf.Abs(axis)>.64f){Step(axis>0?1:-1);centered=false;}
  if(Input.GetKeyDown(KeyCode.LeftBracket))Step(-1);
  if(Input.GetKeyDown(KeyCode.RightBracket))Step(1);

  bool confirm=pendingA || (pad!=null && pad.Action1.WasPressed && !mouseMode && selected>=0) || Input.GetKeyDown(KeyCode.Return);
  pendingA=false;
  if(confirm){
   if(selected<0){Step(1);if(selected>=0)return;}
   if(selected>=0)Warp(pins[selected],PlayerData.instance);
   else Notify("请先在长椅上休息");
  }
 }
 void Warp(Pin b,PlayerData p){
  if(busy||!showing||Time.unscaledTime<ready||!OwnsInput(GameManager.instance))return;
  if(!b.Sat(p)){Notify(b.label+" · 尚未坐过，无法传送");return;}
  var gm=GameManager.instance;
  var hero=HeroController.instance;
  Debug.Log("[BenchwarpInAtlas] request "+b.scene+" state="+gm.gameState+" paused="+gm.isPaused+" disablePause="+p.disablePause);
  if(!hero||hero.cState.dead||hero.cState.hazardDeath||gm.IsInSceneTransition||Time.unscaledTime<cooldown){Notify("场景切换中，请稍后再试");return;}
  if(gm.gameState==GameState.CUTSCENE || BossSequenceController.IsInSequence){Notify("请先退出剧情或挑战");return;}
  busy=true;pendingA=false;
  Close();
  StartCoroutine(Travel(gm,b,p));
 }
 System.Collections.IEnumerator Travel(GameManager gm,Pin b,PlayerData p){
  try{
   var inv=gm.inventoryFSM;
   if(!inv)yield break;
   if(inv.ActiveStateName!="Closed"){
    if(!MapPane(inv)||!RequestClose(inv,"warp close")){Notify("地图切换中，请稍后再试");yield break;}
   }
   float deadline=Time.unscaledTime+2f;
   do{
    yield return null;
    if(!inv||!gm||gm.IsInSceneTransition||gm.inventoryFSM!=inv)yield break;
   }while((inv.ActiveStateName!="Closed" || gm.IsGamePaused()) && Time.unscaledTime<deadline);
   Trace(inv,"before fade");
   if(inv.ActiveStateName!="Closed"){Notify("物品栏未关闭，已取消传送。");yield break;}
   var h=HeroController.instance;
   if(!h||h.cState.dead||h.cState.hazardDeath||gm.IsInSceneTransition||gm.IsGamePaused()||gm.gameState!=GameState.PLAYING||!b.Sat(p)||p!=PlayerData.instance){
    Notify("当前状态无法传送 · "+gm.gameState);yield break;
   }
   cooldown=Time.unscaledTime+2;
   gm.cameraCtrl.FadeOut(CameraFadeType.LEVEL_TRANSITION);
   yield return new WaitForSecondsRealtime(.5f);
   if(!h||!inv||inv.ActiveStateName!="Closed"||h.cState.dead||h.cState.hazardDeath||gm.IsInSceneTransition||gm.gameState!=GameState.PLAYING||!b.Sat(p)){
    if(!gm.IsInSceneTransition)gm.FadeSceneIn();
    Notify("传送已中断");yield break;
   }
   h.cState.nearBench=false;h.cState.superDashing=false;h.cState.spellQuake=false;
   h.transitionState=HeroTransitionState.EXITING_SCENE;
   p.respawnScene=b.scene;p.respawnMarkerName=b.marker;p.respawnType=1;p.mapZone=b.zone;
   gm.SetPlayerDataBool("atBench",false);
   gm.TimePasses();
   Debug.Log("[BenchwarpInAtlas] respawn "+b.scene+" / "+b.marker);
   gm.ReadyForRespawn(false);
   yield return null;
   while(gm.IsInSceneTransition)yield return null;
   gm.FadeSceneIn();
   Debug.Log("[BenchwarpInAtlas] arrived "+gm.GetSceneNameString());
   Trace(gm.inventoryFSM,"after warp");
  }finally{busy=false;}
 }
 static void Box(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);}
 GUIStyle style;
 void OnGUI(){
  if(!showing||!map){
   if(Time.unscaledTime<until && style!=null)GUI.Box(new Rect(Screen.width/2-230,30,460,46),notice,style);
   return;
  }
  var e=Event.current;
  if(e.type!=EventType.Repaint)return;
  var p=PlayerData.instance;
  if(p==null)return;
  float u=Mathf.Clamp(Screen.height/1080f,.68f,2.5f);
  var mouse=Pointer.Position;
  var old=GUI.color;
  GUI.depth=-1000;
  int missing=0,count=0;
  Pin hover=null;
  for(int i=0;i<pins.Length;i++){
   var b=pins[i];
   if(b.Sat(p))count++;
   Vector3 pos=cam && b.anchor?cam.WorldToScreenPoint(b.anchor.position):Vector3.zero;
   float x=pos.x,y=Screen.height-pos.y;
   if(grid || !cam){x=Screen.width*.5f+(i/17-1)*285*u-112*u;y=Screen.height*.5f+((i%17)-8)*43*u;}
   else if(!b.anchor){x=26*u+32*u*(missing/20);y=(120+34*(missing++%20))*u;}
   Rect r=new Rect(x-13*u,y-13*u,26*u,26*u);
   if(grid||!cam)r.width=254*u;
   for(int k=0;k<15;k++){
    bool hit=false;
    for(int j=0;j<i;j++)if(pins[j].rect.Overlaps(r)){hit=true;break;}
    if(!hit)break;
    r.center=new Vector2(x+((k%3)-1)*28*u,y+(k/3+1)*27*u);
   }
   b.rect=r;
   if(r.Contains(mouse) && mouseMode && Pointer.Visible)hover=b;
  }
  Color dark=new Color(.035f,.055f,.10f,.94f);
  if(!painted){painted=true;Debug.Log("[BenchwarpInAtlas] drawing "+pins.Length+" pins, visited="+count);}
  if(grid||!cam)Box(new Rect(Screen.width*.5f-430*u,Screen.height*.5f-376*u,860*u,752*u),dark);
  foreach(var b in pins){
   var r=b.rect;
   if(r.xMax<0||r.xMin>Screen.width||r.yMax<0||r.yMin>Screen.height)continue;
   if(grid||!cam)Box(r,dark);
   bool unlocked=b.Sat(p);
   bool focus=(!mouseMode && selected>=0 && pins[selected]==b)||b==hover;
   var tex=unlocked||!grey?icon:grey;
   float size=(focus?34f:26f)*u;
   Rect dest=new Rect(r.x+13*u-size/2,r.y+13*u-size/2,size,size);
   if(tex){
    GUI.color=new Color(0,0,0,.8f);
    GUI.DrawTexture(new Rect(dest.x+u,dest.y+2*u,size,size),tex,ScaleMode.ScaleToFit);
    GUI.color=focus?new Color(.45f,1f,.97f):unlocked?new Color(1f,.84f,.49f):new Color(.88f,.9f,.97f,.88f);
    GUI.DrawTexture(dest,tex,ScaleMode.ScaleToFit);
   }else{
    GUI.color=unlocked?Color.yellow:Color.gray;
    GUI.Label(dest,unlocked?"◆":"◇");
   }
  }
  if(style==null){style=new GUIStyle(GUI.skin.label);style.font=Font.CreateDynamicFontFromOSFont("Microsoft YaHei",20);style.alignment=TextAnchor.MiddleCenter;style.normal.textColor=Color.white;}
  style.fontSize=Mathf.RoundToInt(18*u);
  if(grid||!cam)foreach(var b in pins){
   GUI.color=b.Sat(p)?new Color(1,.82f,.43f):new Color(.64f,.70f,.78f);
   GUI.Label(new Rect(b.rect.x+26*u,b.rect.y-3*u,220*u,32*u),b.label,style);
  }
  string msg=hover==null?"长椅  "+count+" / "+pins.Length+"     金色可点击传送    灰色未落座":hover.label+(hover.Sat(p)?"    左键传送":"    尚未落座");
    if(!mouseMode && selected>=0)msg="◆  "+pins[selected].label+"    手柄 A 传送";
  if(count==0)msg="暂无可传送的长椅，请先坐下休息";
  if(Time.unscaledTime<until)msg=notice;
  msg+="\n右摇杆左右切换   A 传送    鼠标左键直达    F8 列表";
  Rect bar=new Rect(Screen.width/2-275*u,16*u,550*u,62*u);
  Box(bar,dark);GUI.color=Color.white;  GUI.Label(bar,msg,style);
  GUI.color=old;
 }
}


}
