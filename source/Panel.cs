using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class KeyboardView:Control {
 public Color tone;
 public KeyboardView(){DoubleBuffered=true;BackColor=Look.Base;}
 protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;
    g.ScaleTransform(Width/580f,Height/192f);
    g.SmoothingMode=SmoothingMode.AntiAlias;
    Look.Plate(g,Color.FromArgb(6,6,7),Look.Line,1,1,577,189,8);
    using(var halo=new Pen(Color.FromArgb(43,tone),8))
    using(var outline=Look.Box(12,11,554,168,8))g.DrawPath(halo,outline);
    string[] rows={"Esc 1 2 3 4 5 6 7 8 9 0 - + Del","Tab Q W E R T Y U I O P [ ] \\","Caps A S D F G H J K L ; ' Enter","Shift Z X C V B N M , . / Shift","Ctrl Win Alt Space Alt Fn ← ↑ ↓ →"};
    using(var font=new Font("Segoe UI",8,FontStyle.Bold))
    using(var align=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
    using(var ink=new SolidBrush(Color.FromArgb(255,Math.Max(110,(int)tone.R),Math.Max(110,(int)tone.G),Math.Max(110,(int)tone.B))))
    using(var fill=new SolidBrush(Color.FromArgb(28+tone.R/7,28+tone.G/7,30+tone.B/7)))
    using(var edge=new Pen(Color.FromArgb(50+tone.R*4/5,50+tone.G*4/5,50+tone.B*4/5),1.25f))
    using(var glow=new Pen(Color.FromArgb(42,tone),5)){
        for(int r=0;r<5;r++){
            var keys=rows[r].Split(' ');
            float x=16;
            foreach(string k in keys){
                float w=39;
                if(k=="Space")w=195;
                if(k=="Caps"||k=="Enter")w=58.5f;
                if(k=="Shift")w=78;
                float y=15+33*r;
                using(var path=new GraphicsPath()){
                    path.AddArc(x,y,8,8,180,90);path.AddArc(x+w-13,y,8,8,270,90);
                    path.AddArc(x+w-13,y+19,8,8,0,90);path.AddArc(x,y+19,8,8,90,90);path.CloseFigure();
                    g.DrawPath(glow,path);g.FillPath(fill,path);g.DrawPath(edge,path);
                    g.DrawString(k,font,ink,new RectangleF(x,y,w-5,27),align);
                }
                x+=w;
            }
        }
    }
 }
}

class Studio:Form {
 public Scene draft;
 public bool edited;
 public KeyboardView keyboard=new KeyboardView();
 public Label note,active;
 Button[] modes=new Button[6],swatches=new Button[3];
 Dial speed;
 Label rate,palette;
 Button beatPicker;
 Button spectrum,custom;
 Dial fade;
 Label duration;
 Dial[] bassBars=new Dial[3];
 Label[] bassLabels=new Label[3];
 string[] bassNames={"Sensitivitas bass","Cahaya min.","Cahaya maks."};
 CheckBox startup;
 bool updating;
 Color surface=Color.FromArgb(46,45,49),accent=Look.Accent,muted=Look.Sub;
 Label heading,description,details;
 Button apply;
 protected override void OnPaint(PaintEventArgs e){
    base.OnPaint(e);
    var g=e.Graphics;
    g.SmoothingMode=SmoothingMode.AntiAlias;
    using(var b=new SolidBrush(Look.Rail))g.FillRectangle(b,0,0,226,554);
    Look.Stripe(g,910);
    Look.Mark(g,7,7,76);
    Look.Plate(g,Look.Card,Look.Line,250,325,634,149,8);
    using(var p=new Pen(Look.Line)){
        g.DrawLine(p,0,554,910,554);
        g.DrawLine(p,20,449,205,449);
        g.DrawLine(p,456,575,456,617);
    }
 }
 T Add<T>(T c,int x,int y,int w,int h) where T:Control{
    c.SetBounds(x,y,w,h);Controls.Add(c);return c;
 }
 Label Caption(string text,int x,int y,int w,int h,float size,Color color){
    return Add(new Label{Text=text,ForeColor=color,BackColor=y>=325&&y<474&&x>=250?Look.Card:x<226&&y<554?Look.Rail:Look.Base,Font=new Font("Segoe UI",size,FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft},x,y,w,h);
 }
 Button ActionButton(string text,int x,int y,int w,int h,Action click){
    var b=Add(new ActionKey{Text=text,BackColor=surface,surround=x<226?Look.Rail:y>=475?Look.Base:Look.Card},x,y,w,h);
    b.FlatAppearance.BorderSize=0;
    b.Click+=delegate{click();};return b;
 }
 public Studio(){
    Text="Pongo RGB  •  Pengaturan";Icon=Look.WindowIcon();
    DoubleBuffered=true;
    Font=new Font("Segoe UI",10);ForeColor=Look.Ink;BackColor=Look.Base;
    FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
    ClientSize=new Size(910,638);AutoScaleMode=AutoScaleMode.None;
    Caption("AXIOO",84,13,132,22,9,muted);
    Caption("PONGO",81,30,142,40,20,ForeColor).Font=new Font("Segoe UI Black",20,FontStyle.Italic);
    Caption("MODE CAHAYA",22,81,180,28,9,muted);
    heading=Caption("",250,15,335,48,20,ForeColor);
    heading.Font=new Font("Segoe UI Semibold",20);
    active=Caption("",590,19,294,40,10,accent);active.TextAlign=ContentAlignment.MiddleRight;
    Add(keyboard,250,70,634,210);
    note=Caption("",252,282,632,36,9.5f,muted);
    description=Caption("",275,344,580,40,14,ForeColor);
    details=Caption("",275,385,580,60,10,muted);
    for(int i=0;i<6;i++){
        int n=i;
        modes[i]=ActionButton(Axioo.names[i],11,117+i*53,204,48,delegate{draft.mode=n;Changed();});
        ((ActionKey)modes[i]).symbol=i;
    }
    palette=Caption("Palet kustom",275,348,260,30,10,muted);
    beatPicker=ActionButton("",275,340,584,40,delegate{
        using(var picker=new ColorDialog{FullOpen=true,Color=draft.beatColor}){
            if(picker.ShowDialog(this)!=DialogResult.OK)return;
            draft.beatColor=picker.Color;
            Changed();
        }
    });
    for(int i=0;i<3;i++){
        int n=i;
        swatches[i]=ActionButton("",275+i*94,390,90,46,delegate{
            using(var picker=new ColorDialog{FullOpen=true,Color=draft.colors[n]}){
                if(picker.ShowDialog(this)!=DialogResult.OK)return;
                draft.colors[n]=picker.Color;
                if(draft.mode<2||draft.mode==5 && n!=0)draft.mode=3;
                Changed();
            }
        });
    }
    rate=Caption("",575,348,286,30,10,muted);
    speed=Add(new Dial{Minimum=25,Maximum=300,SmallChange=5,LargeChange=25,AccessibleName="Kecepatan transisi"},570,390,290,42);
    speed.ValueChanged+=delegate{if(!updating){draft.speed=speed.Value;Changed();}};
    spectrum=ActionButton("Pelangi",275,340,190,40,delegate{draft.rainbow=true;Changed();});
    custom=ActionButton("Palet saya",472,340,190,40,delegate{draft.rainbow=false;Changed();});
    ActionButton("Atur warna…",669,340,190,40,EditPalette).Name="editTaps";
    duration=Caption("",275,388,190,28,9.5f,Look.Ink);
    fade=Add(new Dial{Minimum=2,Maximum=100,LargeChange=10,AccessibleName="Durasi redup"},269,418,192,36);
    fade.ValueChanged+=delegate{if(!updating){draft.fade=fade.Value;Changed();}};
    for(int i=0;i<3;i++){
        int n=i;
        bassLabels[i]=Caption("",275+i*197,388,190,28,9.5f,Look.Ink);
        bassBars[i]=Add(new Dial{AccessibleName=bassNames[i]},269+i*197,418,192,36);
        bassBars[i].ValueChanged+=delegate{
            if(updating)return;
            int value=bassBars[n].Value;
            if(draft.mode==2){
                if(n==1)draft.typingMin=Math.Min(value,draft.typingMax-1);
                if(n==2)draft.typingMax=Math.Max(value,draft.typingMin+1);
                Changed();
                return;
            }
            if(n==0)draft.sensitivity=value;
            if(n==1)draft.minimum=Math.Min(value,draft.maximum-1);
            if(n==2)draft.maximum=Math.Max(value,draft.minimum+1);
            Changed();
        };
    }
    startup=Add(new CheckBox{Text="Pulihkan mode terakhir saat masuk Windows",BackColor=Look.Rail,ForeColor=muted,Font=new Font("Segoe UI",9.5f),Cursor=Cursors.Hand},23,460,188,69);
    startup.Click+=delegate{Axioo.SetAuto(startup.Checked);startup.Checked=Axioo.auto.Checked;};
    ActionButton("Matikan efek",250,491,147,45,delegate{Axioo.SwitchOff();Sync();}).ForeColor=Color.LightPink;
    ActionButton("Batal",592,491,108,45,delegate{Sync();Hide();});
    apply=ActionButton("Terapkan",710,491,174,45,delegate{Axioo.Apply(draft.Copy());Sync();});
    apply.BackColor=Look.Red;apply.ForeColor=Look.Ink;
    Caption("Dibuat oleh",25,568,140,22,9,muted);
    Caption("GPT Astra 6.3",25,590,175,28,11,ForeColor);
    Caption("Prompt oleh",234,568,165,22,9,muted);
    Add(Look.Profile(),234,590,173,28);
    Caption("sebagai bentuk donasi bisa follow IG saya",479,568,414,24,10,ForeColor);
    Add(Look.Profile(),479,592,190,26).Text="Buka Instagram  ↗";
    Caption("Komunitas  /  v2.1",700,592,182,26,9,muted).TextAlign=ContentAlignment.MiddleRight;
    FormClosing+=delegate(object s,FormClosingEventArgs e){if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}};
    Sync();
 }
 public void UpdateAuto(){startup.Checked=Axioo.auto.Checked;}
 public void Sync(){
    updating=true;draft=Axioo.current.Copy();edited=false;
    startup.Checked=Axioo.auto.Checked;speed.Value=draft.speed;
    updating=false;RefreshControls();
 }
 public void Changed(){edited=true;if(draft.mode==2)draft.Illuminate();Axioo.preview.Restart();RefreshControls();}
 void EditPalette(){
    using(var dialog=new Form{Text="Palet ketukan",ClientSize=new Size(390,436),StartPosition=FormStartPosition.CenterParent,
        BackColor=BackColor,ForeColor=ForeColor,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
        var list=new ListBox{Bounds=new Rectangle(16,16,358,299),DrawMode=DrawMode.OwnerDrawFixed,ItemHeight=33,
            BackColor=surface,ForeColor=ForeColor,BorderStyle=BorderStyle.None};
        dialog.Controls.Add(list);
        foreach(var c in draft.taps)list.Items.Add(c);
        list.SelectedIndex=0;
        list.DrawItem+=delegate(object sender,DrawItemEventArgs e){
            if(e.Index<0)return;
            e.DrawBackground();
            var color=(Color)list.Items[e.Index];
            using(var brush=new SolidBrush(color))e.Graphics.FillRectangle(brush,10,e.Bounds.Top+5,72,23);
            TextRenderer.DrawText(e.Graphics,(e.Index+1)+"     #"+(color.ToArgb()&0xffffff).ToString("X6"),Font,new Point(96,e.Bounds.Top+6),e.ForeColor);
        };
        Func<string,int,int,int,Button> make=(text,x,y,w)=>{
            var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,38),FlatStyle=FlatStyle.Flat,BackColor=surface};
            b.FlatAppearance.BorderSize=0;dialog.Controls.Add(b);return b;
        };
        Action<bool> pick=append=>{
            int i=list.SelectedIndex;
            if(!append&&i<0)return;
            using(var picker=new ColorDialog{FullOpen=true,Color=append?Color.White:(Color)list.Items[i]}){
                if(picker.ShowDialog(dialog)!=DialogResult.OK)return;
                if(append)list.SelectedIndex=list.Items.Add(picker.Color);
                else list.Items[i]=picker.Color;
            }
        };
        make("+ Tambah",16,325,116).Click+=delegate{pick(true);};
        make("Ubah",138,325,116).Click+=delegate{pick(false);};
        list.DoubleClick+=delegate{pick(false);};
        var remove=make("Hapus",260,325,114);
        remove.Click+=delegate{
            int i=list.SelectedIndex;
            if(i<0||list.Items.Count<=1)return;
            list.Items.RemoveAt(i);list.SelectedIndex=Math.Min(i,list.Items.Count-1);
        };
        var cancel=make("Batal",142,382,100);cancel.DialogResult=DialogResult.Cancel;dialog.CancelButton=cancel;
        var save=make("Gunakan",250,382,124);save.BackColor=accent;save.ForeColor=BackColor;save.DialogResult=DialogResult.OK;
        if(dialog.ShowDialog(this)!=DialogResult.OK)return;
        draft.taps=new Color[list.Items.Count];
        for(int i=0;i<draft.taps.Length;i++)draft.taps[i]=(Color)list.Items[i];
        draft.rainbow=false;Changed();
    }
 }
 void RefreshControls(){
    active.Text=Axioo.status.Text;
    heading.Text=draft.mode<0?"Pilih mode":Axioo.names[draft.mode];
    apply.Text=edited?"Terapkan perubahan":"Terapkan";
    for(int i=0;i<6;i++){
        modes[i].BackColor=i==draft.mode?accent:Look.Rail;
        modes[i].ForeColor=i==draft.mode?accent:Look.Sub;
    }
    for(int i=0;i<3;i++){
        var c=draft.colors[i];swatches[i].BackColor=c;
        swatches[i].Text="#"+(c.ToArgb()&0xffffff).ToString("X6");
        swatches[i].ForeColor=c.R*299+c.G*587+c.B*114>145000?Color.Black:Color.White;
    }
    bool music=draft.mode==4;
    bool typing=draft.mode==2;
    bool transition=draft.mode==3,solid=draft.mode==5;
    palette.Visible=transition||solid;
    palette.Text=solid?"Warna lampu":"Urutan warna";
    description.Visible=details.Visible=draft.mode<2;
    description.Text=draft.mode<0?"Efek dinonaktifkan":draft.mode==0?"Merah   →   Hijau   →   Biru":"Terang dan redup bergantian";
    details.Text=draft.mode<0?"Pilih mode di sebelah kiri untuk melihat pratinjau.":
        draft.mode==0?"Warna beralih mulus setiap detik. Untuk membuat urutan warna sendiri, pilih Transisi Kustom.":
        "Lampu perlahan menyala dan meredup secara bergantian dalam tiga warna.";
    spectrum.Visible=custom.Visible=Controls["editTaps"].Visible=fade.Visible=duration.Visible=typing;
    spectrum.BackColor=draft.rainbow?Look.Red:surface;
    spectrum.ForeColor=ForeColor;
    custom.BackColor=draft.rainbow?surface:Look.Red;
    custom.ForeColor=ForeColor;
    custom.Text="Palet saya · "+draft.taps.Length;
    duration.Text="Durasi redup   "+(draft.fade/10.0).ToString("0.0")+" detik";
    updating=true;
    fade.Value=draft.fade;
    for(int i=0;i<3;i++){
        int value=i==0?draft.sensitivity:i==1?draft.minimum:draft.maximum;
        if(typing&&i>0)value=i==1?draft.typingMin:draft.typingMax;
        bassBars[i].Visible=bassLabels[i].Visible=music||(typing&&i>0);
        bassBars[i].Value=value;
        bassLabels[i].Text=bassNames[i]+"   "+value+"%";
    }
    updating=false;
    for(int i=0;i<3;i++)swatches[i].Visible=transition||solid&&i==0;
    swatches[0].Width=solid?584:90;
    if(solid)swatches[0].Text="Pilih warna   •   "+swatches[0].Text;
    speed.Visible=rate.Visible=transition;
    beatPicker.Visible=music;
    var tone=draft.beatColor;
    beatPicker.BackColor=tone;
    beatPicker.ForeColor=tone.R*299+tone.G*587+tone.B*114>145000?Color.Black:Color.White;
    beatPicker.Text="Pilih warna   •   #"+(tone.ToArgb()&0xffffff).ToString("X6");
    speed.Enabled=draft.mode==3;
    rate.Text="Kecepatan transisi kustom   "+(draft.speed/100.0).ToString("0.00")+"×";
    if(draft.mode==2){
        note.Text=(draft.typingMin==0?"Lampu padam setelah meredup.":"Saat diam, cahaya meredup ke "+draft.typingMin+"%.")+
            (edited?" Klik Terapkan untuk menyimpan.":" Ketuk untuk kembali ke "+draft.typingMax+"%.");
        return;
    }
    note.Text=edited?"Pratinjau   •   Klik Terapkan perubahan untuk menyimpan pilihanmu.":
        draft.mode==5?"Klik warna di bawah untuk mengganti warna lampu.":
        draft.mode<0?"Efek berhenti. Pilih efek untuk melihat simulasi.":
        transition?"Klik kotak warna untuk mengatur palet.":"Simulasi keyboard   •   Satu zona";
 }
}

