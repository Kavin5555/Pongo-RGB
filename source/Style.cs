using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Pongo RGB")]
[assembly: AssemblyProduct("Pongo RGB • Edisi Komunitas")]
[assembly: AssemblyDescription("Dibuat oleh GPT Astra 6.3 • Prompt oleh @mojinkino")]
[assembly: AssemblyVersion("2.1.0.0")]
[assembly: AssemblyFileVersion("2.1.0.0")]

static class Look {
 public static readonly Color Base=Color.FromArgb(14,14,16), Rail=Color.Black,
   Card=Color.FromArgb(27,27,30),Line=Color.FromArgb(55,55,60),Accent=Color.FromArgb(255,84,89),
   Red=Color.FromArgb(212,15,31),Ink=Color.FromArgb(250,249,249),Sub=Color.FromArgb(188,185,190);
 static readonly Bitmap logo=LoadMark();
 public static Icon WindowIcon(int size=32){
    using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Pongo.ico"))
    using(var icon=new Icon(stream,size,size))return (Icon)icon.Clone();
 }
 static Bitmap LoadMark(){
    using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Pongo.png"))
    using(var source=Image.FromStream(stream))return new Bitmap(source);
 }
 public static GraphicsPath Box(float x,float y,float w,float h,float r){
    var p=new GraphicsPath();float d=2*r;
    p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
    p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
    p.CloseFigure();return p;
 }
 public static void Plate(Graphics g,Color fill,Color stroke,int x,int y,int w,int h,int radius){
    using(var path=Box(x,y,w,h,radius))
    using(var brush=new SolidBrush(fill))
    using(var edge=new Pen(stroke)){g.FillPath(brush,path);g.DrawPath(edge,path);}
 }
 public static void Stripe(Graphics g,int w){
    using(var b=new LinearGradientBrush(new Rectangle(0,0,w,4),Color.Red,Color.FromArgb(76,5,13),0f)){
        g.FillRectangle(b,0,0,w,4);
        for(int i=0;i<3;i++){
            int x=w-63+i*15;
            g.FillPolygon(b,new Point[]{new Point(x,4),new Point(x+9,4),new Point(x+2,13),new Point(x-7,13)});
        }
    }
 }
 public static void Mark(Graphics g,int x,int y,int size){
    var state=g.Save();
    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
    g.DrawImage(logo,x,y,size,size);
    g.Restore(state);
 }
 public static LinkLabel Profile(){
    var link=new LinkLabel{Text="@mojinkino",AccessibleName="Instagram @mojinkino",Font=new Font("Segoe UI Semibold",10),LinkColor=Accent,ActiveLinkColor=Color.White,VisitedLinkColor=Accent,LinkBehavior=LinkBehavior.HoverUnderline,TextAlign=ContentAlignment.MiddleLeft,Cursor=Cursors.Hand};
    link.LinkClicked+=delegate{
        try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://www.instagram.com/mojinkino/"){UseShellExecute=true});}
        catch(Exception){MessageBox.Show("Buka https://www.instagram.com/mojinkino/ di browser.","Instagram");}
    };return link;
 }
}
class ActionKey:Button{
 public int symbol=-1;
 public Color surround=Look.Card;
 bool hover;
 public ActionKey(){DoubleBuffered=true;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(surround);
    bool menu=symbol>=0, selected=menu&&BackColor==Look.Accent;
    Color face=selected?Color.FromArgb(60,13,19):BackColor;
    if(hover)face=ControlPaint.Light(face,.12f);
    var color=selected?Look.Ink:ForeColor;
    Look.Plate(g,face,selected?Color.FromArgb(129,24,35):face,1,1,Width-3,Height-3,5);
    if(selected)g.FillRectangle(Brushes.Red,2,9,3,Height-18);
    if(menu){
        g.TranslateTransform(15,Height/2-10);
        using(var pen=new Pen(selected?Look.Accent:color,1.65f)){
            pen.StartCap=pen.EndCap=LineCap.Round;pen.LineJoin=LineJoin.Round;
            switch(symbol){
                case 0:g.DrawArc(pen,2,2,16,16,20,295);g.DrawLines(pen,new[]{new Point(12,6),new Point(17,5),new Point(16,0)});break;
                case 1:g.DrawEllipse(pen,2,2,16,16);g.DrawEllipse(pen,7,7,6,6);break;
                case 2:g.DrawRectangle(pen,0,4,20,13);for(int i=4;i<19;i+=4)g.DrawLine(pen,i,8,i,9);g.DrawLine(pen,6,13,14,13);break;
                case 3:for(int i=0;i<3;i++){int y=4+i*6,x=i==1?13:5;g.DrawLine(pen,1,y,x-2,y);g.DrawLine(pen,x+2,y,19,y);g.DrawEllipse(pen,x-2,y-2,4,4);}break;
                case 4:for(int i=0;i<5;i++){int v=new[]{3,6,9,4,6}[i];g.DrawLine(pen,2+4*i,10-v,2+4*i,10+v);}break;
                case 5:g.DrawEllipse(pen,2,2,16,16);using(var b=new SolidBrush(color))g.FillEllipse(b,6,6,8,8);break;
            }
        }
        g.ResetTransform();
    }
    TextRenderer.DrawText(g,Text,Font,new Rectangle(menu?46:0,0,Width-(menu?48:0),Height),color,TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|(menu?TextFormatFlags.Left:TextFormatFlags.HorizontalCenter));
    if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(5,5,Width-10,Height-10),color,face);
 }
}
