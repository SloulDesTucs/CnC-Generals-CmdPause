using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
partial class Launcher {
    static string languageArchive;
    static Dictionary<string,string> LanguageArchives(string folder){
        var found=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        if(!Directory.Exists(folder))return found;
        foreach(string archive in Directory.GetFiles(folder,"*ZH.big")){
            string stem=Path.GetFileNameWithoutExtension(archive);
            string language=stem.Substring(0,stem.Length-2);
            if(language.Equals("INI",StringComparison.OrdinalIgnoreCase))continue;
            string expected=@"Data\"+language+@"\CommandMap.ini";
            try{
                using(var reader=new BinaryReader(File.OpenRead(archive))){
                    string magic=System.Text.Encoding.ASCII.GetString(reader.ReadBytes(4));
                    if(magic!="BIGF" && magic!="BIG4")continue;
                    reader.ReadBytes(4);int count=Num(reader);int header=Num(reader);
                    if(count<0 || count>100000 || header<16 || header>reader.BaseStream.Length)continue;
                    for(int i=0;i<count;i++){
                        reader.ReadBytes(8);var name=new System.Text.StringBuilder();
                        byte c;while((c=reader.ReadByte())!=0){if(name.Length>1024)throw new InvalidDataException();name.Append((char)c);}
                        if(String.Equals(name.ToString(),expected,StringComparison.OrdinalIgnoreCase)){found[language]=archive;break;}
                    }
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return found;
    }
    static string ChooseLanguage(string folder){
        var available=LanguageArchives(folder);
        if(available.Count==0)throw new InvalidDataException("No language archive with CommandMap.ini was found in this Zero Hour installation.");
        if(available.Count==1)return available.Keys.First();
        using(var dialog=new Form{Text="Game language",Width=360,Height=160,StartPosition=FormStartPosition.CenterParent}){
            var picker=new ComboBox{Left=20,Top=20,Width=300,DropDownStyle=ComboBoxStyle.DropDownList};
            picker.Items.AddRange(available.Keys.OrderBy(x=>x).ToArray());picker.SelectedIndex=0;
            var ok=new Button{Text="Use language",Left=190,Top=65,Width=130,DialogResult=DialogResult.OK};
            dialog.Controls.AddRange(new Control[]{picker,ok});dialog.AcceptButton=ok;
            if(dialog.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException("Language selection cancelled.");
            return picker.SelectedItem.ToString();
        }
    }
    static void ConfigureLanguage(string folder){
        string language=ChooseLanguage(folder);
        languageArchive=LanguageArchives(folder)[language];
        paths=new[]{@"Data\INI\CommandMap.ini",@"Data\"+language+@"\CommandMap.ini"};
        string file=language.Equals("English",StringComparison.OrdinalIgnoreCase)?"Hotkeys.big":"Hotkeys-"+language+".big";
        Mod=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),@"Command and Conquer Generals Zero Hour Data\HotkeyEditor",file);
    }
}

