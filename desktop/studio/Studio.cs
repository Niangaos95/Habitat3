using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Studio : MonoBehaviour
{
    public Shader shader;
    [Serializable] public class Room {
        public int x,z,w,d,floor,wall;
        public int yard; public string name;
        public Rect Area=>new Rect(x,z,w,d);
    }
    [Serializable] public class Item {
        public int kind,turn,tint;
        public float x,z;
        public bool on;
        public List<Part> parts; public Item Copy()=> JsonUtility.FromJson<Item>(JsonUtility.ToJson(this));
        public Rect Box{
            get{
                if(kind>=32 && parts!=null && parts.Count>0)return BoundsOf(this); var size=sizes[kind];
                if(turn%2!=0)size=new Vector2(size.y,size.x);
                return new Rect(new Vector2(x,z)-size*.5f,size);
            }
        }
    }
    [Serializable] public class Plan{
        public int version=4;
        public List<Room> rooms=new List<Room>();
        public List<Item> items=new List<Item>();
        public bool night;
    }
    static string[] names={"三人沙发","圆茶几","电视柜","落地灯","双人床","床头柜","大衣柜","书架","餐桌","餐椅","冰箱","洗菜台","绿植","地毯","书桌","台灯柜","浴缸","洗手台","矮凳","循环扇","香樟","云杉","花圃","矮篱","木栅栏","拱门","石板路","庭院灯","长椅","凉亭","水池","菜畦","方块","圆柱","球体","斜板"};
    static Vector2[] sizes={
        new Vector2(2.5f,1),Vector2.one,new Vector2(2,.5f),Vector2.one*.5f,
        new Vector2(2,2.5f),Vector2.one*.5f,new Vector2(1.5f,.75f),new Vector2(1.5f,.5f),
        new Vector2(2,1),Vector2.one*.5f,Vector2.one,new Vector2(1.5f,.75f),
        Vector2.one*.75f,new Vector2(3,2),new Vector2(1.5f,.75f),Vector2.one*.5f,
        new Vector2(2,1),new Vector2(1,.75f),new Vector2(1,.5f),Vector2.one*.5f,new Vector2(2,2),new Vector2(1.5f,1.5f),new Vector2(2,1),new Vector2(2,.5f),new Vector2(2,.25f),new Vector2(2,.5f),Vector2.one,Vector2.one*.5f,new Vector2(2,.75f),new Vector2(3,3),new Vector2(3,2),new Vector2(2,1),Vector2.one,Vector2.one,Vector2.one,Vector2.one};
    readonly string[] palette={"CC7449","397572","D8AD78","EDE2CA","56718D","A3AC80","854E50","364653"};
    readonly string[] floors={"CDA57F","E8D1A4","9C765D","B4C4BE","D7D7D0"};
    readonly string[] walls={"E7DDC9","44716C","B97355","72899A","D2AB85","91A584"};
    Plan plan=new Plan();
    readonly List<string> undo=new List<string>(),redo=new List<string>();
    int selected=-1,room=-1,slot=1;
    string msg="示例户型可体验完整庭院  ·  按 H 展示屋顶";
    float until=12;
    void Say(string s){msg=s;until=Time.unscaledTime+4;}
    string Snapshot()=>JsonUtility.ToJson(plan);
    void Record(string before){
        if(before==Snapshot())return;
        undo.Add(before);if(undo.Count>60)undo.RemoveAt(0);redo.Clear();
        Rebuild();dirty=true;
    }
    void History(bool back){
        var from=back?undo:redo;var to=back?redo:undo;
        if(from.Count==0){Say(back?"没有可撤销的操作":"没有可重做的操作");return;}
        to.Add(Snapshot());plan=JsonUtility.FromJson<Plan>(from[from.Count-1]);from.RemoveAt(from.Count-1);
        Cancel();selected=room=-1;dirty=true;Rebuild();Say(back?"已撤销":"已重做");
    }
    static bool Contains(Rect a,Rect b)=>b.xMin>=a.xMin && b.xMax<=a.xMax && b.yMin>=a.yMin && b.yMax<=a.yMax;
    int Owner(Rect box)=>plan.rooms.FindIndex(r=>Contains(r.Area,box));
    bool Fits(Item it,int skip=-1){
        var bounds=it.Box; if(!InWorld(bounds)||plan.rooms.Exists(r=>r.yard==0 && r.Area.Overlaps(bounds)&&!Contains(r.Area,bounds)))return false;
        for(int i=0;i<plan.items.Count;i++){
            var other=plan.items[i];
            if(i!=skip && Ground(it)==Ground(other) && it.Box.Overlaps(other.Box))return false;
        }
        return true;
    }
    bool ValidRoom(Rect b,int skip){
        if(b.width<2||b.height<2||b.width>64||b.height>64||!InWorld(b))return false;
        for(int i=0;i<plan.rooms.Count;i++)if(i!=skip&&b.Overlaps(plan.rooms[i].Area))return false;
        return true;
    }
    void AddRoom(Rect b){
        if(!ValidRoom(b,-1)){Say("房间至少 2 × 2 米，不能与其他房间重叠");return;}
        if(plan.items.Exists(i=>b.Overlaps(i.Box)&&!Contains(b,i.Box))){Say("边界穿过物品，请调整范围");return;} string old=Snapshot();
        plan.rooms.Add(new Room{x=(int)b.x,z=(int)b.y,w=(int)b.width,d=(int)b.height,yard=yardMode,name=yardMode==0?"房间 "+(plan.rooms.Count+1):yardMode==1?"前院":"后院",wall=1});
        room=plan.rooms.Count-1;selected=-1;Record(old);Cancel();Say("已建好房间 · 相邻房间自动留出通道");
    }
    void ChangeRoom(int x,int z,int w,int d,bool move){
        if(room<0)return;
        var r=plan.rooms[room];var b=new Rect(x,z,w,d);
        if(!ValidRoom(b,room)){Say("空间不足、越界或房间重叠");return;}
        var owned=plan.items.FindAll(i=>Contains(r.Area,i.Box)); if(plan.items.Exists(i=>!owned.Contains(i)&&b.Overlaps(i.Box))){Say("目标位置有物品");return;}
        if(!move&&owned.Exists(i=>!Contains(b,i.Box))){Say("请先移开靠近这面墙的家具");return;}
        string old=Snapshot();
        if(move)foreach(var it in owned){it.x+=x-r.x;it.z+=z-r.z;}
        r.x=x;r.z=z;r.w=w;r.d=d;Record(old);
    }
    void Place(Item it,int skip){
        if(!Fits(it,skip)){Say("放不下，请避开墙体与其他家具");return;}
        string old=Snapshot();
        if(skip<0){plan.items.Add(it);selected=plan.items.Count-1;}
        else{plan.items[skip]=it;selected=skip;}
        room=Owner(it.Box);Record(old);
    }
    void RemoveItem(){
        if(selected<0)return;
        string old=Snapshot();plan.items.RemoveAt(selected);selected=-1;Record(old);
    }
    void Seed(bool garden=true){
        plan=new Plan();
        plan.rooms.Add(new Room{name="客厅",x=-3,z=-3,w=6,d=6,wall=1});
        plan.rooms.Add(new Room{name="卧室",x=3,z=-3,w=5,d=6,wall=0,floor=1});
        plan.rooms.Add(new Room{name="餐厨",x=-8,z=-3,w=5,d=6,wall=4,floor=3});
        void Put(int k,float x,float z,int t=0,int c=0,bool on=false){
            var it=new Item{kind=k,x=x,z=z,turn=t,tint=c,on=on};
            if(!Fits(it))throw new Exception("Invalid preset "+k);plan.items.Add(it);
        }
        Put(13,0,-.25f,0,3);Put(0,0,-1.75f,2);Put(1,0,-.25f,0,2);Put(2,0,2.5f,0,2,true);
        Put(12,-2.25f,2.25f,0,0);Put(3,1.75f,-1.75f,0,2,true);Put(7,1.75f,2.5f,0,2);
        Put(4,5.75f,1.25f,0,1);Put(15,7.25f,2,0,2,true);Put(5,4.25f,2,0,2);
        Put(6,7.5f,-1.75f,3,2);Put(18,5.75f,-.75f,0,0);Put(12,3.75f,-2.25f,0,2);
        Put(10,-7.25f,2.25f,0,4);Put(11,-5.75f,2.5f,0,1);Put(11,-4.25f,2.5f,0,1);
        Put(8,-5.5f,-.5f,0,2);Put(9,-7,-.5f,3,1);Put(9,-4,-.5f,1,1);
        Put(9,-5.5f,.5f,0,1);Put(9,-5.5f,-1.5f,2,1);Put(12,-7.25f,-2.25f,0,3); if(garden)Garden();
    }
    bool dirty;
    string SaveRoot=>testing?Path.Combine(Application.dataPath,"StudioTest"):Path.Combine(Application.persistentDataPath,"Studio4"); string PathFor(int n)=>Path.Combine(SaveRoot,n==0?"autosave.json":"home-"+n+".json");
    void Save(int n){
        try{
            Directory.CreateDirectory(SaveRoot);string path=PathFor(n);
            File.WriteAllText(path+".tmp",Snapshot());
            if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");else File.Move(path+".tmp",path);
            if(n==0)dirty=false;else Say("已保存到方案 "+n);
        }catch(Exception ex){Say("保存失败，请检查文件夹权限");Debug.LogWarning(ex.Message);}
    }
    bool Valid(Plan p){
        if(p==null||(p.version!=3&&p.version!=4)||p.rooms==null||p.items==null)return false;
        var previous=plan;plan=p;
        try{
            for(int i=0;i<p.rooms.Count;i++)if(p.rooms[i]==null||!ValidRoom(p.rooms[i].Area,i)||p.rooms[i].wall<0||p.rooms[i].wall>=walls.Length||p.rooms[i].floor<0||p.rooms[i].floor>=floors.Length)return false;
            for(int i=0;i<p.items.Count;i++){
                var it=p.items[i];
                if(it==null||it.kind<0||it.kind>=names.Length||!ValidParts(it)||it.tint<0||it.tint>=palette.Length||!Fits(it,i))return false;
            }
            return true;
        }finally{plan=previous;}
    }
    bool Load(int n){
        try{
            string path=PathFor(n);if(!testing&&!File.Exists(path))path=Path.Combine(Application.persistentDataPath,Path.GetFileName(path));if(!File.Exists(path)){Say("该方案还没有存档");return false;}
            var p=JsonUtility.FromJson<Plan>(File.ReadAllText(path));
            if(!Valid(p))throw new Exception("Invalid plan");
            p.version=4; string old=Snapshot();plan=p;
            if(n!=0){Cancel();selected=room=-1;Record(old);Frame();Say("已读取方案 "+n+"，可撤销");}
            return true;
        }catch(Exception ex){Say("无法读取该方案，请检查存档");Debug.LogWarning(ex.Message);return false;}
    }
    void OnApplicationQuit(){if(dirty&&!testing)Save(0);}
}

