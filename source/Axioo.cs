using System;
using System.IO;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

partial class Axioo {
    const string Title = "Axioo Keyboard RGB";
    const string Key = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Name = "AxiooKeyboardRGB";
    static readonly string Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs",Name);
    static readonly string App = Path.Combine(Dir,Title+".exe");
    static readonly string Link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),Title+".lnk");
    static readonly string Command = "\""+App+"\" /startup";
    public static NotifyIcon tray;
    public static ToolStripMenuItem status;
    static void Auto(bool on) {
        using(var k=Registry.CurrentUser.CreateSubKey(Key)){
            if(on) k.SetValue(Name,Command);
            else if((string)k.GetValue(Name)==Command) k.DeleteValue(Name,false);
        }
    }
    static void Install(Mutex mutex,bool fresh){
        bool start;
        bool update=File.Exists(App);
        using(var form=new Setup(Dir,update,!update||(string)Registry.GetValue(@"HKEY_CURRENT_USER\"+Key,Name,null)==Command)){
            if(form.ShowDialog()!=DialogResult.OK)return;
            start=form.login.Checked;
        }
        if(!fresh){
            EventWaitHandle signal;
            if(EventWaitHandle.TryOpenExisting(@"Local\AxiooRGBInstall",out signal)){
                using(signal) signal.Set();
                try {fresh=mutex.WaitOne(6000);} catch(AbandonedMutexException){fresh=true;}
            }
            if(!fresh) throw new Exception("Klik kanan ikon tray dan pilih Keluar, lalu buka installer lagi.");
        }
        Directory.CreateDirectory(Dir);
        string dll=Path.Combine(Dir,"InsydeDCHU.dll");
        using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("InsydeDCHU.dll"))
        using(var output=File.Create(dll+".new")) input.CopyTo(output);
        File.Copy(Application.ExecutablePath,App+".new",true);
        for(int retry=0;;retry++){
            try{
                if(File.Exists(dll+".new")){
                    if(File.Exists(dll))File.Replace(dll+".new",dll,null);
                    else File.Move(dll+".new",dll);
                }
                if(File.Exists(App))File.Replace(App+".new",App,null);
                else File.Move(App+".new",App);
                break;
            }catch(IOException){if(retry>=20)throw;Thread.Sleep(100);}
        }
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic shortcut=shell.CreateShortcut(Link);
        shortcut.TargetPath=App;
        shortcut.WorkingDirectory=Dir;
        shortcut.IconLocation=App+",0";
        shortcut.Save();
        Auto(start);
        mutex.ReleaseMutex();
        Process.Start(App);
    }
    public static void Stop(){
        current.mode=-1;
        status.Text="Efek berhenti";
        if(window!=null&&window.Visible)window.Sync();
        tray.Text=Title+" - Berhenti";
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();
        try{
            bool installed=String.Equals(Application.ExecutablePath,App,StringComparison.OrdinalIgnoreCase);
            bool fresh;
            using(var mutex=new Mutex(true,@"Local\AxiooKeyboardRGB",out fresh)){
                if(!installed){Install(mutex,fresh);return;}
                if(!fresh){
                    EventWaitHandle show;
                    if(EventWaitHandle.TryOpenExisting(@"Local\AxiooStudioShow",out show)){
                        using(show)show.Set();
                    }
                    return;
                }
                Run();
            }
        } catch(Exception e){MessageBox.Show(e.Message,Title,MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
}


