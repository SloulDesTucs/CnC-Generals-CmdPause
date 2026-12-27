using System;
using System.Windows.Forms;

internal sealed class BindingGrid : DataGridView {
    internal Func<int,Keys,bool> Record;
    internal DataGridViewRow Listening;
    string originalShortcut;
    internal void CancelCapture(){
        if(Listening!=null){Listening.Cells[1].Value=originalShortcut;Listening=null;}
    }
    internal void BeginCapture(DataGridViewRow row){
        CancelCapture();CurrentCell=row.Cells[1];Focus();Listening=row;originalShortcut=(string)row.Cells[1].Value;row.Cells[1].Value="Press a key…";
    }
    protected override bool ProcessCmdKey(ref Message msg,Keys keys){
        if(Listening==null)return base.ProcessCmdKey(ref msg,keys);
        Keys main=keys & Keys.KeyCode;
        if(main==Keys.Escape){CancelCapture();return true;}
        if(main==Keys.ShiftKey || main==Keys.ControlKey || main==Keys.Menu)return true;
        int scan=(int)((msg.LParam.ToInt64()>>16)&0x7f);
        if((msg.LParam.ToInt64()&(1L<<24))!=0)scan|=128;
        if(Record(scan,keys & Keys.Modifiers))Listening=null;
        return true;
    }
    protected override void OnLostFocus(EventArgs e){CancelCapture();base.OnLostFocus(e);}
}





