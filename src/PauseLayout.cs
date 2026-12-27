using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;

internal sealed class PauseLayout {
    internal int GateRva, NetworkRva, LogicRva, PauseOffset, CheckRva, GetterRva;
    internal byte[] Check,Getter;
    struct Section { internal int Start,Size;internal uint Flags; }
    internal static PauseLayout Resolve(Process process,Func<IntPtr,int,byte[]> read){
        var module=process.MainModule;
        var sections=new List<Section>();
        using(var r=new BinaryReader(File.OpenRead(module.FileName))){
            if(r.ReadUInt16()!=0x5a4d)throw new InvalidDataException("Invalid game executable.");
            r.BaseStream.Position=0x3c;int pe=r.ReadInt32();
            r.BaseStream.Position=pe;
            if(r.ReadUInt32()!=0x4550 || r.ReadUInt16()!=0x14c)throw new InvalidDataException("A 32-bit Zero Hour executable is required.");
            int count=r.ReadUInt16();r.BaseStream.Position=pe+20;int optional=r.ReadUInt16();
            r.BaseStream.Position=pe+24;
            if(r.ReadUInt16()!=0x10b)throw new InvalidDataException("Unsupported executable format.");
            for(int i=0;i<count;i++){
                r.BaseStream.Position=pe+24+optional+i*40+8;
                int size=r.ReadInt32(),start=r.ReadInt32();
                r.BaseStream.Position=pe+24+optional+i*40+36;uint flags=r.ReadUInt32();
                if(start>=0 && size>0 && (long)start+size<=module.ModuleMemorySize)sections.Add(new Section{Start=start,Size=size,Flags=flags});
            }
        }
        Func<int,int,uint,bool> within=(offset,size,flag)=>sections.Exists(s=>offset>=s.Start && (long)offset+size<=(long)s.Start+s.Size && (s.Flags&flag)!=0);
        // Network branch, pause getter and simulation update must all match.
        string[] tokens=("8B 0D ?? ?? ?? ?? 85 C9 75 19 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 84 C0 74 13 8B 0D ?? ?? ?? ?? 85 C9 74 14 8B 01 FF 50 20 84 C0 74 0B 8B 0D ?? ?? ?? ?? 8B 11 FF 62 10 C3").Split(' ');
        PauseLayout result=null;
        foreach(var section in sections){
            if((section.Flags&0x20000000)==0)continue;
            var data=read(IntPtr.Add(module.BaseAddress,section.Start),section.Size);
            for(int pos=0;pos<=data.Length-tokens.Length;pos++){
                bool match=true;
                for(int i=0;i<tokens.Length;i++)if(tokens[i]!="??" && data[pos+i]!=Convert.ToByte(tokens[i],16)){match=false;break;}
                if(!match)continue;
                long origin=module.BaseAddress.ToInt64();
                int network=checked((int)(BitConverter.ToUInt32(data,pos+2)-origin));
                int logic=checked((int)(BitConverter.ToUInt32(data,pos+12)-origin));
                if(BitConverter.ToUInt32(data,pos+2)!=BitConverter.ToUInt32(data,pos+27) ||
                   BitConverter.ToUInt32(data,pos+12)!=BitConverter.ToUInt32(data,pos+46))continue;
                if(!within(network,4,0x80000000)||!within(logic,4,0x80000000))continue;
                long getterAddress=(long)section.Start+pos+21+BitConverter.ToInt32(data,pos+17);
                if(getterAddress<0||getterAddress>Int32.MaxValue||!within((int)getterAddress,7,0x20000000))continue;
                var getter=read(IntPtr.Add(module.BaseAddress,(int)getterAddress),7);
                if(getter[0]!=0x8a||getter[1]!=0x81||getter[6]!=0xc3)continue;
                int pause=BitConverter.ToInt32(getter,2);
                if(pause<4||pause>0x10000)continue;
                if(result!=null)throw new InvalidDataException("Multiple simulation checks found. This executable needs separate validation.");
                var check=new byte[tokens.Length];Array.Copy(data,pos,check,0,check.Length);
                result=new PauseLayout{GateRva=section.Start+pos+21,CheckRva=section.Start+pos,GetterRva=(int)getterAddress,Check=check,Getter=getter,NetworkRva=network,LogicRva=logic,PauseOffset=pause};
            }
        }
        if(result==null)throw new InvalidDataException("CmdPause could not identify a supported simulation loop in this executable. Please report your game version and language.");
        return result;
    }
}
