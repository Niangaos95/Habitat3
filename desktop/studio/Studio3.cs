using UnityEngine;
using System.Collections;
using System.IO;
public partial class Studio
{
    Camera cam;Light sun;Font font;
    bool walk,flat,testing,dragRoom,building,movingRoom;
    Vector3 center;
    float zoom=7.9f,yaw=-18,tilt=42,look,pitch,saveTime;
    Vector2 pointer,anchor,dragOffset;
    Transform guide,grid;
    Item hand;
    int source=-1,category,hover=-1,confirm;
    bool placing,valid,dragged;
    Vector3 down;
    float scale=>Mathf.Min(Screen.width/1280f,Screen.height/760f);
    float W=>Screen.width/scale;
    float H=>Screen.height/scale;
    float vw=>W-304;
    Vector2 Mouse=>new Vector2(Input.mousePosition.x/scale,H-Input.mousePosition.y/scale);
    bool Canvas=>Mouse.x>0&&Mouse.x<vw&&Mouse.y>78&&!(Mouse.x<316&&Mouse.y<132)&&Mouse.y<H-144;
    void Start(){
        testing=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-studio-test")>=0;
        QualitySettings.pixelLightCount=6;QualitySettings.antiAliasing=4;
        QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=350;
        Application.targetFrameRate=60;Application.runInBackground=testing;
        font=Font.CreateDynamicFontFromOSFont("Microsoft YaHei",24);
        cam=Group("镜头",transform).gameObject.AddComponent<Camera>();
        cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.035f;cam.farClipPlane=700;
        sun=Group("阳光",transform).gameObject.AddComponent<Light>();sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(48,-32,0);sun.color=C("FFF2DB");sun.shadows=LightShadows.Soft;sun.shadowStrength=.58f;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        root=grid=Group("网格",transform);
        for(int i=-120;i<=120;i++){
            if(i%5!=0)continue;string col="8DAC78";
            B(i,-.04f,0,.025f,.002f,240,col);B(0,-.04f,i,240,.002f,.025f,col);
        }
        guide=B(0,.04f,0,1,.02f,1,"4BAE87");guide.SetParent(transform);
        guide.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        guide.gameObject.SetActive(false);
        if(testing){Directory.CreateDirectory(SaveRoot);Seed(false);}else {Directory.CreateDirectory(SaveRoot);if(!Load(0))Seed();}category=5;
        Frame();EditCamera();Rebuild();Thumbnails();
        if(testing)StartCoroutine(Check());
    }
    void Frame(){
        if(plan.rooms.Count==0){center=Vector3.zero;zoom=7;return;}
        var b=plan.rooms[0].Area;
        foreach(var r in plan.rooms)b=Rect.MinMaxRect(Mathf.Min(b.xMin,r.x),Mathf.Min(b.yMin,r.z),Mathf.Max(b.xMax,r.x+r.w),Mathf.Max(b.yMax,r.z+r.d));
        center=new Vector3(b.center.x,.86f,b.center.y);
        zoom=Mathf.Clamp(Mathf.Max(b.height*.5f+1.2f,b.width*.32f+1.18f),3,165);
    }
    void EditCamera(){
        cam.orthographic=true;cam.rect=new Rect(0,144/H,vw/W,(H-222)/H);cam.orthographicSize=zoom;
        cam.transform.rotation=Quaternion.Euler(flat?90:tilt,flat?0:yaw,0);
        cam.transform.position=center-cam.transform.forward*280;Cutaway();
    }
    void Cancel(){
        if(ghost){ghost.gameObject.SetActive(false);Destroy(ghost.gameObject);}
        if(source>=0&&source<models.Count)models[source].gameObject.SetActive(true);
        source=-1;hand=null;placing=dragRoom=building=movingRoom=dragged=false;confirm=0;
        if(guide)guide.gameObject.SetActive(false);
    }
    void Pick(Item it,int index){
        Cancel();hand=it.Copy();source=index;placing=index<0;dragOffset=Vector2.zero;
        if(source>=0){dragOffset=new Vector2(hand.x,hand.z)-pointer;models[source].gameObject.SetActive(false);}
        root=ghost=Group("摆放预览",transform);Furnish(hand);Pose(ghost,hand);root=world;
    }
    void Buy(int id){
        selected=-1;
        partIndex=0;showRoof=false;var buy=new Item{kind=id,tint=id>=20?2:new[]{0,2,2,3,1,2,2,2,2,1,4,1,0,3,2,2,3,1,0,1}[id],on=Smart(id)};if(id>=32)buy.parts=new System.Collections.Generic.List<Part>{NewPart(id-32)}; Pick(buy,-1);
        Say("移动鼠标预览，R 旋转，单击放下，Esc 取消");
    }
    static bool Smart(int k)=>k==2||k==3||k==15||k==19;
    static float Snap(float n)=>Mathf.Round(n*4)*.25f;
    void Highlight(Rect b,bool ok,bool neutral=false){
        guide.gameObject.SetActive(true);guide.position=new Vector3(b.center.x,.043f,b.center.y);
        guide.localScale=new Vector3(b.width+.07f,.013f,b.height+.07f);
        guide.GetComponent<Renderer>().sharedMaterial=Mat(neutral?"E6B36A":ok?"4DB48C":"D75542");
    }
    Rect PreviewRoom(){
        var a=anchor;var b=new Vector2(Mathf.Round(pointer.x),Mathf.Round(pointer.y));
        if(movingRoom){
            var r=plan.rooms[room];return new Rect(r.x+b.x-a.x,r.z+b.y-a.y,r.w,r.d);
        }
        return Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y),Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y));
    }
    void Rotate(){
        if(hand!=null)hand.turn=(hand.turn+1)%4;
        else if(selected>=0){var copy=plan.items[selected].Copy();copy.turn=(copy.turn+1)%4;Place(copy,selected);}
    }
    void Edit(){
        if(Input.GetKeyDown(KeyCode.Escape)){Cancel();selected=-1;return;}
        if(Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl)){
            if(Input.GetKeyDown(KeyCode.Z))History(true);
            if(Input.GetKeyDown(KeyCode.Y))History(false);
            if(Input.GetKeyDown(KeyCode.S))Save(slot);
            return;
        }
        if(Input.GetKeyDown(KeyCode.H))showRoof=!showRoof; if(Input.GetKeyDown(KeyCode.R))Rotate();
        if(hand==null&&Input.GetKeyDown(KeyCode.Delete))RemoveItem();
        if(Input.GetKeyDown(KeyCode.C)&&selected>=0&&hand==null)Pick(plan.items[selected],-1);
        if(Input.GetKeyDown(KeyCode.Space))Frame();
        if(Canvas){
            if(Input.GetMouseButton(1)){flat=false;yaw+=Input.GetAxis("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxis("Mouse Y")*2,21,82);}
            if(Input.GetMouseButton(2))center-=(cam.transform.right*Input.GetAxis("Mouse X")+Vector3.ProjectOnPlane(cam.transform.up,Vector3.up).normalized*Input.GetAxis("Mouse Y"))*.04f*zoom;
            zoom=Mathf.Clamp(zoom*Mathf.Pow(.88f,Input.mouseScrollDelta.y),1.4f,165);
        }
        center+=(cam.transform.right*Input.GetAxisRaw("Horizontal")+Vector3.ProjectOnPlane(cam.transform.up,Vector3.up).normalized*Input.GetAxisRaw("Vertical"))*Time.deltaTime*zoom;
        EditCamera();
        if(!Canvas){
            guide.gameObject.SetActive(false);
            if(ghost)ghost.gameObject.SetActive(false);
            if(Input.GetMouseButtonUp(0)&&(source>=0||dragRoom))Cancel();
            return;
        }
        var ray=cam.ScreenPointToRay(Input.mousePosition);
        if(new Plane(Vector3.up,Vector3.zero).Raycast(ray,out float dist)){
            var p=ray.GetPoint(dist);pointer=new Vector2(p.x,p.z);
        }
        bool click=Canvas&&Input.GetMouseButtonDown(0),up=Input.GetMouseButtonUp(0);
        guide.gameObject.SetActive(false);
        if(building||movingRoom){
            if(click){anchor=new Vector2(Mathf.Round(pointer.x),Mathf.Round(pointer.y));dragRoom=true;}
            if(dragRoom){
                Rect b=PreviewRoom();valid=ValidRoom(b,movingRoom?room:-1);Highlight(b,valid);
                if(up){
                    dragRoom=false;
                    if(!Canvas){Cancel();return;}
                    if(movingRoom){ChangeRoom((int)b.x,(int)b.y,(int)b.width,(int)b.height,true);Cancel();}
                    else AddRoom(b);
                }
            }return;
        }
        if(hand==null&&click){partIndex=0;
            confirm=0;selected=-1;room=plan.rooms.FindIndex(r=>r.Area.Contains(pointer));
            if(Physics.Raycast(ray,out var hit,600)&&picks.TryGetValue(hit.collider,out int idx)){
                selected=idx;room=Owner(plan.items[idx].Box);down=Input.mousePosition;Pick(plan.items[idx],idx);
            }
        }
        if(hand!=null){
            if(source>=0&&(Input.mousePosition-down).sqrMagnitude>16)dragged=true;
            hand.x=Snap(pointer.x+dragOffset.x);hand.z=Snap(pointer.y+dragOffset.y);
            valid=Fits(hand,source);
            ghost.gameObject.SetActive(Canvas);Pose(ghost,hand);
            if(Canvas)Highlight(hand.Box,valid);
            if((placing&&click)||(!placing&&up)){
                var it=hand;int idx=source;bool apply=Canvas&&(placing||dragged);
                Cancel();if(apply)Place(it,idx);
            }
        }else if(selected>=0&&plan.items[selected].kind!=13)Highlight(plan.items[selected].Box,true,true);
    }
    bool Free(Vector2 p){
        if(Mathf.Abs(p.x)>120||Mathf.Abs(p.y)>120)return false;
        foreach(var b in barriers)if(p.x>b.xMin-.14f&&p.x<b.xMax+.14f&&p.y>b.yMin-.14f&&p.y<b.yMax+.14f)return false;
        foreach(var i in plan.items)if(!Ground(i)&&i.kind!=25&&i.kind!=29){
            Rect b=i.Box;if(p.x>b.xMin-.17f&&p.x<b.xMax+.17f&&p.y>b.yMin-.17f&&p.y<b.yMax+.17f)return false;
        }
        return true;
    }
    void Enter(int index){
        if(plan.rooms.Count==0||outside){outside=false;OutdoorWalk();return;}
        for(int k=0;k<plan.rooms.Count;k++){
            int n=(index+k)%plan.rooms.Count;var r=plan.rooms[n];float best=99999;Vector2 point=default;
            for(float x=r.x+.25f;x<r.x+r.w;x+=.25f)for(float z=r.z+.25f;z<r.z+r.d;z+=.25f){
                var p=new Vector2(x,z);float score=(p-(r.Area.center-Vector2.up*r.d*.29f)).sqrMagnitude;
                if(score<best&&Free(p)){best=score;point=p;}
            }
            if(best<99999){
                Cancel();room=n;selected=-1;walk=true;flat=false;
                grid.gameObject.SetActive(false);cam.orthographic=false;cam.fieldOfView=72;cam.rect=new Rect(0,0,1,1);
                cam.transform.position=new Vector3(point.x,1.56f,point.y);look=0;pitch=11;cam.transform.rotation=Quaternion.Euler(pitch,look,0);Cutaway();return;
            }
        }Say("没有站立空间，请先移走部分家具");
    }
    void Leave(){walk=false;grid.gameObject.SetActive(true);EditCamera();}
    void Mood(int mode){
        string old=Snapshot();
        plan.night=mode==1||mode==2;
        foreach(var a in plan.items)if(Smart(a.kind)){
            a.on=mode==0?(a.kind==3||a.kind==15):mode==1?(a.kind==2||a.kind==19):mode==2&&a.kind==15;
        }
        Record(old);Say(new[]{"回家 · 照明开启","观影 · 电视与风扇开启","晚安 · 保留台灯","离家 · 设备关闭"}[mode]);
    }
    void Walk(){
        if(plan.rooms.Count>0&&Input.GetKeyDown(KeyCode.Tab))Enter((room+1)%plan.rooms.Count);
        if(Input.GetMouseButton(1)){look+=3*Input.GetAxis("Mouse X");pitch=Mathf.Clamp(pitch-3*Input.GetAxis("Mouse Y"),-78,78);}
        cam.transform.rotation=Quaternion.Euler(pitch,look,0);
        var p=cam.transform.position;
        var delta=Quaternion.Euler(0,look,0)*Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1)*(Input.GetKey(KeyCode.LeftShift)?7:2.7f)*Mathf.Min(.045f,Time.deltaTime);
        if(Free(new Vector2(p.x+delta.x,p.z)))p.x+=delta.x;
        if(Free(new Vector2(p.x,p.z+delta.z)))p.z+=delta.z;
        cam.transform.position=p;room=plan.rooms.FindIndex(r=>r.Area.Contains(new Vector2(p.x,p.z)));
        hover=-1;
        if(Mouse.y>75&&Physics.Raycast(cam.ScreenPointToRay(Input.mousePosition),out var hit,8)&&picks.TryGetValue(hit.collider,out int i)&&Smart(plan.items[i].kind)){
            hover=i;
            if(Input.GetMouseButtonDown(0))Toggle(i);
        }
    }
    void Toggle(int i){string old=Snapshot();plan.items[i].on=!plan.items[i].on;Record(old);}
    void Update(){
        if(!testing){
            if(Input.GetKeyDown(KeyCode.F)||walk&&Input.GetKeyDown(KeyCode.Escape)){if(walk)Leave();else Enter(Mathf.Max(0,room));}
            else if(walk)Walk();else Edit();
            if(hand==null&&!dragRoom)for(int j=0;j<4;j++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+j)))Mood(j);
            if(Input.GetKeyDown(KeyCode.N)){plan.night=!plan.night;dirty=true;Rebuild();}
            if(Time.unscaledTime>saveTime&&dirty){Save(0);saveTime=Time.unscaledTime+12;}
        }
        sun.intensity=plan.night?.18f:.65f;
        RenderSettings.ambientLight=C(plan.night?"455472":"969A9C");
        cam.backgroundColor=C(plan.night?"223849":"BBDCE6");
        foreach(var t in fans)t.Rotate(0,0,Time.deltaTime*330);
    }
}

