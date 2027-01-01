using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Win32;

partial class Axioo {
 public static string[] names={"Colour Transform","Breathe","Ketukan Keyboard","Transisi Kustom","Beat Musik","Warna Tetap"};
 static Typing typing;
 static bool PreviewTyping(){
    return window!=null && window.ContainsFocus && window.draft!=null && window.draft.mode==2;
 }
 static void OnTap(){
    if(current.mode==2)current.Tap();
    if(window!=null && window.draft!=null && window.draft.mode==2 && (current.mode==2 || PreviewTyping()))window.draft.Tap();
 }
 public static Scene current=new Scene();
 public static Stopwatch preview=Stopwatch.StartNew();
 static Stopwatch clock=Stopwatch.StartNew(),elapsed=Stopwatch.StartNew();
 static Rhythm beat=new Rhythm();
 public static ToolStripMenuItem auto;
 static Studio window;
 static Color last=Color.Empty;
 static bool bridgeReady;
 static long checkBridgeAt;
 const string Preferences=@"Software\AxiooKeyboardRGB";
 public static void SetAuto(bool value){
    try{Auto(value);auto.Checked=value;}catch(Exception ex){MessageBox.Show(ex.Message,Title);}
    if(window!=null&&!window.IsDisposed)window.UpdateAuto();
 }
 static void Open(){
    if(window==null||window.IsDisposed)window=new Studio();
    if(!window.Visible){window.Sync();window.Show();}
    window.WindowState=FormWindowState.Normal;window.Activate();
 }
 public static void SwitchOff(){
    Stop();
    using(var key=Registry.CurrentUser.CreateSubKey(Preferences))key.SetValue("LastMode",-1);
 }
 public static void Apply(Scene scene,bool save=true){
    try{
        if(scene.mode<0){Stop();return;}
        if(scene.mode==2&&!typing.Enable(true))throw new InvalidOperationException("Windows tidak dapat mengaktifkan Ketukan Keyboard.");
        current=scene;clock.Restart();last=Color.Empty;
        if(scene.mode==2)scene.Illuminate();
        checkBridgeAt=0;
        RefreshBridge();
        if(save)using(var key=Registry.CurrentUser.CreateSubKey(Preferences)){
            key.SetValue("Speed",scene.speed);
            key.SetValue("TypingFade",scene.fade);
            key.SetValue("TypingMin",scene.typingMin);
            key.SetValue("TypingMax",scene.typingMax);
            key.SetValue("TypingRainbow",scene.rainbow?1:0);
            key.SetValue("TypingPalette",Array.ConvertAll(scene.taps,c=>c.ToArgb().ToString()));
            key.SetValue("BeatColor",scene.beatColor.ToArgb());
            key.SetValue("BassSensitivity",scene.sensitivity);
            key.SetValue("BeatMin",scene.minimum);
            key.SetValue("BeatMax",scene.maximum);
            for(int i=0;i<3;i++)key.SetValue("Color"+i,scene.colors[i].ToArgb());
            key.SetValue("LastMode",scene.mode);
        }
    }catch(Exception ex){MessageBox.Show(ex.Message,Title);}
    if(window!=null&&window.Visible)window.Sync();
 }
 static void RefreshBridge(){
    if(current.mode<0 || elapsed.ElapsedMilliseconds<checkBridgeAt)return;
    bridgeReady=Bridge.Present();
    checkBridgeAt=elapsed.ElapsedMilliseconds+5000;
    if(!bridgeReady)last=Color.Empty;
    status.Text=bridgeReady?"Aktif · "+names[current.mode]:"Simulasi · Driver belum terdeteksi";
    tray.Text="Pongo RGB - "+status.Text;
    if(window!=null && window.Visible)window.active.Text=status.Text;
 }
 static void Tick(){
    bool visible=window!=null&&window.Visible&&window.WindowState!=FormWindowState.Minimized;
    if(!typing.Enable(current.mode==2||PreviewTyping()) && visible && window.draft.mode==2)
        window.note.Text="Windows tidak dapat membaca ketukan. Coba buka ulang aplikasi.";
    if(current.mode==4||visible&&window.draft.mode==4){
        long ms=elapsed.ElapsedMilliseconds;
        beat.Read(ms);
        if(current.mode==4)current.React(beat,ms);
        if(visible&&window.draft.mode==4)window.draft.React(beat,ms);
    }
    else if(beat.Available)beat.Close();
    var color=current.Frame(clock.Elapsed.TotalSeconds,beat);
    RefreshBridge();
    if(bridgeReady&&current.mode>=0&&color!=last){
        try{ Lights.Send(color);last=color; }
        catch(Exception ex){Stop();MessageBox.Show("Lampu tidak dapat diatur. "+ex.Message,Title);}
    }
    if(visible){
        var view=window.keyboard;
        var next=window.edited?window.draft.Frame(preview.Elapsed.TotalSeconds,beat):color;
        if(next!=view.tone){view.tone=next;view.Invalidate();}
        if(window.draft.mode==4)window.note.Text=!beat.Available?"Keluaran audio tidak tersedia. Periksa speaker atau headphone.":
            "Denyut bass   •   Kecerahan "+Math.Round(window.draft.Brightness)+"%"+(window.edited?"   •   Klik Terapkan untuk menyimpan.":"");
    }
 }
 static void Run(){
    using(var key=Registry.CurrentUser.CreateSubKey(Preferences)){
        int mode=(int)key.GetValue("LastMode",0);
        current.mode=mode>=-1&&mode<names.Length?mode:0;
        current.typingMin=Math.Max(0,Math.Min(99,(int)key.GetValue("TypingMin",0)));
        current.typingMax=Math.Max(current.typingMin+1,Math.Min(100,(int)key.GetValue("TypingMax",100)));
        current.speed=Math.Min(300,Math.Max(25,(int)key.GetValue("Speed",100)));
        current.fade=Math.Max(2,Math.Min(100,(int)key.GetValue("TypingFade",20)));
        current.rainbow=(int)key.GetValue("TypingRainbow",1)!=0;
        var saved=key.GetValue("TypingPalette") as string[];
        if(saved!=null && saved.Length>0)current.taps=Array.ConvertAll(saved,s=>Color.FromArgb(int.Parse(s)));
        for(int i=0;i<3;i++)current.colors[i]=Color.FromArgb((int)key.GetValue("Color"+i,current.colors[i].ToArgb()));
        current.beatColor=Color.FromArgb((int)key.GetValue("BeatColor",current.colors[0].ToArgb()));
        current.sensitivity=Math.Max(0,Math.Min(100,(int)key.GetValue("BassSensitivity",65)));
        current.minimum=Math.Max(0,Math.Min(99,(int)key.GetValue("BeatMin",5)));
        current.maximum=Math.Max(current.minimum+1,Math.Min(100,(int)key.GetValue("BeatMax",100)));
    }
    using(typing=new Typing(OnTap))
    using(tray=new NotifyIcon())
    using(var menu=new ContextMenuStrip())
    using(var timer=new System.Windows.Forms.Timer())
    using(var icon=Look.WindowIcon(SystemInformation.SmallIconSize.Width))
    using(var show=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\AxiooStudioShow"))
    using(var quit=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\AxiooRGBInstall")){
        tray.Icon=icon;tray.ContextMenuStrip=menu;
        status=new ToolStripMenuItem(Title){Enabled=false};
        menu.Items.Add(status);
        menu.Items.Add("Pengaturan & simulasi",null,delegate{Open();});
        menu.Items.Add(new ToolStripSeparator());
        for(int i=0;i<names.Length;i++){
            int n=i;
            menu.Items.Add(names[n],null,delegate{var scene=current.Copy();scene.mode=n;Apply(scene);});
        }
        menu.Items.Add("Matikan efek",null,delegate{SwitchOff();});
        menu.Items.Add(new ToolStripSeparator());
        auto=new ToolStripMenuItem("Pulihkan mode terakhir saat masuk Windows");
        auto.Checked=(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+Key,Name,null)==Command;
        auto.Click+=delegate{SetAuto(!auto.Checked);};
        menu.Items.Add(auto);
        menu.Items.Add("Keluar",null,delegate{Application.Exit();});
        tray.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)Open();};
        tray.Visible=true;
        timer.Interval=32;
        timer.Tick+=delegate{
            if(quit.WaitOne(0)){Application.Exit();return;}
            if(show.WaitOne(0))Open();
            Tick();
            int interval=current.mode==2||PreviewTyping()?16:(current.mode>=0&&current.mode<=4)||window!=null&&window.Visible?32:350;
            if(timer.Interval!=interval)timer.Interval=interval;
        };
        try{
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"/typing")>=0)current.mode=2;
            bool demo=Array.IndexOf(Environment.GetCommandLineArgs(),"/previewrgb")>=0;
            if(demo)current.mode=0;
            Apply(current.Copy(),!demo);timer.Start();
            if(demo)Open();
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"/typing")>=0)Open();
            if(Environment.GetCommandLineArgs().Length==1)Open();
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"/beat")>=0){
                var music=current.Copy();music.mode=4;Apply(music);Open();
            }
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"/beatpreview")>=0){
                Open();window.draft.mode=4;window.Changed();
            }
            Application.Run();
        }finally{timer.Stop();tray.Visible=false;Stop();beat.Close();}
    }
 }
}

