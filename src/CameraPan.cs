using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

internal static class CameraPan {
    internal static readonly string[] Directions={"UP","LEFT","RIGHT","DOWN"};
    static readonly int[] Arrows={0xc8,0xcb,0xcd,0xd0};
    static readonly string[] keys=new string[4];
    static CameraPan(){Reset();}
    internal static void Reset(){for(int i=0;i<4;i++)keys[i]="KEY_"+Directions[i];}
    internal static string Id(int index){return "MOVE_CAMERA_"+Directions[index];}
    internal static string Key(int index){return keys[index];}
    internal static int Index(string id){return Array.FindIndex(Directions,d=>"MOVE_CAMERA_"+d==id);}
    internal static void Set(int index,string key){keys[index]=key;}
    internal static bool Assigned(string key){return key!="KEY_NONE" && keys.Contains(key);}
    internal static string Metadata(){
        return String.Concat(Directions.Select((d,i)=>"; CmdPause pan "+d+" "+keys[i]+"\r\n"));
    }
    internal static string Load(string data){
        Reset();
        return Regex.Replace(data,@"(?m)^; CmdPause pan (UP|LEFT|RIGHT|DOWN) (\w+)\r?\n",m=>{
            var key=m.Groups[2].Value;
            if(new PauseBinding(key,"NONE").Valid)Set(Array.IndexOf(Directions,m.Groups[1].Value),key);
            return "";
        });
    }
    // Pass normal arrow bindings through untouched. Translate only custom bindings.
    internal static int Target(int scan,Keys mods){
        if(mods!=Keys.None)return -1;
        string key=PauseBinding.FromScan(scan);
        int index=Array.IndexOf(keys,key);
        if(index>=0)return Arrows[index]==scan?-1:Arrows[index];
        return Array.IndexOf(Arrows,scan)>=0?0:-1;
    }
}

internal sealed class CameraKeys {
    readonly Dictionary<int,int> held=new Dictionary<int,int>();
    internal const uint Marker=0x4350414e;
    [DllImport("user32.dll")] static extern void keybd_event(byte vk,byte scan,uint flags,UIntPtr marker);
    static void Send(int arrow,bool down){
        if(arrow==0)return;
        byte vk=(byte)(arrow==0xc8?38:arrow==0xcb?37:arrow==0xcd?39:40);
        keybd_event(vk,(byte)(arrow&127),down?1u:3u,(UIntPtr)Marker);
    }
    internal bool Route(int scan,bool down,bool active,Keys mods){
        int arrow;
        if(held.TryGetValue(scan,out arrow)){
            if(!down){held.Remove(scan);Send(arrow,false);}
            return true;
        }
        if(!active||!down)return false;
        arrow=CameraPan.Target(scan,mods);
        if(arrow<0)return false;
        held.Add(scan,arrow);Send(arrow,true);return true;
    }
    internal void Release(){foreach(int arrow in held.Values)Send(arrow,false);held.Clear();}
}
