using UnityEngine;
using System.Collections.Generic;
public partial class Studio
{
    readonly Dictionary<string,Material> mats=new Dictionary<string,Material>();
    readonly Dictionary<Collider,int> picks=new Dictionary<Collider,int>();
    readonly List<Transform> models=new List<Transform>();
    readonly List<Rect> barriers=new List<Rect>();
    readonly List<Transform> fans=new List<Transform>();
    readonly List<Transform> sides=new List<Transform>();
    Transform world,root,ghost;
    Material Mat(string hex){
        if(!mats.TryGetValue(hex,out var m)){
            m=new Material(shader);m.color=C(hex);m.SetFloat("_Glossiness",.16f);mats[hex]=m;
        }return m;
    }
    static Color C(string s){ColorUtility.TryParseHtmlString("#"+s,out var col);return col;}
    Transform Group(string n,Transform parent){
        var t=new GameObject(n).transform;t.SetParent(parent,false);return t;
    }
    int picking=-1;
    string overrideColor;
    Transform B(float x,float y,float z,float w,float h,float d,string color,int type=0){
        var g=GameObject.CreatePrimitive(type==0?PrimitiveType.Cube:type==1?PrimitiveType.Cylinder:PrimitiveType.Sphere);
        var t=g.transform;t.SetParent(root,false);t.localPosition=new Vector3(x,y,z);
        t.localScale=new Vector3(w,type==1?h*.5f:h,d);
        g.GetComponent<Renderer>().sharedMaterial=Mat(overrideColor??color);
        var col=g.GetComponent<Collider>();
        if(picking<0)col.enabled=false;else picks[col]=picking;
        return t;
    }
    void Lamp(float h,Color c){
        if(picking<0)return;
        var l=Group("灯光",root).gameObject.AddComponent<Light>();l.transform.localPosition=new Vector3(0,h,-.24f);
        l.color=c;l.range=4.3f;l.intensity=2;l.renderMode=LightRenderMode.ForcePixel;
    }
    void Furnish(Item a){
        string co=palette[a.tint],wood="855A42",linen="FAEED7",dark="253E40",gold="DBAE6A";
        void legs(float x,float z,float h){
            for(int j=0;j<4;j++)B(j<2?x:-x,h*.5f,j%2==0?z:-z,.064f,h,.064f,wood);
        }
        if(a.kind>=20){Outdoor(a,co);return;}switch(a.kind){
        case 0:
            B(0,.28f,0,2.42f,.35f,.95f,co);
            for(int i=-1;i<=1;i++){
                B(i*.72f,.49f,-.08f,.695f,.18f,.74f,co);
                B(i*.72f,.74f,.32f,.7f,.7f,.22f,co).localRotation=Quaternion.Euler(9,0,0);
                if(i!=0){B(i*1.16f,.55f,0,.175f,.44f,.96f,co);B(i*.84f,.79f,.09f,.38f,.4f,.16f,i<0?linen:dark).localRotation=Quaternion.Euler(18,0,i*15);}
            }break;
        case 1:B(0,.24f,0,.55f,.44f,.55f,wood,1);B(0,.48f,0,1,.085f,1,co,1);
            B(-.1f,.55f,.04f,.37f,.05f,.26f,dark).localRotation=Quaternion.Euler(0,18,0);
            B(.22f,.6f,-.13f,.13f,.15f,.13f,linen,1);break;
        case 2:
            B(0,.28f,0,1.99f,.4f,.48f,co);
            for(int j=-1;j<=1;j++)B(j*.65f,.32f,-.245f,.19f,.024f,.02f,gold);
            B(0,.59f,0,.15f,.22f,.09f,dark);B(0,1.16f,0,1.84f,1.06f,.11f,"19242D");
            B(0,1.16f,-.06f,1.76f,.97f,.025f,a.on?"628AAD":"101C26");
            if(a.on){
                B(.31f,1.29f,-.08f,.4f,.4f,.018f,"FFCE80",2);
                B(0,.93f,-.09f,1.75f,.48f,.02f,"30596E",2);B(0,.81f,-.11f,1.75f,.23f,.016f,"294157");
                Lamp(1.2f,C("79CDFF"));
            }break;
        case 3:case 15:
            float top=a.kind==3?1.63f:1.05f;
            if(a.kind==15)B(0,.29f,0,.48f,.56f,.48f,co);
            B(0,.06f,0,.4f,.1f,.4f,dark,1);B(0,top*.5f,0,.034f,top,.034f,gold,1);
            B(0,top,0,.49f,.35f,.49f,a.on?"FFDE97":co,1);
            if(a.on)Lamp(top-.12f,C("FFCB82"));break;
        case 4:
            B(0,.27f,0,1.98f,.45f,2.45f,wood);B(0,.65f,1.16f,2,1.25f,.17f,co);
            B(0,.59f,-.09f,1.95f,.26f,2.26f,linen);B(0,.76f,-.39f,1.97f,.2f,1.7f,co);
            for(int j=-1;j<=1;j+=2)B(.48f*j,.85f,.8f,.87f,.21f,.47f,"FFFAEB");
            B(0,.88f,-.88f,1.99f,.06f,.35f,"D99B69");break;
        case 5:case 6:case 10:
            float w=sizes[a.kind].x,d=sizes[a.kind].y,h=a.kind==5?.58f:a.kind==6?2.24f:1.98f;
            B(0,h*.5f,0,w,h,d-.06f,co);
            if(a.kind==6){B(0,h*.5f,-d*.5f,.014f,h,.02f,wood);
                for(int i=-1;i<=1;i+=2)B(.094f*i,1.09f,-.39f,.036f,.44f,.047f,gold);}
            else{B(0,h*.35f,-d*.5f,w,.014f,.024f,dark);B(.26f*w,h*.57f,-d*.5f,.043f,h*.28f,.056f,gold);}
            break;
        case 7:
            B(0,1,.21f,1.5f,2,.08f,co);
            for(int i=-1;i<=1;i+=2)B(i*.71f,1,0,.07f,2,.5f,co);
            for(int j=0;j<5;j++){
                B(0,.046f+j*.48f,0,1.46f,.066f,.49f,co);
                if(j<4)for(int i=0;i<6;i++){
                    float bh=.24f+.05f*((i+j)%4);
                    B(-.58f+i*.16f+(j%2)*.34f,.08f+j*.48f+bh*.5f,.018f,.138f,bh,.31f,palette[(i+j)%8]);
                }
            }break;
        case 8:case 14:
            float tw=sizes[a.kind].x,td=sizes[a.kind].y;
            legs(tw*.42f,td*.39f,.76f);B(0,.79f,0,tw,.085f,td,co);
            if(a.kind==8){for(int i=-1;i<=1;i+=2)B(.52f*i,.85f,0,.41f,.038f,.41f,linen,1);}
            else{B(0,.85f,0,.7f,.03f,.36f,dark);B(0,1.08f,.19f,.68f,.44f,.04f,"527986");}break;
        case 9:case 18:legs(a.kind==9?.17f:.4f,.17f,.46f);B(0,.49f,0,sizes[a.kind].x,.1f,.5f,co);
            if(a.kind==9)B(0,.77f,.2f,.47f,.57f,.07f,co);break;
        case 11:case 17:
            float sw=sizes[a.kind].x;
            B(0,.46f,0,sw,.91f,.71f,co);B(0,.95f,0,sw,.08f,.75f,linen);
            B(0,1,0,.72f,.03f,.47f,"7B9497");B(0,1.18f,.28f,.048f,.39f,.05f,gold);B(0,1.36f,.19f,.049f,.046f,.23f,gold);
            if(a.kind==17)B(0,1.88f,.3f,.82f,.82f,.06f,"AACACC",2);break;
        case 12:
            B(0,.24f,0,.48f,.48f,.48f,co,1);B(0,.48f,0,.53f,.075f,.53f,co,1);
            for(int i=0;i<11;i++){
                float angle=i*137.5f;
                var leaf=B(0,.77f,0,.21f,.61f+i*.022f,.11f,i%2==0?"47715A":"88A263",2);
                leaf.localRotation=Quaternion.Euler(49-i*3,angle,0);
                leaf.localPosition+=Quaternion.Euler(0,angle,0)*Vector3.forward*.14f;
            }break;
        case 13:B(0,.017f,0,3,.024f,2,co);
            for(int i=-1;i<=1;i+=2)for(int j=0;j<3;j++)B(i*(1.28f+j*.063f),.031f,0,.023f,.004f,1.96f,linen);break;
        case 16:B(0,.32f,0,2,.57f,1,co);B(0,.615f,0,2,.065f,1,linen);
            B(0,.654f,0,1.8f,.02f,.8f,"89C7C3");B(.83f,.78f,0,.066f,.27f,.07f,gold);break;
        case 19:
            B(0,.05f,0,.49f,.09f,.49f,co,1);B(0,.53f,0,.047f,1,.047f,dark);
            var pivot=Group("风轮",root);pivot.localPosition=Vector3.up*1.1f;
            if(a.on&&picking>=0)fans.Add(pivot);
            var old=root;root=pivot;
            for(int j=0;j<5;j++){
                var blade=B(0,0,0,.105f,.25f,.035f,co,2);blade.localRotation=Quaternion.Euler(0,0,j*72);blade.localPosition=blade.localRotation*Vector3.up*.135f;
            }
            B(0,0,-.04f,.14f,.14f,.08f,gold,2);root=old;break;
        }
    }
    void Wall(Room r,int side){
        bool along=side<2;int pos=along?r.z+(side==0?r.d:0):r.x+(side==2?r.w:0);
        int start=along?r.x:r.z,end=start+(along?r.w:r.d);
        int sign=side%2==0?1:-1;
        float at=pos;
        int door=-1000;
        if(along){
            float best=float.MaxValue;
            for(int k=start;k<end;k++){
                float distance=Mathf.Abs(k+.5f-r.Area.center.x);
                if(distance>=best)continue;
                var entry=new Rect(k+.1f,pos-.68f,.8f,1.36f);
                if(plan.rooms.Exists(v=>v!=r&&v.yard==0&&v.Area.Overlaps(entry)))continue;
                if(plan.items.Exists(a=>!Ground(a)&&a.kind!=25&&a.kind!=29&&a.Box.Overlaps(entry)))continue;
                door=k;best=distance;
            }
        }
        for(int j=start;j<end;j++){
            var point=along?new Vector2(j+.5f,pos+sign*.1f):new Vector2(pos+sign*.1f,j+.5f);
            var neighbor=plan.rooms.Find(v=>v.yard==0&&v.Area.Contains(point));
            if(neighbor==null&&along&&j==door){B(j+.5f,2.44f,pos,1,.4f,.13f,"936846"); B(j+.03f,1.12f,pos,.06f,2.24f,.14f,"936846"); B(j+.97f,1.12f,pos,.06f,2.24f,.14f,"936846");continue;} if(neighbor!=null){
                if(sign<0)continue;
                int lo=Mathf.Max(start,along?neighbor.x:neighbor.z),hi=Mathf.Min(end,along?neighbor.x+neighbor.w:neighbor.z+neighbor.d);
                if(j==lo+(hi-lo-1)/2)continue;
            }
            float cx=along?j+.5f:at,cz=along?at:j+.5f;
            var wall=B(cx,1.32f,cz,along?1.002f:.092f,2.64f,along?.092f:1.002f,walls[r.wall]);
            barriers.Add(new Rect(cx-(along?.5f:.05f),cz-(along?.05f:.5f),along?1:.1f,along?.1f:1));
            {
                sides.Add(wall);cut.Add(neighbor!=null?4:side);
            }
        }
    }
    readonly List<int> cut=new List<int>();
    void Cutaway(){
        if(roofs)roofs.gameObject.SetActive(showRoof||walk);for(int i=0;i<sides.Count;i++){
            var t=sides[i];int s=cut[i];
            bool front=s==4||Vector3.Dot(cam.transform.forward,s==0?Vector3.forward:s==1?Vector3.back:s==2?Vector3.right:Vector3.left)<-.015f;
            float h=walk||showRoof?2.64f:flat?.12f:front?.19f:2.64f;
            var size=t.localScale;size.y=h;t.localScale=size;
            var p=t.localPosition;p.y=h*.5f;t.localPosition=p;
        }
    }
    void Rebuild(){
        if(world){world.gameObject.SetActive(false);Destroy(world.gameObject);}
        root=world=Group("户型",transform);
        models.Clear();picks.Clear();sides.Clear();cut.Clear();fans.Clear();barriers.Clear();picking=-1;
        roofs=Group("屋顶",world); B(0,-.12f,0,240,.15f,240,"A1BD87"); foreach(var r in plan.rooms){
            var c=r.Area.center;if(r.yard!=0){Lawn(r);continue;} Roof(r);
            B(c.x,-.16f,c.y,r.w,.26f,r.d,"3B5353");
            B(c.x,-.025f,c.y,r.w,.05f,r.d,floors[r.floor]);
            for(int i=1;i<r.d*2;i++)B(c.x,.001f,r.z+i*.5f,r.w,.002f,.008f,"997E66");
            for(int i=0;i<4;i++)Wall(r,i);
        }
        for(int i=0;i<plan.items.Count;i++){
            var a=plan.items[i];root=Group(names[a.kind],world);models.Add(root);picking=i;
            Pose(root,a);Furnish(a);
        }
        picking=-1;root=world;Cutaway();
    }
    void Pose(Transform t,Item a){
        t.localPosition=new Vector3(a.x,.006f,a.z);t.localRotation=Quaternion.Euler(0,a.turn*90,0);
    }
}

