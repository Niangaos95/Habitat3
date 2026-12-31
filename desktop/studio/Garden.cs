using UnityEngine;
using System.Collections.Generic;
public partial class Studio {
    int yardMode,partIndex;
    bool showRoof,outside;
    Transform roofs;
    static bool Ground(Item i)=>i.kind==13||i.kind==26;
    static bool InWorld(Rect r)=>r.xMin>=-120&&r.yMin>=-120&&r.xMax<=120&&r.yMax<=120;
    [System.Serializable] public class Part {
        public int shape,color;
        public float x,y,z,w,h,d,angle;
    }
    static Part NewPart(int shape)=>new Part{shape=shape,color=2,w=1,d=1,h=shape==3?.15f:1,angle=shape==3?30:0};
    static bool ValidParts(Item a){
        if(a.kind<32)return true;
        if(a.parts==null||a.parts.Count<1||a.parts.Count>64)return false;
        foreach(var p in a.parts)if(p==null||p.shape<0||p.shape>3||p.color<0||p.color>7||p.w<=0||p.d<=0||p.h<=0)return false;
        return true;
    }
    static Rect BoundsOf(Item a){
        float left=999,right=-999,near=999,far=-999;
        foreach(var p in a.parts){
            float angle=p.angle*Mathf.Deg2Rad;
            float depth=Mathf.Abs(Mathf.Cos(angle))*p.d+Mathf.Abs(Mathf.Sin(angle))*p.h;
            var pos=Quaternion.Euler(0,a.turn*90,0)*new Vector3(p.x,0,p.z);
            float w=(a.turn%2==0?p.w:depth)*.5f,d=(a.turn%2==0?depth:p.w)*.5f;
            left=Mathf.Min(left,pos.x-w);right=Mathf.Max(right,pos.x+w);
            near=Mathf.Min(near,pos.z-d);far=Mathf.Max(far,pos.z+d);
        }
        return Rect.MinMaxRect(a.x+left,a.z+near,a.x+right,a.z+far);
    }
    void Outdoor(Item a,string co){
        const string wood="87593E",leaf="437F59",pale="F6DEAF";
        switch(a.kind){
        case 20:case 21:
            B(0,1,0,.24f,2,.24f,wood,1);
            for(int j=0;j<3;j++){
                float w=a.kind==20?1.35f:1.5f-j*.35f;
                B(a.kind==20?(j-1)*.34f:0,1.75f+j*.49f,0,w,1.32f,w,j==0?leaf:j==1?"63985A":"8DAE57",2);
            }break;
        case 22:case 31:
            B(0,.14f,0,2,.28f,1,co);B(0,.29f,0,1.88f,.04f,.88f,"694B36");
            for(int i=0;i<8;i++){
                float x=(i%4-1.5f)*.43f,z=i<4?.2f:-.2f;
                B(x,.43f,z,.37f,.32f,.34f,i%2==0?"679853":"477856",2);
                if(a.kind==22)B(x,.61f,z,.22f,.18f,.22f,i%3==0?"FFF7C9":"E97960",2);
            }break;
        case 23:B(0,.45f,0,2,.9f,.5f,"49785C");B(0,.91f,0,2,.08f,.5f,"679453");break;
        case 24:
            for(int j=0;j<8;j++)B(-.875f+j*.25f,.52f,0,.18f,1.04f,.105f,co);
            for(int j=0;j<2;j++)B(0,.3f+j*.48f,.075f,2,.09f,.08f,wood);break;
        case 25:case 29:
            bool big=a.kind==29;
            foreach(int sign in new[]{-1,1}){
                B(sign*(big?1.3f:.87f),1.2f,big?1.3f:0,.17f,2.4f,.17f,wood);
                if(big)B(sign*1.3f,1.2f,-1.3f,.17f,2.4f,.17f,wood);
            }
            B(0,2.42f,0,big?3:2,.15f,big?3:.5f,co);
            for(int j=0;j<7;j++)B((j-3)*(big?.45f:.28f),2.55f,0,.13f,.14f,big?3:.5f,wood);break;
        case 26:B(0,.003f,0,.96f,.02f,.96f,co);break;
        case 27:B(0,.68f,0,.09f,1.36f,.09f,"334648",1);B(0,1.54f,0,.42f,.45f,.42f,pale,2);B(0,1.77f,0,.46f,.08f,.46f,co,1);if(plan.night)Lamp(1.5f,C("FFCE85"));break;
        case 28:
            for(int i=-1;i<=1;i+=2)B(i*.75f,.25f,0,.14f,.5f,.58f,"465757");
            for(int j=0;j<4;j++)B(0,.51f,-.27f+j*.18f,2,.1f,.15f,co);
            B(0,.8f,.32f,2,.55f,.09f,co);break;
        case 30:B(0,.1f,0,3,.2f,2,"D9C9AA");B(0,.205f,0,2.76f,.025f,1.76f,"4EA6AE");
            for(int j=0;j<4;j++)B(.64f+.22f*(j%2),.23f,.18f+j*.14f,.29f,.02f,.28f,leaf,1);break;
        default:
            foreach(var p in a.parts??new List<Part>{NewPart(a.kind-32)}){
                float rad=p.angle*Mathf.Deg2Rad;
                float mid=(p.h*Mathf.Abs(Mathf.Cos(rad))+p.d*Mathf.Abs(Mathf.Sin(rad)))*.5f;
                B(p.x,p.y+mid,p.z,p.w,p.h,p.d,palette[p.color],p.shape==3?0:p.shape).localRotation=Quaternion.Euler(p.angle,0,0);
            }break;
        }
    }
    void Lawn(Room r){
        var c=r.Area.center;
        B(c.x,-.02f,c.y,r.w,.03f,r.d,new[]{"9BBF75","A9C982","719D74","C3AD87","BEBDB1"}[r.floor]);
        for(int j=0;j<2;j++){
            B(c.x,0,r.z+j*r.d,r.w,.012f,.06f,"E2D5AE");
            B(r.x+j*r.w,0,c.y,.06f,.012f,r.d,"E2D5AE");
        }
    }
    void Roof(Room r){
        root=roofs;
        var c=r.Area.center;
        float rise=Mathf.Min(2.1f,r.d*.24f),half=r.d*.5f+.15f;
        float angle=Mathf.Atan2(rise,half)*Mathf.Rad2Deg;
        foreach(int s in new[]{-1,1}){
            var t=B(c.x,2.65f+rise*.5f,c.y+s*half*.5f,r.w+.08f,.14f,Mathf.Sqrt(half*half+rise*rise),"AD5D42");
            t.localRotation=Quaternion.Euler(s*angle,0,0);
            for(int j=1;j<8;j++)B(c.x,2.74f+rise*(1-j/8f),c.y+s*half*j/8f,r.w+.1f,.045f,.05f,"88442E");
            for(int j=0;j<16;j++)B(c.x+s*r.w*.5f,2.64f+rise*(j+.5f)/16,.0f+c.y,.08f,rise/16+.005f,2*half*(1-j/16f),walls[r.wall]);
        }
        B(c.x,2.75f+rise,c.y,r.w+.1f,.13f,.18f,"663F36");root=world;
    }
    void Garden(){
        plan.rooms.Add(new Room{x=-9,z=-10,w=18,d=7,name="前院",yard=1});
        plan.rooms.Add(new Room{x=-9,z=3,w=18,d=7,name="后院",yard=2,floor=1});
        void Put(int k,float x,float z,int tint=2,int t=0){
            var a=new Item{kind=k,x=x,z=z,tint=tint,turn=t};
            if(Fits(a))plan.items.Add(a);
        }
        for(int i=0;i<7;i++)Put(26,-.5f,-3.5f-i,3);
        for(int i=-8;i<=8;i+=2)if(i!=0)Put(24,i,-9.75f,3);
        Put(25,0,-9.7f);Put(20,-6,-6);Put(20,6,-6);Put(22,-2,-5);Put(22,3,-5);
        Put(27,-1.5f,-8,7);Put(27,1.5f,-8,7);Put(28,-3,-7);Put(29,-5,6);Put(30,2,6);
        Put(21,-8,8);Put(21,7,7);Put(31,5,4);Put(31,5,5.25f);Put(28,2,8);
    }
    void OutdoorWalk(){
        Vector2 pos=new Vector2(center.x,center.z);
        for(int n=0;n<400;n++){
            float angle=n*2.4f;
            var p=pos+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Mathf.Sqrt(n)*.65f;
            if(!Free(p)||plan.rooms.Exists(r=>r.yard==0&&r.Area.Contains(p)))continue;
            Cancel();walk=true;selected=room=-1;grid.gameObject.SetActive(false);
            cam.orthographic=false;cam.fieldOfView=72;cam.rect=new Rect(0,0,1,1);
            cam.transform.position=new Vector3(p.x,1.56f,p.y);look=yaw;pitch=9;
            cam.transform.rotation=Quaternion.Euler(pitch,look,0);Cutaway();return;
        }
        Say("请将视野中心移到空地");
    }
}
