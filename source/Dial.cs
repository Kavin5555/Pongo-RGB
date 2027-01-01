using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class Dial:Control{
 int value;
 public int Minimum=0,Maximum=100,SmallChange=1,LargeChange=5;
 public event EventHandler ValueChanged;
 public int Value{
    get{return value;}
    set{int n=Math.Max(Minimum,Math.Min(Maximum,value));if(n==this.value)return;this.value=n;Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}
 }
 public Dial(){DoubleBuffered=true;TabStop=true;BackColor=Look.Card;Cursor=Cursors.Hand;AccessibleRole=AccessibleRole.Slider;}
 void Slide(int x){Value=Minimum+(int)Math.Round((x-10)*(Maximum-Minimum)/(double)(Width-20));}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left){Focus();Capture=true;Slide(e.X);}}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(Capture&&e.Button==MouseButtons.Left)Slide(e.X);}
 protected override void OnMouseUp(MouseEventArgs e){Capture=false;base.OnMouseUp(e);}
 protected override bool IsInputKey(Keys k){return (k>=Keys.Left&&k<=Keys.Down)||base.IsInputKey(k);}
 protected override void OnKeyDown(KeyEventArgs e){
    switch(e.KeyCode){
        case Keys.Left:case Keys.Down:Value-=SmallChange;break;
        case Keys.Right:case Keys.Up:Value+=SmallChange;break;
        case Keys.PageUp:Value+=LargeChange;break;
        case Keys.PageDown:Value-=LargeChange;break;
        case Keys.Home:Value=Minimum;break;
        case Keys.End:Value=Maximum;break;
    }
    base.OnKeyDown(e);
 }
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
 protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
    int x=10+(Width-20)*(Value-Minimum)/(Maximum-Minimum),y=Height/2;
    using(var b=new SolidBrush(Color.FromArgb(74,71,76)))g.FillRectangle(b,10,y-2,Width-20,4);
    using(var b=new SolidBrush(Look.Accent)){g.FillRectangle(b,10,y-2,x-10,4);g.FillEllipse(b,x-7,y-7,14,14);}
    if(Focused&&ShowFocusCues)g.DrawEllipse(Pens.White,x-9,y-9,18,18);
 }
}
