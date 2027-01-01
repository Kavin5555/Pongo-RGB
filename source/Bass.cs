using System;
using System.Runtime.InteropServices;

[ComImport,Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface AudioClient {
 void Initialize(int share,uint flags,long duration,long period,IntPtr format,IntPtr session);
 void GetBufferSize(out uint frames);
 void GetStreamLatency(out long latency);
 void GetCurrentPadding(out uint frames);
 void IsFormatSupported(int share,IntPtr format,out IntPtr other);
 void GetMixFormat(out IntPtr format);
 void GetDevicePeriod(out long normal,out long min);
 void Start();
 void Stop();
 void Reset();
 void SetEventHandle(IntPtr handle);
 void GetService(ref Guid id,[MarshalAs(UnmanagedType.IUnknown)] out object service);
}
[ComImport,Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface Capture {
 void GetBuffer(out IntPtr data,out uint frames,out uint flags,IntPtr pos,IntPtr time);
 void ReleaseBuffer(uint frames);
 void GetNextPacketSize(out uint size);
}

class Filter {
 readonly double b0,b1,b2,a1,a2;
 double x1,x2,y1,y2;
 public Filter(int rate,double hz,bool high,double q){
    double w=2*Math.PI*hz/rate,c=Math.Cos(w),alpha=Math.Sin(w)/(2*q),d=1+alpha;
    b0=b2=(1+(high?c:-c))/(2*d); b1=(high?-2:2)*b0;
    a1=-2*c/d;a2=(1-alpha)/d;
 }
 public double Step(double x){
    double y=b0*x+b1*x1+b2*x2-a1*y1-a2*y2;
    x2=x1;x1=x;y2=y1;y1=y;return y;
 }
}
class Rhythm {
 AudioClient client;
 Capture capture;
 Filter high,low,roll;
 int channels,bytes,stride;
 bool floating;
 string deviceId;
 byte[] buffer=new byte[0];
 long next,previous;
 double average,prior;
 public double strength,decay;
 public bool Available {get{return capture!=null;}}
 public void Close(){
    if(capture!=null)Marshal.ReleaseComObject(capture);
    capture=null;
    if(client!=null)Marshal.ReleaseComObject(client);
    client=null;deviceId=null;next=previous=0;average=prior=strength=0;
 }
 void Connect(){
    Devices devices=null;Endpoint endpoint=null;IntPtr fmt=IntPtr.Zero;
    try{
        devices=(Devices)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")));
        devices.GetDefaultAudioEndpoint(0,1,out endpoint);
        string id;endpoint.GetId(out id);
        if(Available&&deviceId==id)return;
        Close();
        Guid iid=typeof(AudioClient).GUID;object service;
        endpoint.Activate(ref iid,23,IntPtr.Zero,out service);
        client=(AudioClient)service;
        client.GetMixFormat(out fmt);
        int tag=(ushort)Marshal.ReadInt16(fmt);
        channels=Marshal.ReadInt16(fmt,2);
        int rate=Marshal.ReadInt32(fmt,4);
        stride=Marshal.ReadInt16(fmt,12);
        bytes=Marshal.ReadInt16(fmt,14)/8;
        if(tag==65534)tag=Marshal.ReadInt32(fmt,24);
        floating=tag==3;
        if(!(floating&&bytes==4||tag==1&&bytes>=2&&bytes<=4)||channels<1||stride<bytes*channels||rate<8000)
            throw new NotSupportedException();
        high=new Filter(rate,32,true,0.707);
        low=new Filter(rate,89,false,0.5412);
        roll=new Filter(rate,89,false,1.3066);
        client.Initialize(0,0x20000,1500000,0,fmt,IntPtr.Zero);
        iid=typeof(Capture).GUID;
        client.GetService(ref iid,out service);
        capture=(Capture)service;client.Start();deviceId=id;
    }finally{
        if(fmt!=IntPtr.Zero)Marshal.FreeCoTaskMem(fmt);
        if(endpoint!=null)Marshal.ReleaseComObject(endpoint);
        if(devices!=null)Marshal.ReleaseComObject(devices);
    }
 }
 double Sample(int p){
    if(floating)return BitConverter.ToSingle(buffer,p);
    if(bytes==2)return BitConverter.ToInt16(buffer,p)/32768.0;
    if(bytes==3)return ((buffer[p]<<8)|(buffer[p+1]<<16)|(buffer[p+2]<<24))/2147483648.0;
    return BitConverter.ToInt32(buffer,p)/2147483648.0;
 }
 public void Read(long ms){
    strength=0;
    try{
        if(ms>=next){Connect();next=ms+2500;}
        if(!Available)return;
        double energy=0;int count=0;
        for(int n=0;n<32;n++){
            uint size,frames,flags;IntPtr data;
            capture.GetNextPacketSize(out size);if(size==0)break;
            capture.GetBuffer(out data,out frames,out flags,IntPtr.Zero,IntPtr.Zero);
            try{
                int length=checked((int)frames*stride);
                bool silent=(flags&2)!=0;
                if(!silent){
                    if(buffer.Length<length)buffer=new byte[length];
                    Marshal.Copy(data,buffer,0,length);
                }
                for(int p=0;p<length;p+=stride){
                    double x=silent?0:channels==1?Sample(p):(Sample(p)+Sample(p+bytes))*0.5;
                    double bass=roll.Step(low.Step(high.Step(x)));
                    energy+=bass*bass;count++;
                }
            }finally{capture.ReleaseBuffer(frames);}
        }
        double dt=previous==0?32:Math.Max(1,ms-previous);previous=ms;
        decay=Math.Exp(-dt/115);
        double rms=Math.Sqrt(energy/Math.Max(count,1));
        // Prefer a rising bass transient over a sustained low note.
        strength=Math.Max(0,(rms-0.75*prior-0.25*average)/(0.003+average));
        average+=(rms-average)*(1-Math.Exp(-dt/340));prior=rms;
    }catch(COMException){Close();next=ms+1500;}
    catch(NotSupportedException){Close();next=ms+3000;}
 }
}
