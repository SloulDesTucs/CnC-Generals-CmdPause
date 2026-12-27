using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Globalization;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text.RegularExpressions;

partial class Launcher {
    static readonly Color Ink=Color.FromArgb(24,39,39), Paper=Color.FromArgb(245,245,239), Accent=Color.FromArgb(213,231,117);
    static readonly string locationFile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Zero Hour Tactical","installation.txt");
    static bool Valid(string folder){return !String.IsNullOrWhiteSpace(folder) && new[]{"Generals.exe","Game.dat","INIZH.big"}.All(f=>File.Exists(Path.Combine(folder,f))) && LanguageArchives(folder).Count>0;}
    static bool FindGame(){
        var folders=new List<string>();
        if(File.Exists(locationFile))folders.Add(File.ReadAllText(locationFile).Trim());
        folders.Add(AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
        folders.Add(Game);
        string fallback=folders.FirstOrDefault(Valid);
        if(fallback!=null){Game=Path.GetFullPath(fallback);return true;}
        string steam=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
        if(!String.IsNullOrEmpty(steam)){
            var libraries=new List<string>{steam};
            string manifest=Path.Combine(steam,"steamapps","libraryfolders.vdf");
            if(File.Exists(manifest))foreach(Match m in Regex.Matches(File.ReadAllText(manifest),@"""path""\s+""([^""]+)"""))libraries.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
            folders.AddRange(libraries.Select(l=>Path.Combine(l,"steamapps","common","Command & Conquer Generals - Zero Hour")));
        }
        string found=folders.FirstOrDefault(Valid);
        if(found!=null){Game=Path.GetFullPath(found);return true;}
        using(var dialog=new FolderBrowserDialog{Description="Select the Zero Hour installation of Command & Conquer Generals – Zero Hour.",ShowNewFolderButton=false}){
            while(dialog.ShowDialog()==DialogResult.OK){
                if(Valid(dialog.SelectedPath)){
                    Game=dialog.SelectedPath;Directory.CreateDirectory(Path.GetDirectoryName(locationFile));File.WriteAllText(locationFile,Game);return true;
                }
                MessageBox.Show("This folder needs Generals.exe, Game.dat, INIZH.big and a language archive. Select the Zero Hour installation folder.","Find Zero Hour");
            }
        }
        return false;
    }
    static Font Face(float size,bool bold=false){return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular);}
    static Label LabelAt(Control parent,string text,int x,int y,int w,int h,float size,bool bold=false){
        var label=new Label{Text=text,UseMnemonic=false,Bounds=new Rectangle(x,y,w,h),Font=Face(size,bold),ForeColor=parent.ForeColor,BackColor=Color.Transparent};parent.Controls.Add(label);return label;
    }
    static Button ButtonAt(Control parent,string text,int x,int y,int w,int h,bool primary=false){
        var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,h),BackColor=primary?Accent:Color.White,ForeColor=Ink,Font=Face(10,true),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};b.FlatAppearance.BorderColor=primary?Accent:Color.FromArgb(180,189,181);b.EnabledChanged+=delegate{
            b.BackColor=b.Enabled?(primary?Accent:Color.White):Color.FromArgb(222,224,220);
            b.ForeColor=b.Enabled?Ink:Color.FromArgb(145,149,144);
            b.FlatAppearance.BorderColor=b.Enabled?(primary?Accent:Color.FromArgb(180,189,181)):Color.FromArgb(205,208,202);
            b.Cursor=b.Enabled?Cursors.Hand:Cursors.Default;
            b.Invalidate();
        };parent.Controls.Add(b);return b;
    }
    static ComboBox Picker(Control p,int x,int y,int w){
        var box=new ComboBox{Bounds=new Rectangle(x,y,w,30),DropDownStyle=ComboBoxStyle.DropDownList,Font=Face(10)};p.Controls.Add(box);return box;
    }
    static string Pretty(string id){return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Regex.Replace(id.Replace('_',' '),@"(?<=[A-Z])(?=\d)"," ").ToLowerInvariant());}
    sealed class Header:Panel{
        internal Header(){DoubleBuffered=true;}
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);
            var g=e.Graphics;var state=g.Save();
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TranslateTransform(Width*0.475f,0);
            g.ScaleTransform(Width/850f,Height/120f);
            g.SetClip(new Rectangle(0,0,286,120));
            using(var faint=new Pen(Color.FromArgb(43,67,60)))
            using(var structure=new Pen(Color.FromArgb(132,161,139),1.1f))
            using(var bright=new Pen(Color.FromArgb(213,231,175),1.5f))
            using(var gold=new Pen(Color.FromArgb(219,175,82),1.3f))
            using(var fill=new SolidBrush(Color.FromArgb(32,52,47)))
            using(var glass=new SolidBrush(Color.FromArgb(44,72,64)))
            using(var text=new SolidBrush(Color.FromArgb(137,163,144)))
            using(var small=new Font("Consolas",6.5f)){
                for(int x=8;x<285;x+=16)g.DrawLine(faint,x,20,x,108);
                for(int y=28;y<112;y+=16)g.DrawLine(faint,8,y,283,y);
                // Registration corners and the engineering drawing's datum.
                g.DrawLines(structure,new[]{new Point(9,40),new Point(9,23),new Point(26,23)});
                g.DrawLines(structure,new[]{new Point(266,91),new Point(283,91),new Point(283,74)});
                g.DrawLine(faint,10,86,280,86);
                // Tail fin, boom and compact attack-helicopter fuselage.
                var hull=new[]{new Point(27,51),new Point(24,34),new Point(34,34),
                    new Point(43,52),new Point(106,58),new Point(117,45),
                    new Point(156,45),new Point(169,50),new Point(184,49),
                    new Point(204,61),new Point(226,69),new Point(232,77),
                    new Point(216,84),new Point(155,84),new Point(130,76),
                    new Point(109,69),new Point(42,60)};
                g.FillPolygon(fill,hull);g.DrawPolygon(bright,hull);
                g.DrawLines(structure,new[]{new Point(42,54),new Point(104,64),new Point(128,64)});
                // Tandem armoured cockpit panes and structural ribs.
                var canopy=new[]{new Point(168,53),new Point(184,53),new Point(201,64),
                    new Point(215,69),new Point(179,68),new Point(162,64)};
                g.FillPolygon(glass,canopy);g.DrawPolygon(gold,canopy);
                g.DrawLine(gold,184,54,182,68);g.DrawLine(structure,156,51,151,75);
                g.DrawLine(structure,163,68,155,84);g.DrawLine(structure,181,72,211,76);
                // Rotor mast, twin engine nacelles and exhaust vents.
                g.DrawRectangle(structure,123,40,28,7);g.DrawRectangle(structure,119,49,24,8);
                for(int x=121;x<140;x+=4)g.DrawLine(structure,x,50,x,56);
                g.DrawLine(bright,136,40,136,31);g.DrawLine(bright,142,40,139,31);
                g.DrawLines(bright,new[]{new Point(43,29),new Point(134,27),new Point(255,31)});
                g.DrawLine(gold,89,33,183,26);g.DrawEllipse(gold,133,27,8,5);
                // Tail rotor, short weapons wing, rocket pod and chin turret.
                g.DrawEllipse(structure,22,46,14,14);
                g.DrawLine(gold,20,53,38,53);g.DrawLine(gold,29,44,29,62);
                g.DrawPolygon(structure,new[]{new Point(143,64),new Point(111,77),
                    new Point(136,79),new Point(166,68)});
                g.DrawRectangle(bright,116,77,21,7);
                g.DrawEllipse(gold,112,76,8,9);
                g.DrawEllipse(structure,207,83,11,7);g.DrawLine(bright,216,88,235,91);
                // Landing gear and sensor marks.
                g.DrawLine(structure,148,82,143,94);g.DrawLine(structure,192,84,194,94);
                g.DrawEllipse(bright,138,91,10,7);g.DrawEllipse(bright,190,91,10,7);
                g.DrawLine(gold,233,51,244,51);g.DrawLine(gold,239,46,239,56);
                g.DrawString("AIRFRAME / 01",small,text,11,7);
                g.DrawString("TACTICAL SYSTEMS",small,text,161,104);
            }
            g.Restore(state);
        }
    }
    const string GroupUrl="https://steamcommunity.com/groups/pausetacticality";
    static Form BuildAbout(){
        var dialog=new Form{Text="About CmdPause",StartPosition=FormStartPosition.CenterParent,
            ClientSize=new Size(820,570),BackColor=Paper,ForeColor=Ink,Font=Face(10),FormBorderStyle=FormBorderStyle.FixedDialog,
            MinimizeBox=false,MaximizeBox=false,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new SizeF(96,96)};
        var body=new Panel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(24)};
        var footer=new Panel{Dock=DockStyle.Bottom,Height=54,BackColor=Paper};
        dialog.Controls.Add(body);dialog.Controls.Add(footer);
        var done=ButtonAt(footer,"Close",695,4,100,34);done.DialogResult=DialogResult.OK;dialog.CancelButton=done;
        int y=16;
        Action<string,bool> paragraph=(text,bold)=>{
            var label=LabelAt(body,text,24,y,760,1,bold?14:10,bold);
            label.AutoSize=true;label.MaximumSize=new Size(760,0);y+=label.PreferredHeight+(bold?6:14);
        };
        using(var reader=new StreamReader(typeof(Launcher).Assembly.GetManifestResourceStream("PlayerGuide"))){
            var guide=reader.ReadToEnd().Replace("\r","");
            var sections=Regex.Match(guide,@"(?ms)^Credits\n(.+?)\n\nRights\n(.+?)\n\nDisclaimer\n(.+?)\s*\z");
            if(!sections.Success)throw new InvalidDataException("Missing credits or disclaimer in the player guide.");
            paragraph("Credits",true);
            foreach(var credit in sections.Groups[1].Value.Split(new[]{"\n\n"},StringSplitOptions.RemoveEmptyEntries))paragraph(credit.Replace("\n"," "),false);
            paragraph("Disclaimers",true);
            paragraph(sections.Groups[2].Value.Replace("\n"," "),false);
            paragraph(sections.Groups[3].Value.Replace("\n"," "),false);
        }
        paragraph("Join us !",true);
        paragraph("Join us at Pause Tacticality for more games and RTS featuring tactical pause:",false);
        var link=new LinkLabel{Text=GroupUrl,Location=new Point(24,y-8),AutoSize=true,LinkColor=Color.FromArgb(36,94,74)};
        link.LinkClicked+=delegate{try{Process.Start(new ProcessStartInfo(GroupUrl){UseShellExecute=true});}catch(Exception e){MessageBox.Show(dialog,e.Message,"Open community link");}};
        body.Controls.Add(link);return dialog;
    }
    static Form Build(){
        var f=new Form{Text="C&C Generals - CmdPause",StartPosition=FormStartPosition.CenterScreen,ClientSize=new Size(850,830),FormBorderStyle=FormBorderStyle.FixedSingle,MaximizeBox=false,Font=Face(10),ForeColor=Ink,BackColor=Paper,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new SizeF(96,96)};
        f.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        var hero=new Header{Bounds=new Rectangle(0,0,850,120),BackColor=Ink,ForeColor=Color.White};f.Controls.Add(hero);
        LabelAt(hero,"C&C GENERALS",24,15,550,54,26,true);
        LabelAt(hero,"CmdPause",26,70,550,33,16).ForeColor=Color.FromArgb(219,175,82);
        var about=ButtonAt(hero,"About",731,14,96,34);
        about.Click+=delegate{using(var dialog=BuildAbout())dialog.ShowDialog(f);};
        LabelAt(f,"Game executable",38,130,650,20,9,true);
        var executablePath=new TextBox{Text=Path.Combine(Game,"Generals.exe"),ReadOnly=true,Bounds=new Rectangle(38,153,643,28),Font=Face(9),BackColor=Color.White};
        f.Controls.Add(executablePath);
        var changePath=ButtonAt(f,"Change path",692,150,135,32);
        var hot=new Panel{Bounds=new Rectangle(22,196,806,526),BackColor=Paper,ForeColor=Ink};f.Controls.Add(hot);
        var status=LabelAt(hot,"Click a shortcut to change it. Press Esc to cancel recording.",16,495,745,26,10);
        LabelAt(hot,"Command bindings",16,8,350,32,16,true);
        LabelAt(hot,"Search",16,53,62,26,10);var search=new TextBox{Bounds=new Rectangle(80,49,403,28),Font=Face(11)};hot.Controls.Add(search);
        var grid=new BindingGrid{Bounds=new Rectangle(16,87,665,400),AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,AllowUserToResizeColumns=false,RowHeadersVisible=false,ReadOnly=true,MultiSelect=false,BackgroundColor=Color.White,SelectionMode=DataGridViewSelectionMode.CellSelect,AutoGenerateColumns=false,EnableHeadersVisualStyles=false};
        grid.ColumnHeadersDefaultCellStyle.BackColor=Ink;grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(226,236,213);grid.DefaultCellStyle.SelectionForeColor=Ink;
        grid.RowTemplate.Height=31;grid.ColumnHeadersHeight=30;hot.Controls.Add(grid);
        grid.Columns.Add("action","Action");grid.Columns.Add("shortcut","Shortcut");
        
        grid.Columns.Add(new DataGridViewButtonColumn{Name="clear",HeaderText="Clear",FlatStyle=FlatStyle.Flat});
        grid.Columns[0].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;grid.Columns[1].Width=263;grid.Columns[2].Width=70;
        foreach(DataGridViewColumn col in grid.Columns)col.SortMode=DataGridViewColumnSortMode.NotSortable;
        var restore=ButtonAt(hot,"Reset",692,87,96,34);
        var skipStartup=new CheckBox{Text="Skip startup logos and cinematics",Checked=true,AutoSize=true,Location=new Point(38,746),Font=Face(10)};
        f.Controls.Add(skipStartup);

        var launch=ButtonAt(f,"Save\n&\nPlay",635,734,192,80,true);launch.UseMnemonic=false;
        bool dirty=false;
        var cancelChanges=ButtonAt(hot,"Cancel",692,184,96,38);
        cancelChanges.Enabled=false;
        var saveHotkeys=ButtonAt(hot,"Save hotkeys",692,130,96,48);
        saveHotkeys.Enabled=false;
        saveHotkeys.Click+=delegate{
            grid.CancelCapture();
            try{SaveProfile();dirty=false;saveHotkeys.Enabled=false;cancelChanges.Enabled=false;status.Text="Hotkeys saved";}
            catch(Exception error){MessageBox.Show(f,error.Message,"Could not save hotkeys");}
        };
        Func<string,string,string> shortcut=(kv,mv)=>kv=="KEY_NONE"?"Unassigned":(mv=="NONE"?"":Pretty(mv).Replace(" "," + ")+" + ")+Pretty(kv.Substring(4));
        Func<string[],string> bindingState=data=>String.Join("|",data.SelectMany(text=>blocks.Matches(text).Cast<Match>())
            .Where(b=>key.IsMatch(b.Value)&&mod.IsMatch(b.Value))
            .Select(b=>b.Groups[1].Value+":"+key.Match(b.Value).Groups[2].Value+":"+mod.Match(b.Value).Groups[2].Value).ToArray());
        Action populate=()=>{
            restore.Enabled=pause.Key!=PauseBinding.Default.Key || pause.Modifier!=PauseBinding.Default.Modifier
                || CameraPan.Directions.Where((d,i)=>CameraPan.Key(i)!="KEY_"+d).Any()
                || bindingState(maps)!=bindingState(defaults);
            saveHotkeys.Enabled=cancelChanges.Enabled=dirty;
            grid.CancelCapture();grid.Rows.Clear();var commands=new SortedDictionary<string,Match>();
            foreach(var s in maps)foreach(Match b in blocks.Matches(s))if(key.IsMatch(b.Value)&&mod.IsMatch(b.Value))commands[b.Groups[1].Value]=b;
            Action<string,string,string> add=(id,kv,mv)=>{
                string display=Pretty(id);if((display+" "+id).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)<0)return;
                int index=grid.Rows.Add(display,shortcut(kv,mv),"Clear");grid.Rows[index].Tag=id;
            };
            add(PauseBinding.Id,pause.Key,pause.Modifier);
            for(int i=0;i<CameraPan.Directions.Length;i++)add(CameraPan.Id(i),CameraPan.Key(i),"NONE");
            foreach(var entry in commands.OrderBy(pair=>pair.Key.Contains("CAMERA")?0:pair.Key.StartsWith("VIEW_")||pair.Key.StartsWith("SAVE_VIEW")?1:2))
                add(entry.Key,key.Match(entry.Value.Value).Groups[2].Value,mod.Match(entry.Value.Value).Groups[2].Value);
        };
        Action<DataGridViewRow,string,string> assign=(row,kv,mv)=>{
            string id=(string)row.Tag;
            grid.CancelCapture();SetBindingPair(id,kv,mv);populate();
            dirty=true;saveHotkeys.Enabled=true;cancelChanges.Enabled=true;status.Text="Unsaved hotkey changes";
        };
        cancelChanges.Click+=delegate{
            if(!dirty){status.Text="No unsaved hotkey changes";return;}
            if(MessageBox.Show(f,"Discard unsaved hotkey changes?","Cancel changes",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
            try{Load();dirty=false;saveHotkeys.Enabled=false;cancelChanges.Enabled=false;populate();status.Text="Unsaved changes discarded";}
            catch(Exception error){MessageBox.Show(f,error.Message,"Could not reload saved hotkeys");}
        };
        grid.Record=(scan,modifiers)=>{
            string kv=PauseBinding.FromScan(scan);
            string mv=String.Join("_",new[]{(modifiers&Keys.Shift)!=0?"SHIFT":null,(modifiers&Keys.Alt)!=0?"ALT":null,(modifiers&Keys.Control)!=0?"CTRL":null}.Where(x=>x!=null));
            if(mv=="")mv="NONE";
            if(kv==null || (kv=="KEY_F4" && (modifiers&Keys.Alt)!=0)){status.Text="Unsupported shortcut. Try another key or press Esc.";return false;}
            string id=(string)grid.Listening.Tag;
            int pan=CameraPan.Index(id);
            if(pan>=0 && mv!="NONE"){status.Text="Use a single key for camera movement.";return false;}
            var conflicts=Conflicts(id,kv,mv);
            grid.CancelCapture();
            if(conflicts.Count>0 && !ConfirmReassignment(f,id,shortcut(kv,mv),conflicts))return true;
            foreach(string other in conflicts)SetBindingPair(other,"KEY_NONE","NONE");
            SetBindingPair(id,kv,mv);dirty=true;saveHotkeys.Enabled=true;cancelChanges.Enabled=true;populate();status.Text="Unsaved hotkey changes";return true;
        };
        grid.CellMouseClick+=(sender,e)=>{
            if(e.RowIndex<0 || e.Button!=MouseButtons.Left)return;
            var row=grid.Rows[e.RowIndex];grid.CancelCapture();
            if(e.ColumnIndex==1)grid.BeginCapture(row);
            if(e.ColumnIndex==2)assign(row,"KEY_NONE","NONE");
        };
        grid.CellEnter+=delegate{if(grid.Listening!=null && grid.CurrentCell!=grid.Listening.Cells[1])grid.CancelCapture();};
        search.TextChanged+=delegate{populate();};
        restore.Click+=delegate{if(MessageBox.Show(f,"Reset all hotkeys to their defaults?","Reset hotkeys",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;pause=PauseBinding.Default;CameraPan.Reset();maps=(string[])defaults.Clone();dirty=true;saveHotkeys.Enabled=true;cancelChanges.Enabled=true;populate();status.Text="Defaults restored • unsaved";};
        launch.Click+=delegate{try{string archive=SaveForPlay(skipStartup.Checked);dirty=false;saveHotkeys.Enabled=false;cancelChanges.Enabled=false;Process.Start(new ProcessStartInfo(Path.Combine(Game,"Generals.exe"),"-mod \""+archive+"\""){WorkingDirectory=Game});status.Text="Game launched • keep this launcher open";}catch(Exception e){MessageBox.Show(f,e.Message,"Could not start Zero Hour");}};
        f.FormClosing+=delegate(object sender,FormClosingEventArgs e){if(dirty && MessageBox.Show(f,"Close without saving your hotkey changes?","Unsaved changes",MessageBoxButtons.YesNo)!=DialogResult.Yes)e.Cancel=true;};
        f.Shown+=delegate{populate();};
        var controller=new TacticalPause(Game,f,()=>pause);
        changePath.Click+=delegate{
            using(var picker=new OpenFileDialog{Title="Select the Zero Hour executable",Filter="Generals.exe|Generals.exe",FileName="Generals.exe",InitialDirectory=Game,CheckFileExists=true}){
                if(picker.ShowDialog(f)!=DialogResult.OK)return;
                string folder=Path.GetDirectoryName(Path.GetFullPath(picker.FileName));
                if(!String.Equals(Path.GetFileName(picker.FileName),"Generals.exe",StringComparison.OrdinalIgnoreCase)||!Valid(folder)){
                    MessageBox.Show(f,"Select Generals.exe in a Zero Hour installation containing Game.dat, INIZH.big and a language archive.","Choose Zero Hour");return;
                }
                try{
                    if(dirty){
                        var choice=MessageBox.Show(f,"Save your current hotkeys before changing installations?","Change path",MessageBoxButtons.YesNoCancel);
                        if(choice==DialogResult.Cancel)return;
                        if(choice==DialogResult.Yes)SaveProfile();
                    }
                    string previousGame=Game,previousMod=Mod,previousArchive=languageArchive;
                    var previousPaths=paths;var previousDefaults=defaults;var previousMaps=maps;var previousPause=pause;
                    string cameraData=CameraPan.Metadata();
                    try{Game=folder;Load();}
                    catch{Game=previousGame;Mod=previousMod;languageArchive=previousArchive;paths=previousPaths;defaults=previousDefaults;maps=previousMaps;pause=previousPause;CameraPan.Load(cameraData);throw;}
                    Directory.CreateDirectory(Path.GetDirectoryName(locationFile));
                    File.WriteAllText(locationFile,folder);
                    controller.Dispose();
                    dirty=false;populate();
                    controller=new TacticalPause(Game,f,()=>pause);
                    executablePath.Text=Path.Combine(Game,"Generals.exe");
                }catch(Exception error){MessageBox.Show(f,error.Message,"Could not change game path");}
            }
        };
        // Make room for a mode selector while keeping the full hotkey table height.
        foreach(Control control in f.Controls)if(control!=hero)control.Top+=44;
        f.ClientSize=new Size(850,874);
        LabelAt(f,"Mode",38,132,60,26,10,true);
        var mode=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(102,128,725,30)};
        mode.Items.AddRange(new object[]{"Standard CmdPause (hotkeys and tactical pause)","Pause-only companion (use with another mod)"});
        mode.SelectedIndex=0;f.Controls.Add(mode);
        var standardControls=f.Controls.Cast<Control>().Where(c=>c!=hero && c!=mode && c.Top>=174).ToArray();
        var companion=new CompanionPanel{Location=new Point(22,196),Visible=false};f.Controls.Add(companion);
        mode.SelectedIndexChanged+=delegate{
            grid.CancelCapture();
            if(controller!=null){controller.Dispose();controller=null;}
            companion.Deactivate();
            bool standard=mode.SelectedIndex==0;
            foreach(var control in standardControls)control.Visible=standard;
            companion.Visible=!standard;
            if(standard)controller=new TacticalPause(Game,f,()=>pause);
        };
        f.FormClosed+=delegate{companion.Deactivate();if(controller!=null)controller.Dispose();};
        return f;
    }
    [STAThread] static void Main(string[] args){
        Application.EnableVisualStyles();
        try{if(!FindGame())return;Load();using(var form=Build()){
            if(args.Contains("--check")){form.CreateControl();Console.WriteLine("Loaded "+maps.Sum(s=>blocks.Matches(s).Count)+" command definitions");return;}
            Application.Run(form);
        }}catch(Exception e){if(args.Contains("--check")){Console.WriteLine(e);Environment.ExitCode=1;}else MessageBox.Show(e.Message,"Zero Hour Tactical");}
    }
}
















