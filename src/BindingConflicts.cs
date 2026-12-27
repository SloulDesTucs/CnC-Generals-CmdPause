using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

partial class Launcher {
    static Dictionary<string,PauseBinding> Bindings(){
        var result=new Dictionary<string,PauseBinding>();
        foreach(var text in maps)foreach(Match block in blocks.Matches(text)){
            if(key.IsMatch(block.Value)&&mod.IsMatch(block.Value))
                result[block.Groups[1].Value]=new PauseBinding(key.Match(block.Value).Groups[2].Value,mod.Match(block.Value).Groups[2].Value);
        }
        result[PauseBinding.Id]=pause;
        for(int i=0;i<4;i++)result[CameraPan.Id(i)]=new PauseBinding(CameraPan.Key(i),"NONE");
        return result;
    }
    static string Partner(string id){
        string other=id.StartsWith("BEGIN_")?"END_"+id.Substring(6):id.StartsWith("END_")?"BEGIN_"+id.Substring(4):"";
        return Bindings().ContainsKey(other)?other:null;
    }
    static List<string> Conflicts(string id,string kv,string mv){
        if(kv=="KEY_NONE")return new List<string>();
        var required=new PauseBinding(kv,mv).Required;
        string partner=Partner(id);
        return Bindings().Where(p=>p.Key!=id && p.Key!=partner && p.Value.Key==kv && p.Value.Required==required).Select(p=>p.Key).ToList();
    }
    static void SetBinding(string id,string kv,string mv){
        if(id==PauseBinding.Id)pause=new PauseBinding(kv,mv);
        else if(CameraPan.Index(id)>=0)CameraPan.Set(CameraPan.Index(id),kv);
        else maps=maps.Select(s=>blocks.Replace(s,b=>b.Groups[1].Value==id?mod.Replace(key.Replace(b.Value,m=>m.Groups[1].Value+kv),m=>m.Groups[1].Value+mv):b.Value)).ToArray();
    }
    static void SetBindingPair(string id,string kv,string mv){
        string partner=Partner(id);SetBinding(id,kv,mv);
        if(partner!=null)SetBinding(partner,kv,mv);
    }
    static bool ConfirmReassignment(Form owner,string id,string shortcut,List<string> conflicts){
        using(var dialog=new Form{Text="Shortcut already assigned",ClientSize=new System.Drawing.Size(530,320),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=Paper,ForeColor=Ink,Font=Face(10)}){
            LabelAt(dialog,shortcut+" is already assigned to",20,16,490,30,12,true);
            var list=new ListBox{Bounds=new System.Drawing.Rectangle(20,51,490,130)};
            list.Items.AddRange(conflicts.Select(Pretty).ToArray());dialog.Controls.Add(list);
            LabelAt(dialog,"Reassign it to "+Pretty(id)+" and clear the bindings above?",20,192,490,58,10);
            var reassign=ButtonAt(dialog,"Reassign",260,265,120,36,true);reassign.DialogResult=DialogResult.OK;
            var cancel=ButtonAt(dialog,"Cancel",390,265,120,36);cancel.DialogResult=DialogResult.Cancel;
            dialog.CancelButton=cancel;dialog.AcceptButton=cancel;
            return dialog.ShowDialog(owner)==DialogResult.OK;
        }
    }
}
