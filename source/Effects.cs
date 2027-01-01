using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Threading;

[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Devices {
 void EnumDevices(int flow,int mask,out IntPtr list);
 void GetDefaultAudioEndpoint(int flow,int role,out Endpoint device);
}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Endpoint {
 void Activate(ref Guid id,int context,IntPtr args,[MarshalAs(UnmanagedType.IUnknown)]out object meter);
 void OpenPropertyStore(int access,out IntPtr store);
 void GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);
}
class Scene {
 public int mode,speed=100,sensitivity=65,minimum=5,maximum=100;
 double pulse;
 long lastBeat=-1000;
 public void React(Rhythm audio,long ms){
    double threshold=0.06+1.25*Math.Pow(1-sensitivity/100.0,2);
    if(!audio.Available){pulse=0;return;}
    if(audio.strength>threshold && ms-lastBeat>=155){pulse=1;lastBeat=ms;}
    else pulse*=audio.decay;
    if(pulse<0.005)pulse=0;
 }
 public double Brightness {get{return minimum+(maximum-minimum)*pulse;}}
 public Color[] colors={Color.FromArgb(0,222,242),Color.FromArgb(126,69,255),Color.FromArgb(255,52,123)};
 static readonly Color[] rgb={Color.Red,Color.Lime,Color.Blue};
 public bool rainbow=true;
 public int fade=20,typingMin=0,typingMax=100;
 public Color[] taps={Color.Cyan,Color.DeepSkyBlue,Color.BlueViolet,Color.DeepPink,Color.OrangeRed,Color.Gold,Color.LimeGreen,Color.SpringGreen};
 public static readonly Stopwatch tapClock=Stopwatch.StartNew();
 long litAt;
 int tapIndex;
 public void Illuminate(){litAt=tapClock.ElapsedMilliseconds;}
 public void Tap(){
    tapIndex=(tapIndex+1)%(rainbow?1530:taps.Length);
    Illuminate();
 }
 static readonly Color[] wheel={Color.Red,Color.Yellow,Color.Lime,Color.Cyan,Color.Blue,Color.Magenta,Color.Red};
 Color TypingColor(){
    int hue=(tapIndex*137)%1530;
    Color tone=rainbow?Mix(wheel[hue/255],wheel[hue/255+1],(hue%255)/255.0):taps[tapIndex%taps.Length];
    double f=Math.Max(0,Math.Min(1,(tapClock.ElapsedMilliseconds-litAt-350)/(fade*100.0)));
    double percent=typingMax-(typingMax-typingMin)*f*f*(3-2*f);
    return Mix(Color.Black,tone,percent/100.0);
 }
 public Color beatColor=Color.FromArgb(0,222,242);
 public Scene Copy(){
    var copy=(Scene)MemberwiseClone();
    copy.colors=(Color[])colors.Clone();
    copy.taps=(Color[])taps.Clone();
    return copy;
 }
 static Color Mix(Color a,Color b,double t){
    return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));
 }
 public Color Frame(double t,Rhythm beat){
    if(mode<0)return Color.Black;
    if(mode==5)return colors[0];
    if(mode==4)return Mix(Color.Black,beatColor,Brightness/100.0);
    if(mode==3)t*=speed/100.0;
    if(mode==2)return TypingColor();
    Color[] palette=mode==3?colors:rgb;
    int i=(int)t%palette.Length;
    double f=t-Math.Floor(t);
    if(mode==1)return Mix(Color.Black,palette[i],Math.Sin(f*Math.PI));
    return Mix(palette[i],palette[(i+1)%palette.Length],f);
 }
}
class Lights {
 [DllImport("InsydeDCHU.dll",ExactSpelling=true)]
 static extern uint SetDCHU_Data(uint command,byte[] data,uint size);
 public static void Send(Color c){
    SetDCHU_Data(103,new byte[]{c.G,c.R,c.B,240},4);
 }
}


