using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Diagnostics;
partial class Launcher {
 static string Game=@"C:\Program Files (x86)\Steam\steamapps\common\Command & Conquer Generals - Zero Hour";
 static string Mod=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),@"Command and Conquer Generals Zero Hour Data\HotkeyEditor\Hotkeys.big");
 static Encoding enc=Encoding.GetEncoding(28591);
 static string[] paths={@"Data\INI\CommandMap.ini",@"Data\English\CommandMap.ini"};
 static string[] defaults, maps;
 static Regex blocks=new Regex(@"(?im)^\s*CommandMap[ \t]+(\w+)[^\r\n]*\r?\n(?<body>(?:(?!^\s*End\b)[\s\S])*)");
 static Regex key=new Regex(@"(?im)^([ \t]*Key[ \t]*=[ \t]*)(\w+)");
 static Regex mod=new Regex(@"(?im)^([ \t]*Modifiers[ \t]*=[ \t]*)(\w+)");
 static int Num(BinaryReader r){var bytes=r.ReadBytes(4);Array.Reverse(bytes);return BitConverter.ToInt32(bytes,0);}
 static string Read(string file,string path){using(var r=new BinaryReader(File.OpenRead(file))){r.ReadBytes(8);int n=Num(r);Num(r);for(int i=0;i<n;i++){int off=Num(r),size=Num(r);var name=new StringBuilder();byte b;while((b=r.ReadByte())!=0)name.Append((char)b);if(string.Equals(name.ToString(),path,StringComparison.OrdinalIgnoreCase)){r.BaseStream.Position=off;return enc.GetString(r.ReadBytes(size));}}throw new InvalidDataException(path);}}
 static void BigInt(BinaryWriter w,int v){var b=BitConverter.GetBytes(v);Array.Reverse(b);w.Write(b);}
 static void Save(string destination,string[] contents,string[] entries=null){if(entries==null)entries=paths;Directory.CreateDirectory(Path.GetDirectoryName(Mod));string tmp=destination+".tmp";using(var w=new BinaryWriter(File.Create(tmp))){var data=contents.Select(enc.GetBytes).ToArray();int header=16+entries.Sum(p=>9+p.Length);w.Write(Encoding.ASCII.GetBytes("BIGF"));w.Write(header+data.Sum(x=>x.Length));BigInt(w,entries.Length);BigInt(w,header);int pos=header;for(int i=0;i<entries.Length;i++){BigInt(w,pos);BigInt(w,data[i].Length);w.Write(enc.GetBytes(entries[i]));w.Write((byte)0);pos+=data[i].Length;}foreach(var d in data)w.Write(d);}if(File.Exists(destination))File.Replace(tmp,destination,null);else File.Move(tmp,destination);}
 static PauseBinding pause=PauseBinding.Default;
 static readonly Regex pauseLine=new Regex(@"(?m)^; CmdPause binding (\w+) (\w+)\r?$");
 static void SaveProfile(){
     var profile=(string[])maps.Clone();
     profile[0]="; CmdPause binding "+pause.Key+" "+pause.Modifier+"\r\n"+CameraPan.Metadata()+profile[0];
     Save(Mod,profile);
 }
 static string SaveForPlay(bool skipStartup=false){
     SaveProfile();
     var launchMaps=maps.Select(s=>blocks.Replace(s,b=>{
         string k=key.Match(b.Value).Groups[2].Value,m=mod.Match(b.Value).Groups[2].Value;
         if(!(k==pause.Key && m==pause.Modifier) && !(CameraPan.Assigned(k) && m=="NONE"))return b.Value;
         return key.Replace(b.Value,"${1}KEY_NONE");
     })).ToArray();
     string path=Path.Combine(Path.GetDirectoryName(Mod),"CmdPause.big");
     if(skipStartup){
         string video=Read(Path.Combine(Game,"INIZH.big"),@"Data\INI\Video.ini");
         video=Regex.Replace(video,@"(?im)(^Video (?:Sizzle|Sizzle640|EALogoMovie|EALogoMovie640)\s+Filename\s*=\s*)[^\r\n]*",match=>match.Groups[1].Value+"CmdPause_SkipStartup");
         Save(path,launchMaps.Concat(new[]{video}).ToArray(),paths.Concat(new[]{@"Data\INI\Video.ini"}).ToArray());
     }else Save(path,launchMaps);
     return path;
 }
 static void Load(){ConfigureLanguage(Game);pause=PauseBinding.Default;defaults=new[]{Read(Path.Combine(Game,"INIZH.big"),paths[0]),Read(languageArchive,paths[1])};maps=File.Exists(Mod)?paths.Select(p=>Read(Mod,p)).ToArray():(string[])defaults.Clone();
     maps[0]=CameraPan.Load(maps[0]);
     var match=pauseLine.Match(maps[0]);
     if(match.Success){var saved=new PauseBinding(match.Groups[1].Value,match.Groups[2].Value);if(saved.Valid)pause=saved;
         maps[0]=maps[0].Remove(match.Index,match.Length).TrimStart('\r','\n');}
 }
}

