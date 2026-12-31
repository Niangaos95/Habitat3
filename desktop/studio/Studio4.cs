using UnityEngine;
using System.Collections;
using System.IO;
public partial class Studio{
 Texture2D[] icons=new Texture2D[36];
 void Thumbnails(){
    var camera=Group("预览",transform).gameObject.AddComponent<Camera>();
    camera.enabled=false;camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=C("E7EBE4");
    camera.transform.rotation=Quaternion.Euler(27,-27,0);
    var rt=RenderTexture.GetTemporary(160,110,24);camera.targetTexture=rt;
    RenderSettings.ambientLight=C("979797");
    for(int i=0;i<36;i++){
        root=Group("样品",transform);root.position=Vector3.right*400;
        Furnish(new Item{kind=i,tint=i%3,on=true});
        var rs=root.GetComponentsInChildren<Renderer>();var b=rs[0].bounds;
        foreach(var r in rs)b.Encapsulate(r.bounds);
        camera.transform.position=b.center-camera.transform.forward*6;camera.orthographicSize=Mathf.Max(.5f,b.extents.magnitude*.96f);
        camera.Render();RenderTexture.active=rt;var t=new Texture2D(160,110,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,160,110),0,0);t.Apply();icons[i]=t;
        root.gameObject.SetActive(false);Destroy(root.gameObject);
    }
    RenderTexture.active=null;camera.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(camera.gameObject);root=world;
 }
 void Bar(float x,float y,float w,float h,string c){
    GUI.color=C(c);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Label(float x,float y,float w,string str,int size=15,string color="F2F5ED",bool mid=false){
    var st=new GUIStyle(GUI.skin.label){font=font,fontSize=size,alignment=mid?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft};
    st.normal.textColor=C(color);GUI.Label(new Rect(x,y,w,32),str,st);
 }
 bool Btn(float x,float y,float w,string s,bool on=false){
    var r=new Rect(x,y,w,36);bool hot=r.Contains(Event.current.mousePosition);
    Bar(x,y,w,36,on?"F5BB7F":hot?"49706B":"304D4E");Label(x,y+2,w,s,15,on?"163334":"FFFFFF",true);
    return GUI.Button(r,"",GUIStyle.none);
 }
 void Swatches(float x,float y,string[] colors,int group){
    for(int j=0;j<colors.Length;j++){
        float l=x+j*33;Bar(l,y,28,28,colors[j]);
        if(GUI.Button(new Rect(l,y,28,28),"",GUIStyle.none)){
            var old=Snapshot();
            if(group==0)plan.items[selected].tint=j;
            else if(group==1)plan.rooms[room].floor=j;else plan.rooms[room].wall=j;
            Record(old);
        }
    }
 }
 bool Sure(int id){if(confirm==id){confirm=0;return true;}confirm=id;Say("再点一次确认，可用 Esc 取消");return false;}
 void OnGUI(){
    if(!font)return;
    GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
    if(walk){
        Bar(0,0,W,68,"152F33");Label(22,18,560,"栖居   /   "+(room<0?"漫游":plan.rooms[room].name)+"     WASD 行走   ·   右键环顾   ·   Tab 换房   ·   N 昼夜");
        if(hover>=0)Label(W-430,18,230,"点击切换 "+names[plan.items[hover].kind]);
        if(Btn(W-172,16,152,"返回装修  F",true))Leave();return;
    }
    Bar(0,0,W,78,"152F33");Label(19,11,200,"栖居   4.0",24);Label(20,42,200,"庭院与造物   /   240 m",13,"B3CFC3");
    if(Btn(194,21,103,"建房",building&&yardMode==0))BeginPlot(0);
    if(Btn(305,21,99,flat?"斜视":"俯视"))flat=!flat;
    if(Btn(412,21,80,"撤销"))History(true);
    if(Btn(500,21,80,"重做"))History(false);
    if(Btn(588,21,85,"全景"))Frame();
    if(Btn(681,21,88,plan.night?"白天":"夜晚")){plan.night=!plan.night;dirty=true;Rebuild();}
    if(Btn(777,21,91,"屋顶 H",showRoof))showRoof=!showRoof; if(Btn(vw-100,21,90,"漫游 F",true))Enter(Mathf.Max(0,room));
    float x=vw+20;Bar(vw,78,304,H-78,"1D383B");
    Label(x,93,265,"我的家   /   "+plan.rooms.Count+" 区   ·   "+plan.items.Count+" 件",18);
    if(Btn(x,137,126,confirm==1?"确认清空":"空白新建")&&Sure(1)){var s=Snapshot();Cancel();plan=new Plan();selected=room=-1;Record(s);Frame();BeginPlot(0);}
    if(Btn(x+135,137,127,confirm==2?"确认恢复":"示例户型")&&Sure(2)){var s=Snapshot();Cancel();Seed();selected=room=-1;Record(s);Frame();}
    if(selected>=0&&plan.items[selected].kind>=32){ModelPanel(x,plan.items[selected]);}else if(selected>=0){
        var a=plan.items[selected];Label(x,196,260,names[a.kind]+"  ·  "+(a.turn*90)+"°",21);
        Label(x,230,260,a.Box.width+" × "+a.Box.height+" 米    /    拖动家具可移位");
        if(Btn(x,280,80,"旋转 R"))Rotate();
        if(Btn(x+88,280,82,"复制 C"))Pick(a,-1);
        if(Btn(x+178,280,84,"删除")){Cancel();RemoveItem();return;}
        Label(x,340,240,"材质颜色");Swatches(x,382,palette,0);
        if(Smart(a.kind)&&Btn(x,437,260,a.on?"设备已开启":"设备已关闭",a.on))Toggle(selected);
        if(Btn(x,496,260,"返回房间设置")){Cancel();selected=-1;}
    }else if(room>=0){
        var r=plan.rooms[room];Label(x,188,260,r.name+"   /   "+r.w*r.d+" m²",19);
        Label(x,232,123,"宽 "+r.w+" 米");
        if(Btn(x+132,230,60,"−"))ChangeRoom(r.x,r.z,r.w-1,r.d,false);
        if(Btn(x+202,230,60,"+"))ChangeRoom(r.x,r.z,r.w+1,r.d,false);
        Label(x,275,123,"深 "+r.d+" 米");
        if(Btn(x+132,273,60,"−"))ChangeRoom(r.x,r.z,r.w,r.d-1,false);
        if(Btn(x+202,273,60,"+"))ChangeRoom(r.x,r.z,r.w,r.d+1,false);
        Label(x,320,260,r.yard==0?"地板":"庭院地面");Swatches(x,355,r.yard==0?floors:new[]{"9BBF75","A9C982","719D74","C3AD87","BEBDB1"},1);
        if(r.yard==0){Label(x,392,260,"墙面");Swatches(x,427,walls,2);}else if(Btn(x,396,262,"从庭院进入漫游"))Enter(room);
        if(Btn(x,475,126,r.yard==0?"整间移动":"移动庭院",movingRoom)){Cancel();movingRoom=true;flat=true;Say("按住左键拖动，家具会跟随房间移动");}
        if(Btn(x+135,475,127,confirm==3?"确认连家具删":"移除区域")&&Sure(3)){
            var old=Snapshot();Cancel();plan.items.RemoveAll(a=>Contains(r.Area,a.Box));plan.rooms.RemoveAt(room);room=-1;Record(old);
        }
    }else{
        Label(x,210,260,"自由建造",21);
        string[] lines={"底部选「建模」放下第一个形体","点击形体加部件，调大小和位置","前院 / 后院：在空地拖出范围","H 展示屋顶，F 漫游，Shift 快走","右键旋转，滚轮缩放，WASD 平移","R 旋转，C 复制，Delete 删除","按 Esc 取消，空格查看全景","旧方案可读取，新版进度单独保存"};
        for(int j=0;j<lines.Length;j++)Label(x,253+31*j,270,lines[j],14,"CDDED5");
    }
    for(int i=0;i<4;i++)if(Btn(x+66*i,H-224,62,new[]{"回家","观影","晚安","离家"}[i]))Mood(i);
    Label(x,H-186,265,"本机存档    /    自动续上次进度",15,"CFDED5");
    for(int j=1;j<=3;j++)if(Btn(x+(j-1)*89,H-143,83,"方案 "+j,slot==j)){slot=j;confirm=0;}
    if(Btn(x,H-96,126,confirm==4?"确认覆盖":"保存",true)&&(!File.Exists(PathFor(slot))||Sure(4)))Save(slot);
    if(Btn(x+136,H-96,126,"读取"))Load(slot);
    if(GUI.Button(new Rect(x,H-51,262,33),"",GUIStyle.none))Application.OpenURL(new System.Uri(SaveRoot+"/").AbsoluteUri);
    Label(x,H-51,266,"打开存档文件夹   ↗",14,"A9C9C4");
    Bar(0,H-144,vw,144,"162F33");
    for(int j=0;j<9;j++){
        var tab=new Rect(10+j/5*94,H-139+j%5*27,91,26);
        if(category==j)Bar(tab.x,tab.y,91,26,"456964");
        Label(tab.x,tab.y-3,91,new[]{"客厅","卧室","餐厨","装饰书房","卫浴电器","庭院绿植","园艺围栏","户外休闲","建模"}[j],14,category==j?"FFCC92":"FFFFFF",true);
        if(GUI.Button(tab,"",GUIStyle.none))category=j;
    }
    if(Btn(12,90,84,"前院",building&&yardMode==1))BeginPlot(1); if(Btn(102,90,84,"后院",building&&yardMode==2))BeginPlot(2); if(Btn(192,90,115,"原地漫游"))OutdoorWalk(); float ww=(vw-216)/4;
    for(int j=0;j<4;j++){
        int k=category*4+j;float l=204+j*ww;
        var area=new Rect(l,H-131,ww-9,119);Bar(l,H-131,ww-9,119,area.Contains(Event.current.mousePosition)?"F6C893":"E7EBE4");
        GUI.DrawTexture(new Rect(l,H-128,ww-9,84),icons[k],ScaleMode.ScaleToFit);
        Label(l,H-43,ww-9,names[k],15,"183438",true);
        if(GUI.Button(area,"",GUIStyle.none))Buy(k);
    }
    string hint=dragRoom?PreviewRoom().width+" × "+PreviewRoom().height+" 米   "+(valid?"松开确定":"不可放置"):
        hand!=null?(valid?"可摆放":"不可摆放")+"   /   R 旋转   ·   Esc 取消":Time.unscaledTime<until?msg:"点击地板改房间   ·   直接拖动家具   ·   滚轮缩放   ·   F 漫游";
    Bar(vw/2-235,H-190,470,35,"254548");Label(vw/2-235,H-189,470,hint,14,"FFFFFF",true);
 }
 void Require(bool ok,string name){if(!ok)throw new System.Exception("CHECK FAILED "+name);Debug.Log("PASS "+name);}
 IEnumerator Check(){
    yield return new WaitForSeconds(1);
    Require(Valid(plan),"preset");
    var previewRect=cam.rect;cam.rect=new Rect(0,0,1,1);
    var rt=RenderTexture.GetTemporary(1200,680,24);cam.targetTexture=rt;cam.orthographicSize=6.3f;cam.Render();RenderTexture.active=rt;
    var image=new Texture2D(1200,680,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1200,680),0,0);image.Apply();
    File.WriteAllBytes(Path.Combine(SaveRoot,"preview.png"),image.EncodeToPNG());
    cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);
    cam.rect=previewRect;EditCamera();Mood(1);Require(plan.night&&plan.items.Find(a=>a.kind==2).on,"movie");Mood(0);
    AddRoom(new Rect(-2,-7,5,4));Require(plan.rooms.Count==4,"build");
    Place(new Item{kind=4,x=0,z=-5},-1);Require(selected>=0,"place");
    Require(!Fits(new Item{kind=1,x=0,z=-5}),"collision");
    Rotate();Require(plan.items[selected].turn==1,"rotate");
    ChangeRoom(-2,-8,5,4,true);Require(plan.items[selected].z==-6,"move");
    History(true);Require(plan.rooms[3].z==-7,"undo");History(false);Require(plan.rooms[3].z==-8,"redo");
    Save(99);Seed();Require(Valid(plan),"garden");Require(Load(99)&&plan.rooms.Count==4,"save-load");
    Enter(3);Require(walk&&room==3,"tour");Leave();Require(cam.orthographic,"return");
    Require(Free(new Vector2(3,-.5f)),"passage");
    AddRoom(new Rect(-12,-5,4,3));Require(Free(new Vector2(-8,-2.5f)),"one-meter passage");
    Seed();Rebuild();Frame();showRoof=true;EditCamera();Require(roofs.gameObject.activeSelf,"roof");
    var custom=new Item{kind=32,x=90,z=85,parts=new System.Collections.Generic.List<Part>{NewPart(0),NewPart(2)}};
    custom.parts[1].y=1;Place(custom,-1);Require(selected>=0&&Valid(plan),"compose");
    Save(99);Require(Load(99)&&plan.items[plan.items.Count-1].parts.Count==2,"custom save");
    Seed();selected=room=-1;Rebuild();Frame();EditCamera();
    Require(Free(new Vector2(-.5f,-3)),"front door");
    yield return new WaitForSeconds(.5f);
    cam.rect=new Rect(0,0,1,1);
    rt=RenderTexture.GetTemporary(Screen.width,Screen.height,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
    var capture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
    capture.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);capture.Apply();cam.targetTexture=null;RenderTexture.active=null;RenderTexture.ReleaseTemporary(rt);
    File.WriteAllBytes(Path.Combine(SaveRoot,"garden.png"),capture.EncodeToPNG());
        var legacy=Path.Combine(Application.persistentDataPath,"autosave.json");
    if(File.Exists(legacy))Require(Valid(JsonUtility.FromJson<Plan>(File.ReadAllText(legacy))),"legacy save");
    showRoof=false;
    AddRoom(new Rect(45,50,32,32));Require(plan.rooms.Count==6,"expanded plot");
    BeginPlot(2); AddRoom(new Rect(45,82,32,16));Require(plan.rooms[6].yard==2,"draw backyard");
    selected=-1;Place(custom,-1);int idx=selected;
    var duplicate=custom.Copy();duplicate.parts[0].w=2;duplicate.x+=5;
    Place(duplicate,-1);Require(selected!=idx&&plan.items[idx].parts[0].w==1,"independent copies");
    Rotate();Require(plan.items[selected].turn==1,"rotate model");
    yield return new WaitForSeconds(.25f);
    OutdoorWalk();Require(walk,"outdoor walk");Leave();
    Debug.Log("STUDIO OK");Application.Quit();
 }
}

