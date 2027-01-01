using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Track only keys currently held to suppress Windows auto-repeat.
sealed class Typing : NativeWindow, IDisposable {
    [StructLayout(LayoutKind.Sequential)]
    struct Device {
        public ushort page,usage;
        public uint flags;
        public IntPtr target;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Packet {
        public uint type,size;
        public IntPtr device,param;
        public ushort scan,flags,reserved,key;
        public uint message,extra;
    }
    [DllImport("user32.dll")]
    static extern bool RegisterRawInputDevices(ref Device device,uint count,uint size);
    [DllImport("user32.dll")]
    static extern uint GetRawInputData(IntPtr handle,uint command,out Packet data,ref uint size,uint headerSize);
    readonly HashSet<int> down=new HashSet<int>();
    readonly Action onTap;
    bool active;
    public Typing(Action tap){
        onTap=tap;
        CreateHandle(new CreateParams{Parent=new IntPtr(-3)});
    }
    public bool Enable(bool enabled){
        if(active==enabled)return true;
        var d=new Device{page=1,usage=6,flags=enabled?0x100u:1u,target=enabled?Handle:IntPtr.Zero};
        down.Clear();
        if(!RegisterRawInputDevices(ref d,1,(uint)Marshal.SizeOf(typeof(Device))))return false;
        active=enabled;
        return true;
    }
    protected override void WndProc(ref Message m){
        if(active && m.Msg==0xFF){
            Packet p;
            uint size=(uint)Marshal.SizeOf(typeof(Packet));
            uint read=GetRawInputData(m.LParam,0x10000003,out p,ref size,(uint)(8+2*IntPtr.Size));
            if(read==Marshal.SizeOf(typeof(Packet)) && p.type==1 && p.key!=255){
                int id=(p.scan==0?65536+p.key:p.scan)|((p.flags&6)<<20);
                if((p.flags&1)!=0)down.Remove(id);
                else if(down.Add(id))onTap();
            }
        }
        base.WndProc(ref m);
    }
    public void Dispose(){Enable(false);DestroyHandle();}
}
