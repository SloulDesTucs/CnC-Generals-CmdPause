using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class PauseIndicator : Form {
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out Rectangle rect);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr hwnd,ref Point origin);
    readonly Font badgeFont=new Font("Segoe UI",11,FontStyle.Bold);
    internal PauseIndicator(){
        FormBorderStyle=FormBorderStyle.None;
        ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
        AutoScaleMode=AutoScaleMode.None;BackColor=Color.FromArgb(24,39,39);Opacity=0.94;
        AccessibleName="Paused";
    }
    protected override bool ShowWithoutActivation { get{return true;} }
    protected override CreateParams CreateParams { get{
        var p=base.CreateParams;
        // Layered, click-through, non-activating tool window.
        p.ExStyle|=0x00080000|0x20|0x08000000|0x80;return p;
    }}
    internal void Place(IntPtr game){
        Rectangle client;Point origin=Point.Empty;
        if(game==IntPtr.Zero || !GetClientRect(game,out client) || !ClientToScreen(game,ref origin) || client.Width<120 || client.Height<60){Hide();return;}
        var size=TextRenderer.MeasureText("Paused",badgeFont);
        int width=size.Width+18,height=size.Height+8;
        var target=new Rectangle(origin.X+client.Width-width-14,origin.Y+14,width,height);
        if(Bounds!=target)Bounds=target;
        if(!Visible)Show();
    }
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);
        TextRenderer.DrawText(e.Graphics,"Paused",badgeFont,ClientRectangle,Color.White,
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
    }
    protected override void Dispose(bool disposing){if(disposing)badgeFont.Dispose();base.Dispose(disposing);}
}
