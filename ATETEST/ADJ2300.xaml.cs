using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Threading;
using System.Threading;

namespace ATETEST
{
    /// <summary>
    /// ADJ2300.xaml 的交互逻辑
    /// </summary>
    public partial class ADJ2300 : Window
    {
        public delegate void TransfloatfDelegate(float valuet);
        public event TransfloatfDelegate TransfloatfEvent;

        public ADJ2300()
        {
            InitializeComponent();
        }
        private float maxvalue;
        public float Maxvalue
        {
            set
            {
                maxvalue = value;
            }
        }
        private float minvalue;
        public float Minvalue
        {
            set
            {
                minvalue = value;
            }
        }

        private string[] relaystring;
        public string[] Relaystring
        {
            set
            {
                relaystring = value;
            }
        }
        private uint delaytime;
        public uint Delaytime
        {
            set
            {
                delaytime = value;
            }
        }

        private string laststring;
        public string Laststring
        {
            set
            {
                laststring = value;
            }
        }


        private IntPtr[] hDevice2300_2;
        public IntPtr[] HDevice2300_2
        {
            set
            {
                hDevice2300_2 = value;
            }
        }
        private int rc;
        public int RC
        {
            set
            {
                rc = value;
            }
        }

        private int measchannl;
        public int Measchannl
        {
            set
            {
                measchannl = value;
            }
        }

        private bool usb6009;
        public bool USB6009
        {
            set
            {
                usb6009 = value;
            }
        }


        [DllImport("kernel32.dll")]
        public static extern uint GetTickCount();
        public static class DispatcherHelper
        {
            [SecurityPermissionAttribute(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
            public static void DoEvents()
            {
                DispatcherFrame frame = new DispatcherFrame();
                Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(ExitFrames), frame);
                try { Dispatcher.PushFrame(frame); }
                catch (InvalidOperationException) { }
            }
            private static object ExitFrames(object frame)
            {
                ((DispatcherFrame)frame).Continue = false;
                return null;
            }
        }
        public static void Delay(uint ms)
        {
            uint start = GetTickCount();
            while (GetTickCount() - start < ms)
            {
                DispatcherHelper.DoEvents();
            }
        }

        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "StopTask", CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 StopTask(IntPtr taskhandel);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ClearTask", CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ClearTask(IntPtr taskhandel);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "StartTask", CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 StartTask(IntPtr taskhandel);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ConfigSampleClk", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ConfigSampleClk(IntPtr taskhandel, double rate, Int32 activeEdge, Int32 sampleMode, UInt64 sampsPerChanToAcquire);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ConfigDIChann", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ConfigDIChann(IntPtr taskhandel, [MarshalAs(UnmanagedType.LPStr)] string param1, [MarshalAs(UnmanagedType.LPStr)] string param2);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ReadChan", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern int readchan(IntPtr taskhandel, Int32 numSampsPerChan, float timeout, out Int32 sampsPerChanRead, out Int32 numBytesPerSamp);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ReadChan2", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr readchan2(IntPtr taskhandel, Int32 numSampsPerChan, float timeout, out Int32 sampsPerChanRead, out Int32 numBytesPerSamp);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "CreatTask", CallingConvention = CallingConvention.Cdecl)]
        public static extern UInt32 CreatTask();
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "GetErrInfo", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr GetErr(Int32 code);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ReadDCVol", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 GetDCVol(IntPtr taskhandel, Int32 numSampsPerChan, double timeout, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] double[] readArray, out Int32 sampsPerChanRead);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "Writeport", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 Writeport(IntPtr taskhandel, Int32 numSampsPerChan, UInt32 autostart, double timeout, UInt32 data, out Int32 sampsPerChanWrite);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ConfigChann", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ConfigChann(IntPtr taskhandel, [MarshalAs(UnmanagedType.LPStr)] string param1, [MarshalAs(UnmanagedType.LPStr)] string param2, Int32 terminalConfig, double minVal, double maxVal, Int32 units);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ConfigDOChann", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ConfigDOChann(IntPtr taskhandel, [MarshalAs(UnmanagedType.LPStr)] string param1, [MarshalAs(UnmanagedType.LPStr)] string param2);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "ConfigDO2Chann", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 ConfigDO2Chann(IntPtr taskhandel, [MarshalAs(UnmanagedType.LPStr)] string param1, [MarshalAs(UnmanagedType.LPStr)] string param2);
        [DllImport(@"D:\nidaqdll.dll", EntryPoint = "Writeline", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern Int32 Writeline(IntPtr taskhandel, Int32 numSampsPerChan, UInt32 autostart, double timeout, byte[] data, out Int32 sampsPerChanWrite);


        public delegate int Readdaqin(int Eindex, int Port, int Chan);
        Readdaqin readdaqinput = (Eindex, Port, Chan) =>
        {
            int x = 2;
            Int32 errcode, readnum, BytesPerSampnum;
            IntPtr intPtr, pA;
            UInt32 handel;
            string parm1;
            byte[] data;
            handel = CreatTask();
            pA = new IntPtr(handel);
            parm1 = "Dev" + Eindex.ToString() + "/port" + Port.ToString() + "/line" + Chan.ToString() + ":" + Chan.ToString();
            errcode = ConfigDIChann(pA, parm1, "");
            StartTask(pA);
            x = readchan(pA, 1, 10, out readnum, out BytesPerSampnum);
            StopTask(pA);
            ClearTask(pA);

            return x;
        };
        public delegate string Outline(string Chan, int Data);
        Outline outline = (Chan, Data) =>
        {
            string message = "";
            UInt32 handel;
            IntPtr pA, intPtr;
            Int32 errcode;
            Int32 writenum;
            byte[] data;
            int i;
            data = new byte[1];
            for (i = 0; i < 1; i++)
            { data[i] = 1; }
            data[0] = Convert.ToByte(Data);
            handel = CreatTask();
            pA = new IntPtr(handel);
            errcode = ConfigDO2Chann(pA, Chan, "");
            StartTask(pA);
            errcode = Writeline(pA, 1, 1, 5.0, data, out writenum);
            if (errcode != 0)
            {
                intPtr = GetErr(errcode);
                message = Marshal.PtrToStringAnsi(intPtr);
                //Marshal.FreeHGlobal(intPtr);
            }
            errcode = StopTask(pA);
            errcode = ClearTask(pA);

            return message;

        };


        public delegate string Outport(string Chan, UInt32 Data);
        Outport outport = (Chan, Data) =>
        {
            string message = "";
            UInt32 handel;
            IntPtr pA, intPtr;
            Int32 errcode;
            Int32 writenum;
            handel = CreatTask();
            pA = new IntPtr(handel);
            errcode = ConfigDOChann(pA, Chan, "");
            errcode = StartTask(pA);
            errcode = Writeport(pA, 1, 1, 5.0, Data, out writenum);
            if (errcode != 0)
            {
                intPtr = GetErr(errcode);
                message = Marshal.PtrToStringAnsi(intPtr);
                // Marshal.FreeHGlobal(intPtr);
            }
            errcode = StopTask(pA);
            errcode = ClearTask(pA);
            return message;
        };

        public delegate double MeasVol(string Chan);
        MeasVol measvol = (Chan) =>
        {
            double result = -1000.0, zong = 0.0;
            int i;
            Int32 errcode, readnum;
            IntPtr intPtr, pA;
            UInt32 handel;
            double[] data;
            data = new double[1000];
            handel = CreatTask();
            pA = new IntPtr(handel);
            ConfigChann(pA, Chan, "", 10083, -10.0, 10.0, 10348); ConfigSampleClk(pA, 10000.0, 10280, 10178, 1000); StartTask(pA);
            errcode = GetDCVol(pA, 1000, 10, data, out readnum);
            if (errcode == 0)
            {
                for (i = 0; i < 1000; i++) { zong = zong + data[i]; }
                result = zong / 1000;
            }
            StopTask(pA);
            ClearTask(pA);


            return result;
        };










        Thread thread1;
        static Art.PCI2300_PARA_DI ParaDI;   // 对应开关量输入的各通道
        static Art.PCI2300_PARA_DO ParaDO;   // 对应开关量输出的各通道
        static Art.PCI2300_PARA_AD Para;
        bool flagloop = true;

        int loopcount = 0, retcount = 0;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            thread1 = new Thread(Thread_Test);
            thread1.IsBackground = true;
            thread1.Start();


        }

        string results_2 = "";
        void Thread_Test()
        {
            UInt16[] ADBuffer = new UInt16[8192];
            float PerLsbVolt = (float)10000.0 / 4096;
            UInt16 BufV = 0;
            float actv=-1;
            double actv2 = 0;
            float max = maxvalue + maxvalue * 0.5f, min = minvalue - minvalue * 0.5f;
            loopcount = 0;
            byte[] buff = new byte[256];

            while ((flagloop == true) && (loopcount < rc) && (laststring == "NO"))
            {
                // MessageBox.Show((relaystring.Length).ToString());
                for (int ix = 1; ix < relaystring.Length; ix++)
                {
                    if (relaystring[ix].Length > 3)
                    { out_PCI2300_2(relaystring[ix]);/*MessageBox.Show(relaystring[ix]);*/ Delay(delaytime); }
                }
              //  MessageBox.Show((measchannl / 16).ToString()); MessageBox.Show((measchannl%16).ToString());

                BufV = Art.PCI2300_ReadDevOneAD(hDevice2300_2[measchannl/16], measchannl%16);
                actv = (float)((BufV & 0xfff)) * PerLsbVolt;
                actv = actv / 1000;

                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = actv;
                    if ((actv - min) > 0)
                    {
                        if ((actv - min) / (max - min) < 1)
                        { BP1.ChargingProgress = ((actv - min) / (max - min)) * 100; }
                        if ((actv - min) / (max - min) >= 1)
                        { BP1.ChargingProgress = 99; }
                    }
                    if ((actv- min) <= 0)
                    { BP1.ChargingProgress = 0; }
                }));
                if ((maxvalue >= actv) && (minvalue <= actv)) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;




                Thread.Sleep(1);

            }//while

            while ((flagloop == true) && (loopcount < rc) && (laststring == "OK"))
            {
                // MessageBox.Show((relaystring.Length).ToString());
                for (int ix = 1; ix < relaystring.Length-2; ix++)
                {
                    if (relaystring[ix].Length > 3)
                    { out_PCI2300_2(relaystring[ix]); Delay(delaytime); }
                }
                /*  Vi2.viWrite(hpsource, Encoding.UTF8.GetBytes(gpibstring), gpibstring.Length, out retcount);
                  try
                  { Vi2.viRead(hpsource, buff, 256, out retcount); }
                  catch
                  { results = min.ToString(); }*/

                //   if (retcount == 0) { results = min.ToString(); }
                //    if (retcount > 0) { results = new UTF8Encoding().GetString(buff); results = results.Substring(0, results.IndexOf("\n")); }
                BufV = Art.PCI2300_ReadDevOneAD(hDevice2300_2[measchannl/16], measchannl%16);
                actv = (float)((BufV & 0xfff)) * PerLsbVolt;
                actv = actv / 1000;

                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = actv;
                    if ((actv - min) > 0)
                    {
                        if ((actv - min) / (max - min) < 1)
                        { BP1.ChargingProgress = ((actv - min) / (max - min)) * 100; }
                        if ((actv - min) / (max - min) >= 1)
                        { BP1.ChargingProgress = 99; }
                    }
                    if ((actv - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                }));
                if ((maxvalue >= actv) && (minvalue <= actv)) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;




                Thread.Sleep(1);

            }//while

            if (laststring == "OK") { out_PCI2300_2(relaystring[relaystring.Length - 2]); }
            results_2 = actv.ToString();
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                button1.RaiseEvent(args);
            }));
        }//thread

        private string revresehex(string s)
        {
            string result = string.Empty;
            int d;

            d = Convert.ToInt16(s, 16);
            d = ~d;

            result = d.ToString("x");
            result = result.Substring(4, 4);
            return result;
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            TransfloatfEvent(float.Parse(results_2));
            this.Close();
        }

        private void out_PCI2300_2(string s)
        {
           

            string binaryText, dostr, s1, s2, binaryText2;
            int h, h2;
            if (usb6009 == false)//6009flase
            {
                h = s.Length / 4;
                for (int ix = 0; ix < h; ix++)
                {
                    s1 = s.Substring(4 * ix, 4);
                    //   MessageBox.Show(s1);
                    binaryText = Convert.ToString(Convert.ToInt32(s1, 16), 2).PadLeft(16, '0');
                    ParaDO.DO0 = Convert.ToByte(binaryText.Substring(15, 1), 16); ParaDO.DO1 = Convert.ToByte(binaryText.Substring(14, 1), 16);
                    ParaDO.DO2 = Convert.ToByte(binaryText.Substring(13, 1), 16); ParaDO.DO3 = Convert.ToByte(binaryText.Substring(12, 1), 16);
                    ParaDO.DO4 = Convert.ToByte(binaryText.Substring(11, 1), 16); ParaDO.DO5 = Convert.ToByte(binaryText.Substring(10, 1), 16);
                    ParaDO.DO6 = Convert.ToByte(binaryText.Substring(9, 1), 16); ParaDO.DO7 = Convert.ToByte(binaryText.Substring(8, 1), 16);
                    ParaDO.DO8 = Convert.ToByte(binaryText.Substring(7, 1), 16); ParaDO.DO9 = Convert.ToByte(binaryText.Substring(6, 1), 16);
                    ParaDO.DO10 = Convert.ToByte(binaryText.Substring(5, 1), 16); ParaDO.DO11 = Convert.ToByte(binaryText.Substring(4, 1), 16);
                    ParaDO.DO12 = Convert.ToByte(binaryText.Substring(3, 1), 16); ParaDO.DO13 = Convert.ToByte(binaryText.Substring(2, 1), 16);
                    ParaDO.DO14 = Convert.ToByte(binaryText.Substring(1, 1), 16); ParaDO.DO15 = Convert.ToByte(binaryText.Substring(0, 1), 16);
                    Art.PCI2300_SetDeviceDO(hDevice2300_2[h - 1 - ix], ref ParaDO);
                }

            } //6009false
            if (usb6009 == true)//6009true
            {
                // s = revresehex(s);MessageBox.Show(s);
                h = s.Length / 4;
                for (int ix = 0; ix < h; ix++)
                {
                    s1 = s.Substring(4 * ix, 4);
                    h2 = s1.Length / 2;
                    for (int ix2 = 0; ix2 < h2; ix2++)
                    {
                        s2 = s1.Substring(2 * ix2, 2);
                        s2 = revresehex(s2); s2 = s2.Substring(2, 2);
                        // MessageBox.Show("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString());
                        // MessageBox.Show(s2);
                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2, 16));

                    }



                }//ix


            }//6009true

          

        }




    }
}
