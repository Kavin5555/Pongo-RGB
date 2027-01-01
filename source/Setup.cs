using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

static class Bridge {
    // Device interface requested by the bundled InsydeDCHU.dll.
    [DllImport("cfgmgr32.dll",ExactSpelling=true)]
    static extern uint CM_Get_Device_Interface_List_SizeW(out uint length,ref Guid deviceClass,IntPtr deviceId,uint flags);
    public static bool Present(){
        var id=new Guid("86994c74-ad43-4812-b7e7-0c420b5c5fd7");
        uint length;
        return CM_Get_Device_Interface_List_SizeW(out length,ref id,IntPtr.Zero,0)==0 && length>1;
    }
}

sealed class Setup:Form {
 public CheckBox login;
 Label Line(string title,int y,int height,float size,Color color){
    var label=new Label{Text=title,Location=new Point(30,y),Size=new Size(424,height),ForeColor=color,
        Font=new Font("Segoe UI",size),TextAlign=ContentAlignment.MiddleLeft};
    Controls.Add(label);return label;
 }
 public Setup(string destination,bool isUpdate,bool start){
    Text="Pongo RGB  •  Instalasi";
    Icon=Look.WindowIcon();
    ClientSize=new Size(484,462);
    StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;
    MaximizeBox=MinimizeBox=false;BackColor=Look.Base;ForeColor=Look.Ink;DoubleBuffered=true;
    Font=new Font("Segoe UI",10);
    var title=Line("PONGO RGB",18,46,21,Look.Ink);
    title.SetBounds(110,15,360,46);title.BackColor=Color.Black;
    title.Font=new Font("Segoe UI Black",21,FontStyle.Italic);
    Line("Edisi komunitas   /   Windows x64   /   v2.1",60,25,9,Look.Sub).SetBounds(113,58,360,25);
    Controls[1].BackColor=Color.Black;
    bool ready=Bridge.Present();
    Line(ready?"Insyde ACPI Bridge terdeteksi":"Insyde ACPI Bridge belum terdeteksi",108,31,12,ready?Look.Ink:Look.Accent);
    Line(ready?"Kamu bisa langsung mencoba efek RGB. Hasilnya tergantung dukungan keyboard dan firmware laptop.":
        "Pasang driver yang sesuai dengan model laptopmu, lalu buka kembali aplikasi. Paket ini tidak memasang driver.",143,55,10,Look.Sub);
    var support=new LinkLabel{Text="Cari driver di situs Axioo  ↗",LinkColor=Look.Accent,ActiveLinkColor=Look.Ink,LinkBehavior=LinkBehavior.HoverUnderline};
    support.SetBounds(31,200,330,26);
    support.LinkClicked+=delegate{
        try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://drivers.axiooworld.com/"){UseShellExecute=true});}
        catch(Exception){MessageBox.Show("Buka https://drivers.axiooworld.com/ di browser.");}
    };
    Controls.Add(support);
    Line("Folder aplikasi",235,24,9,Look.Sub);
    var folder=Line(destination,259,45,9,Look.Ink);folder.AutoEllipsis=true;
    login=new CheckBox{Checked=start,Text="Pulihkan mode terakhir saat masuk Windows",Cursor=Cursors.Hand};
    login.SetBounds(30,310,424,36);Controls.Add(login);
    var cancel=new ActionKey{Text="Batal",BackColor=Look.Card,surround=Look.Base,DialogResult=DialogResult.Cancel};
    cancel.SetBounds(30,382,140,46);Controls.Add(cancel);CancelButton=cancel;
    var ok=new ActionKey{Text=isUpdate?"Perbarui dan buka":"Pasang dan buka",ForeColor=Look.Ink,BackColor=Look.Red,surround=Look.Base,DialogResult=DialogResult.OK};
    ok.SetBounds(226,382,228,46);Controls.Add(ok);AcceptButton=ok;
 }
 protected override void OnPaint(PaintEventArgs e){
    base.OnPaint(e);
    e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    e.Graphics.FillRectangle(Brushes.Black,0,0,Width,98);
    Look.Stripe(e.Graphics,Width);
    Look.Mark(e.Graphics,14,6,90);
 }
}
