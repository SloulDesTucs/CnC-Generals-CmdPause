using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

internal sealed class PauseBinding {
    internal const string Id="TACTICAL_PAUSE";
    internal static readonly PauseBinding Default=new PauseBinding("KEY_SPACE","NONE");
    internal readonly string Key,Modifier;
    internal PauseBinding(string key,string modifier){Key=key;Modifier=modifier;}
    // Zero Hour reads physical keys. Scan codes keep the binding consistent across keyboard layouts.
    static readonly Dictionary<string,int> scans=BuildScans();
    static Dictionary<string,int> BuildScans(){
        var result=new Dictionary<string,int>();
        Action<int,string> row=(start,names)=>{foreach(var name in names.Split(' '))result["KEY_"+name]=start++;};
        row(2,"1 2 3 4 5 6 7 8 9 0 MINUS EQUAL BACKSPACE TAB Q W E R T Y U I O P LBRACKET RBRACKET ENTER");
        row(30,"A S D F G H J K L");row(43,"BACKSLASH Z X C V B N M COMMA PERIOD SLASH");
        row(57,"SPACE");row(59,"F1 F2 F3 F4 F5 F6 F7 F8 F9 F10");row(87,"F11 F12");
        row(72,"KP8");row(75,"KP4 KP5 KP6");row(80,"KP2");row(0xb5,"KPSLASH");
        row(0xc8,"UP");row(0xcb,"LEFT");row(0xcd,"RIGHT");row(0xd0,"DOWN");row(0xd3,"DEL");
        return result;
    }
    internal static string FromScan(int scan){return scans.FirstOrDefault(p=>p.Value==scan).Key;}
    internal bool Valid {get{return (Key=="KEY_NONE" && Modifier=="NONE") || scans.ContainsKey(Key) && (Modifier=="NONE" || Modifier.Split('_').All(m=>m=="CTRL"||m=="ALT"||m=="SHIFT")) && !(Key=="KEY_F4" && Modifier.Contains("ALT"));}}
    internal Keys Required {get{
        Keys result=Keys.None;
        foreach(var m in Modifier.Split('_')){if(m=="SHIFT")result|=Keys.Shift;if(m=="CTRL")result|=Keys.Control;if(m=="ALT")result|=Keys.Alt;}
        return result;
    }}
    internal bool Matches(int scan,Keys modifiers){return Key!="KEY_NONE" && scan==scans[Key] && modifiers==Required;}
}
