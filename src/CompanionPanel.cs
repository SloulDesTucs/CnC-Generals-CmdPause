using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

internal sealed class CompanionPanel : UserControl {
    sealed class Target {
        internal int Id;
        internal string Path,Title;
        public override string ToString(){return Title+"  ["+Id+"]";}
    }
    readonly ComboBox games=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(24,188,600,30)};
    readonly TextBox path=new TextBox{ReadOnly=true,Bounds=new Rectangle(24,264,740,27)};
    readonly Label state=new Label{Text="Launch your mod, then select its game window.",Bounds=new Rectangle(24,384,740,56)};
    readonly Button attach=new Button{Text="Attach",Bounds=new Rectangle(24,320,125,42)};
    readonly Button detach=new Button{Text="Detach",Bounds=new Rectangle(162,320,125,42),Enabled=false};
    readonly Button record=new Button{Text="Pause key: Space",Bounds=new Rectangle(434,320,330,42)};
    TacticalPause controller;
    PauseBinding binding=PauseBinding.Default;
    bool recording;
    internal CompanionPanel(){
        AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
        Size=new Size(806,526);Font=new Font("Segoe UI",10);
        BackColor=Color.FromArgb(245,245,239);ForeColor=Color.FromArgb(24,39,39);
        Controls.Add(new Label{Text="Pause-only companion",Font=new Font("Segoe UI",16,FontStyle.Bold),Bounds=new Rectangle(24,8,720,40)});
        Controls.Add(new Label{Text="How to use companion mode",Font=new Font("Segoe UI",11,FontStyle.Bold),Bounds=new Rectangle(24,54,740,26)});
        Controls.Add(new Label{Text="1. Start the game with your other mods.\n2. Once its window is open, choose that game from Running game window.\n3. Click Attach.",Bounds=new Rectangle(24,82,740,72)});
        Controls.Add(new Label{Text="Only tactical pause is applied. Your mod's hotkeys and launch options stay in control.\nChoose an unused pause shortcut. Compatibility depends on the mod's executable.\nOffline single-player only; some modified engines are unsupported.",Bounds=new Rectangle(24,450,740,64)});
        Controls.Add(new Label{Text="Running game window",AutoSize=true,Location=new Point(24,160)});
        Controls.Add(new Label{Text="Executable path",AutoSize=true,Location=new Point(24,236)});
        var refresh=new Button{Text="Refresh",Bounds=new Rectangle(640,185,124,36)};
        Controls.AddRange(new Control[]{games,path,state,attach,detach,record,refresh});
        refresh.Click+=delegate{RefreshGames();};
        games.SelectedIndexChanged+=delegate{var target=games.SelectedItem as Target;path.Text=target==null?"":target.Path;};
        record.Click+=delegate{recording=true;record.Text="Press shortcut (Esc cancels)";record.Focus();};
        attach.Click+=delegate{
            var target=games.SelectedItem as Target;if(target==null){RefreshGames();return;}
            try{
                using(var process=Process.GetProcessById(target.Id)){
                    if(process.HasExited||!String.Equals(process.MainModule.FileName,target.Path,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("The selected process has changed. Refresh the list.");
                    PauseLayout.Resolve(process,(address,size)=>ReadMemory(process,address,size));
                }
                if(controller!=null)controller.Dispose();
                controller=new TacticalPause(target.Id,FindForm(),()=>binding);
                games.Enabled=false;refresh.Enabled=false;attach.Enabled=false;detach.Enabled=true;
                state.Text="Attached. Focus the game and press your pause shortcut. Keep this window open.";
            }catch(Exception e){MessageBox.Show(this,e.Message,"Could not attach");}
        };
        detach.Click+=delegate{Deactivate();};
        VisibleChanged+=delegate{if(Visible)RefreshGames();};
    }
    internal void Deactivate(){
        if(controller!=null){controller.Dispose();controller=null;}
        recording=false;UpdateKey();
        games.Enabled=true;attach.Enabled=true;detach.Enabled=false;
        foreach(Control control in Controls)if(control.Text=="Refresh")control.Enabled=true;
        state.Text="Detached. Launch your mod, then select its game window.";
    }
    void UpdateKey(){record.Text="Pause key: "+(binding.Modifier=="NONE"?"":binding.Modifier.Replace("_"," + ")+" + ")+binding.Key.Substring(4);}
    protected override void Dispose(bool disposing){if(disposing)Deactivate();base.Dispose(disposing);}
    [System.Runtime.InteropServices.DllImport("kernel32.dll",SetLastError=true)]
    static extern bool ReadProcessMemory(IntPtr process,IntPtr address,byte[] data,int count,out IntPtr read);
    static byte[] ReadMemory(Process process,IntPtr address,int count){
        var data=new byte[count];IntPtr read;
        if(!ReadProcessMemory(process.Handle,address,data,count,out read)||read.ToInt64()!=count)
            throw new System.ComponentModel.Win32Exception();
        return data;
    }
    void RefreshGames(){
        games.Items.Clear();
        foreach(var process in Process.GetProcesses()){
            using(process){
                try{
                    if(process.Id==Process.GetCurrentProcess().Id || process.MainWindowHandle==IntPtr.Zero)continue;
                    string filename=process.MainModule.FileName;
                    // Show visible windows so renamed mod executables can also be selected.
                    games.Items.Add(new Target{Id=process.Id,Path=filename,Title=process.MainWindowTitle});
                }catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}
            }
        }
        if(games.Items.Count>0)games.SelectedIndex=0;else path.Text="";
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keys){
        if(!recording)return base.ProcessCmdKey(ref msg,keys);
        Keys key=keys&Keys.KeyCode;
        if(key==Keys.Escape){recording=false;record.Text="Pause key: "+binding.Key.Substring(4);return true;}
        if(key==Keys.ShiftKey||key==Keys.ControlKey||key==Keys.Menu)return true;
        int scan=(int)((msg.LParam.ToInt64()>>16)&127);
        if((msg.LParam.ToInt64()&(1L<<24))!=0)scan|=128;
        string name=PauseBinding.FromScan(scan);
        string modifier=String.Join("_",new[]{keys.HasFlag(Keys.Shift)?"SHIFT":null,keys.HasFlag(Keys.Alt)?"ALT":null,keys.HasFlag(Keys.Control)?"CTRL":null}.Where(x=>x!=null));
        if(modifier=="")modifier="NONE";
        if(name==null || !new PauseBinding(name,modifier).Valid)return true;
        binding=new PauseBinding(name,modifier);recording=false;
        record.Text="Pause key: "+(modifier=="NONE"?"":modifier.Replace("_"," + ")+" + ")+name.Substring(4);
        return true;
    }

}
