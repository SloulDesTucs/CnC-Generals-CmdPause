using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class TacticalPause : NativeWindow, IDisposable {
    delegate IntPtr KeyboardCallback(int code,IntPtr message,IntPtr data);
    [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SetWindowsHookEx(int id,KeyboardCallback callback,IntPtr module,uint thread);
    [DllImport("kernel32.dll",CharSet=CharSet.Auto)] static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr message,IntPtr data);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr window,int msg,IntPtr w,IntPtr l);
    const int ToggleMessage=0x8001;
    const int ResumeMessage=0x8002;
    KeyboardCallback callback;
    IntPtr hook;
    readonly CameraKeys camera=new CameraKeys();
    int heldScan=-1;
    string lastStatus="";
    void Status(string status){
        if(lastStatus==status)return;
        lastStatus=status;
        
        try{System.IO.File.AppendAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"ZeroHourPause.log"),DateTime.Now.ToString("HH:mm:ss")+" "+status+Environment.NewLine);}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    IntPtr OnKeyboard(int code,IntPtr message,IntPtr data){
        if(code>=0 && Marshal.ReadIntPtr(data,16).ToInt64()==CameraKeys.Marker)return CallNextHookEx(hook,code,message,data);
        if(code>=0 && paused && GetForegroundWindow()==window){
            int key=Marshal.ReadInt32(data);
            bool escape=key==(int)Keys.Escape && message.ToInt32()==0x100;
            bool close=key==(int)Keys.F4 && message.ToInt32()==0x104 && (Marshal.ReadInt32(data,8)&0x20)!=0;
            if(escape || close)PostMessage(Handle,ResumeMessage,window,IntPtr.Zero);
        }
        if(code>=0){
            int scan=Marshal.ReadInt32(data,4) | ((Marshal.ReadInt32(data,8)&1)!=0?128:0);
            bool down=message.ToInt32()==0x100 || message.ToInt32()==0x104;
            if(scan==heldScan){if(!down)heldScan=-1;return (IntPtr)1;}
            if(down && window!=IntPtr.Zero && GetForegroundWindow()==window && binding().Matches(scan,Control.ModifierKeys)){
                heldScan=scan;PostMessage(Handle,ToggleMessage,window,IntPtr.Zero);return (IntPtr)1;
            }
            if(targetPid==0 && camera.Route(scan,down,window!=IntPtr.Zero && GetForegroundWindow()==window,Control.ModifierKeys))return (IntPtr)1;
        }
        return CallNextHookEx(hook,code,message,data);
    }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr window,out int pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll",SetLastError=true)] static extern bool ReadProcessMemory(IntPtr h,IntPtr address,byte[] data,int size,out IntPtr count);
    [DllImport("kernel32.dll",SetLastError=true)] static extern bool WriteProcessMemory(IntPtr h,IntPtr address,byte[] data,int size,out IntPtr count);
    [DllImport("kernel32.dll",SetLastError=true)] static extern bool VirtualProtectEx(IntPtr h,IntPtr address,UIntPtr length,uint protection,out uint old);
    [DllImport("kernel32.dll",SetLastError=true)] static extern bool FlushInstructionCache(IntPtr h,IntPtr address,UIntPtr length);
    PauseLayout layout;
    static readonly byte[] normal={0x84,0xc0,0x74,0x13};
    bool paused;
    readonly PauseIndicator indicator=new PauseIndicator();
    static byte[] ReadAt(Process target,IntPtr address,int size){
        var data=new byte[size];IntPtr count;
        if(!ReadProcessMemory(target.Handle,address,data,size,out count)||count.ToInt64()!=size)throw new System.ComponentModel.Win32Exception();
        return data;
    }
    void SetPaused(bool value){
        if(game==null || game.HasExited){paused=false;indicator.Hide();return;}
        var module=game.MainModule;
        if(value){
            if(layout==null)layout=PauseLayout.Resolve(game,(location,size)=>ReadAt(game,location,size));
            var live=ReadAt(game,IntPtr.Add(module.BaseAddress,layout.CheckRva),layout.Check.Length);
            var getter=ReadAt(game,IntPtr.Add(module.BaseAddress,layout.GetterRva),layout.Getter.Length);
            for(int i=0;i<live.Length;i++)if(i!=24 && live[i]!=layout.Check[i])throw new InvalidOperationException("The game simulation code has changed.");
            for(int i=0;i<getter.Length;i++)if(getter[i]!=layout.Getter[i])throw new InvalidOperationException("The game pause check has changed.");
            var net=ReadAt(game,IntPtr.Add(module.BaseAddress,layout.NetworkRva),4);
            if(BitConverter.ToUInt32(net,0)!=0)throw new InvalidOperationException("Tactical pause requires an offline match.");
        }
        var gate=IntPtr.Add(module.BaseAddress,layout.GateRva);
        var bytes=ReadAt(game,gate,4);
        if(bytes[0]!=normal[0]||bytes[1]!=normal[1]||bytes[2]!=normal[2]||
            (bytes[3]!=0x13 && bytes[3]!=0x1e))throw new InvalidOperationException("The simulation check differs from the verified build.");
        // Change only the one-byte relative destination, leaving input and rendering live.
        var address=IntPtr.Add(gate,3);
        uint protection,ignored;IntPtr count;
        if(!VirtualProtectEx(game.Handle,address,(UIntPtr)1,0x40,out protection))throw new System.ComponentModel.Win32Exception();
        try{
            if(!WriteProcessMemory(game.Handle,address,new byte[]{value?(byte)0x1e:(byte)0x13},1,out count)||count.ToInt64()!=1)throw new System.ComponentModel.Win32Exception();
            paused=value;
            if(!FlushInstructionCache(game.Handle,address,(UIntPtr)1))throw new System.ComponentModel.Win32Exception();
        }finally{VirtualProtectEx(game.Handle,address,(UIntPtr)1,protection,out ignored);}
        if(paused)indicator.Place(window);else indicator.Hide();
    }
    [DllImport("user32.dll")] static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll")] static extern bool AreDpiAwarenessContextsEqual(IntPtr a,IntPtr b);
    internal static bool UsesScreenPixels(){return AreDpiAwarenessContextsEqual(GetThreadDpiAwarenessContext(),new IntPtr(-4));}
    readonly string folder;
    readonly int targetPid;
    
    readonly Form form;
    readonly Func<PauseBinding> binding;
    readonly Timer timer=new Timer { Interval=80 };
    Process game;
    IntPtr window;
    internal TacticalPause(string folder,Form form,Func<PauseBinding> binding) {
        this.folder=folder;this.form=form;this.binding=binding;
        CreateHandle(new CreateParams());
        timer.Tick+=delegate {try { Tick(); } catch(Exception e){timer.Stop();Cancel();MessageBox.Show(e.Message,"Tactical pause");} };
        timer.Start();
    }
    internal TacticalPause(int targetPid,Form form,Func<PauseBinding> binding) : this((string)null,form,binding) { this.targetPid=targetPid; }
    [DllImport("kernel32.dll",SetLastError=true)] static extern IntPtr OpenProcess(uint rights,bool inherit,int pid);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern bool QueryFullProcessImageName(IntPtr process,uint flags,System.Text.StringBuilder path,ref int length);
    static string ImagePath(int pid){
        IntPtr handle=OpenProcess(0x1000,false,pid);
        if(handle==IntPtr.Zero)return null;
        try{int length=32768;var path=new System.Text.StringBuilder(length);
            return QueryFullProcessImageName(handle,0,path,ref length)?path.ToString():null;
        }finally{CloseHandle(handle);}
    }
    void Track(IntPtr active){
        if(active==window && game!=null && !game.HasExited)return;
        if(game!=null){game.Dispose();game=null;}
        layout=null;
        window=IntPtr.Zero;
        int pid;GetWindowThreadProcessId(active,out pid);
        if(pid<=0)return;
        Process p=null;
        try {
            p=Process.GetProcessById(pid);
            if(targetPid!=0 && pid!=targetPid)return;
            if(targetPid==0){
            string image=ImagePath(pid);
            if(image==null)return;
            string n=Path.GetFileNameWithoutExtension(image).ToLowerInvariant();
            if(n!="generals" && n!="game" && n!="generals.dat" && n!="game.dat")return;
            if(!String.Equals(Path.GetDirectoryName(image),folder,StringComparison.OrdinalIgnoreCase))return;
            }
            game=p;window=active;p=null;
        } catch(System.ComponentModel.Win32Exception){} catch(InvalidOperationException){} catch(ArgumentException){}
        finally{if(p!=null)p.Dispose();}
    }
    void Tick(){
        IntPtr active=GetForegroundWindow();
        if(active!=window){camera.Release();Cancel();}
        if(paused && game!=null && !game.HasExited){
            // The stock options/quit menu takes ownership of pause even when opened with the mouse.
            var logic=BitConverter.ToUInt32(ReadAt(game,IntPtr.Add(game.MainModule.BaseAddress,layout.LogicRva),4),0);
            if(logic==0 || ReadAt(game,new IntPtr((long)logic+layout.PauseOffset),1)[0]!=0)Cancel();
        }
        if(paused && game!=null && !game.HasExited && active==window)indicator.Place(window);
        else if(indicator.Visible)indicator.Hide();
        Track(active);
        bool want=window!=IntPtr.Zero && window==active;
        if(hook==IntPtr.Zero){
            callback=OnKeyboard;
            hook=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);
            if(hook==IntPtr.Zero)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        }
        Status(!want?"Waiting for Zero Hour focus":paused?"Simulation paused":"Game detected • tactical pause ready");
    }
    protected override void WndProc(ref Message msg){
        if(msg.Msg==ResumeMessage && msg.WParam==window){
            try{Cancel();}catch(Exception e){MessageBox.Show(e.Message,"Tactical pause");}
            return;
        }
        if(msg.Msg==ToggleMessage && msg.WParam==window && GetForegroundWindow()==window && game!=null){
            try{SetPaused(!paused);Status(paused?"Simulation paused":"Simulation resumed");}
            catch(Exception e){MessageBox.Show(e.Message,"Tactical pause");}
            return;
        }
        base.WndProc(ref msg);
    }
    void Cancel(){if(paused)SetPaused(false);}
    public void Dispose(){timer.Stop();camera.Release();Cancel();if(hook!=IntPtr.Zero)UnhookWindowsHookEx(hook);timer.Dispose();indicator.Dispose();DestroyHandle();if(game!=null)game.Dispose();}
}




