using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using System.Threading;

namespace ATETEST
{
    class osc
    {
        public struct HT_RELAY_CONTROL
        {
            /*public uint ID;
            public uint TimeStamp;
            public byte TimeFlag;
            public byte SendType;
            public byte RemoteFlag;
            public byte ExternFlag;
            public byte DataLen;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] data;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
            public byte[] Reserved;*/
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public bool[] bCHEnable;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public ushort[] nCHVoltDIV;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public ushort[] nCHCoupling;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public bool[] bCHBWLimit;
            public ushort nTrigSource;
            public ushort bTrigFilt;
            public ushort nALT;

        }


        public struct HT_CONTROL_DATA
        {
            public ushort nCHSet;
            public ushort nTimeDIV;
            public ushort nTriggerSource;
            public ushort nHTriggerPos;
            public ushort nVTriggerPos;
            public ushort nTriggerSlope;
            public ulong nBufferLen;//对应于10K，1M，2M.....16M
            public ulong nReadDataLen;//记录本次将要从硬件读取的数据总共长度
            public ulong nAlreadyReadLen;//记录本次已经读取的数据长度，在扫描/滚动模式下有效,在NORMAL模式下无效
            public ushort nALT;
            public ushort nETSOpen;
            public ushort nDriverCode;       //驱动编号
            public ulong nLastAddress;  //    记录扫描模式上次读取的终止地址
            public ushort nFPGAVersion;//FPGA 版本号


        }






        [DllImport("HTHardDll.dll", EntryPoint = "dsoInitHard", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoInitHard(int source);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTADCCHModGain", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTADCCHModGain(int source, int channl);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetSampleRate", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetSampleRate(ushort source, ushort YTmodel, ref HT_RELAY_CONTROL rc, ref HT_CONTROL_DATA cdata);

        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetCHAndTrigger", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetCHAndTrigger(ushort source, ref HT_RELAY_CONTROL rc, ushort timedv);

        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetRamAndTrigerControl", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetRamAndTrigerControl(ushort source, ushort timedv, ushort chset, ushort trgsource, ushort npeak);

        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetAmpCalibrate", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetAmpCalibrate(ushort source, ushort chset, ushort timedv, ushort[] voltdiv, ushort[] chpos);


        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetCHPos", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetCHPos(ushort source, ushort Vdiv, ushort npos, ushort nch, ushort nchmodel);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetVTriggerLevel", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetVTriggerLevel(ushort source, ushort npos, ushort nsenstive);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSetTrigerMode", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSetTrigerMode(ushort source, ushort ntrigmodel, ushort ntrigslope, ushort ntrigcouple);

        [DllImport("HTDisplayDll.dll", EntryPoint = "HTDrawGrid", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static void HTDrawGrid(IntPtr handel, int nLeft, int nTop, int nRight, int nBottom, ushort nHoriGridNum, ushort nVertGridNum, ushort nBright, ushort IsGrid);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTSearchDevice", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTSearchDevice(short[] no);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTStartCollectData", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static int dsoHTStartCollectData(ushort source, ushort nstartcontrol);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTGetState", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static ushort dsoHTGetState(ushort source);
        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTDeviceConnect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static ushort dsoHTDeviceConnect(ushort source);

        [DllImport("HTHardDll.dll", EntryPoint = "dsoHTGetData", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static ushort dsoHTGetData(ushort source, ushort[] p1, ushort[] p2, ushort[] p3, ushort[] p4, ref HT_CONTROL_DATA cdata);

        [DllImport("MeasDll.dll", EntryPoint = "PreMeas", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public extern static ushort PreMeas(out short[] pMaxData, out short[] pMinData, ref short[] pSrcData, ulong size);










    }
}
