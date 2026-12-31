using UnityEngine;
public partial class Studio {
    void BeginPlot(int mode){
        Cancel();yardMode=mode;showRoof=false;flat=true;building=true;selected=room=-1;
        Say("在空地拖出矩形，边长 2 至 64 米。Esc 取消");
    }
    void ModelPanel(float x,Item a){
        partIndex=Mathf.Clamp(partIndex,0,a.parts.Count-1);
        var copy=a.Copy();
        var p=copy.parts[partIndex];
        if(Btn(x,182,40,"‹")){partIndex=(partIndex+a.parts.Count-1)%a.parts.Count;return;}
        Label(x+42,185,174,names[32+p.shape]+"   "+(partIndex+1)+" / "+a.parts.Count,16,"F4E6CB",true);
        if(Btn(x+220,182,42,"›")){partIndex=(partIndex+1)%a.parts.Count;return;}
        bool changed=false;
        for(int j=0;j<4;j++){
            if(Btn(x+66*j,223,62,"+"+names[j+32])){
                if(copy.parts.Count>=64){Say("每个模型最多 64 个部件");return;}
                var extra=NewPart(j);extra.x=p.x;extra.z=p.z;
                float rad=p.angle*Mathf.Deg2Rad;
                extra.y=p.y+p.h*Mathf.Abs(Mathf.Cos(rad))+p.d*Mathf.Abs(Mathf.Sin(rad));
                copy.parts.Add(extra);partIndex=copy.parts.Count-1;changed=true;
            }
        }
        float Adjust(int col,int row,string label,float value,float min,float max,float step=.1f){
            float l=x+col*134,t=265+row*40;
            if(Btn(l,t,29,"−")){value-=step;changed=true;}
            if(Btn(l+98,t,29,"+")){value+=step;changed=true;}
            Label(l+29,t+2,69,label+value.ToString("0.##"),13,"F4EFDE",true);
            return Mathf.Clamp(Mathf.Round(value*100)/100,min,max);
        }
        p.w=Adjust(0,0,"宽",p.w,.1f,24);p.d=Adjust(1,0,"深",p.d,.1f,24);
        p.h=Adjust(0,1,"高",p.h,.1f,24);p.y=Adjust(1,1,"升",p.y,0,64);
        p.x=Adjust(0,2,"X ",p.x,-24,24);p.z=Adjust(1,2,"Z ",p.z,-24,24);
        p.angle=Adjust(0,3,"倾°",p.angle,-90,90,15);
        if(Btn(x+134,385,128,"删除此部件")){
            if(copy.parts.Count==1){Say("仅剩一个部件，请使用删除整体");return;}
            copy.parts.RemoveAt(partIndex);changed=true;
        }
        for(int j=0;j<8;j++){
            float l=x+j*33;
            if(p.color==j)Bar(l-2,425,32,32,"FFFFFF");
            Bar(l,427,28,28,palette[j]);
            if(GUI.Button(new Rect(l,427,28,28),"",GUIStyle.none)){p.color=j;changed=true;}
        }
        if(changed){Place(copy,selected);return;}
        if(Btn(x,467,80,"旋转 R"))Rotate();
        if(Btn(x+86,467,84,"复制 C"))Pick(a,-1);
        if(Btn(x+176,467,86,"删除整体")&&Sure(6)){Cancel();RemoveItem();}
        Label(x,505,264,"尺寸单位为米  ·  X / Z 为部件偏移",13,"C1D8CB");
    }
}
