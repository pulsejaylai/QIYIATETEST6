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
using System.IO.Ports;
using System.IO;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Threading;
using System.Threading;

namespace ATETEST
{
    /// <summary>
    /// VR_M88.xaml 的交互逻辑
    /// </summary>
    public partial class VR_M88 : Window
    {
        public delegate void TransfloatfDelegate(float valuet);
        public event TransfloatfDelegate TransfloatfEvent;

        public VR_M88()
        {
            InitializeComponent();
           
        }
        Thread thread1;
        private ManualResetEvent manualReset_m8852 = new ManualResetEvent(true);
        private SerialPort m88source;
        public SerialPort M88Source
        {
            set
            {
                m88source = value;
            }
        }
        private float maxvalue_m88;
        public float Maxvalue_M88
        {
            set
            {
                maxvalue_m88 = value;
            }
        }
        private float minvalue_m88;
        public float Minvalue_M88
        {
            set
            {
                minvalue_m88 = value;
            }
        }

        private string[] relaystring_m88;
        public string[] Relaystring_M88
        {
            set
            {
                relaystring_m88 = value;
            }
        }
        private uint delaytime_m88;
        public uint Delaytime_M88
        {
            set
            {
                delaytime_m88 = value;
            }
        }
        private uint testtime_m88;
        public uint Testtime_M88
        {
            set
            {
                testtime_m88 = value;
            }
        }

        private IntPtr[] hDevice2300_3;
        public IntPtr[] HDevice2300_3
        {
            set
            {
                hDevice2300_3 = value;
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
        private int rc;
        public int RC
        {
            set
            {
                rc = value;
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

        private string commstring;
        public string Commstring
        {
            set
            {
                commstring = value;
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










        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
          //  m88source.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(m88source_DataReceived);
            thread1 = new Thread(Thread_Test);
            thread1.IsBackground = true;
            thread1.Start();
        }
        string Iresult="", Iresult2 = "0";
        bool flagloop = true, m88count,readm88=true;
        static Art.PCI2300_PARA_DO ParaDO;
        int loopcount = 0, retcount = 0;
        byte[] sendbuf;
        void Thread_Test()
        {
            // MessageBox.Show("begin");
            byte[] recbuf;
            System.Diagnostics.Stopwatch swm88 = new System.Diagnostics.Stopwatch();
            float max = maxvalue_m88 + maxvalue_m88 * 0.5f, min = minvalue_m88 - minvalue_m88 * 0.5f;
            bool loopflag2 = true;
            loopcount = 0;
            Iresult2 = min.ToString(); 
            // MessageBox.Show(max.ToString()); MessageBox.Show(min.ToString());
            while ((flagloop == true) && (loopcount < rc) && (laststring == "NO"))
            {
              
                for (int ix = 1; ix < relaystring_m88.Length; ix++)
                {
                    if (relaystring_m88[ix].Length > 3)
                    { out_PCI2300_3(relaystring_m88[ix]); Delay(delaytime_m88); }
                }
                Delay(testtime_m88);

                sendbuf = Encoding.UTF8.GetBytes(commstring); Iresult = ""; //readm88 = true;
                m88source.Write(sendbuf, 0, sendbuf.Length); Delay(300);
                recbuf = new byte[100];
                m88source.Read(recbuf, 0, 100);
                byte[] filteredBytes = recbuf.Where(b => (b >= 0x30 && b <= 0x39) || b == 0x2E || b == 0x2D).ToArray();
                Iresult = new UTF8Encoding().GetString(filteredBytes); //Iresult = Iresult.Substring(Iresult.LastIndexOf(" ") + 1);//MessageBox.Show(Iresult);
               
                /* swm88.Start();
                while ((loopflag2 == true) && (swm88.ElapsedMilliseconds <11118000))
                {
                    // MessageBox.Show("loop:"+ Iresult);
                    Iresult = "";xflag = false;xflag2 = false;
                    sendbuf = Encoding.UTF8.GetBytes("MEAS:CURR?\n"); //readm88 = true;
                    m88source.Write(sendbuf, 0, sendbuf.Length);
                   if((xflag==true)&&(xflag2==false))
                            {
                        xflag = false;
                        m88source.Write(sendbuf, 0, sendbuf.Length);
                    }
                    
                        if (Iresult.IndexOf("\n") != -1)
                    {
                        loopflag2 = false;
                    }
               
                }// while ((loopflag2 == true) && (swm88.ElapsedMilliseconds <5000))
                swm88.Stop(); swm88.Reset();*/
                // MessageBox.Show(Iresult);MessageBox.Show(Iresult.Substring(1, Iresult.IndexOf("\n")));
                /* int comi = 0,loopcounti=0; m88count = true;
                while ((loopflag2 == false) && (loopcounti < 5))
                {
                    m88source.Write(sendbuf, 0, sendbuf.Length);
                     while ((comi < 1000) && (m88count == true))
                     {
                         Delay(1); comi++;


                     }
                 //   Delay(1000);
                    //    manualReset_m8852.Reset(); manualReset_m8852.WaitOne();
                    if (Iresult.Length > 4) { loopflag2 = IsFloat(Iresult);  }
                    if (Iresult.Length <= 4) { loopflag2 = false; }
                    readm88 = true; m88source.DiscardOutBuffer(); loopcounti++;
                }//loopflag2





                readm88 = false;*/

                Iresult2 = Iresult;
                
             //   if (Iresult.Length <= 4) { Iresult = min.ToString(); }
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    // BP1.MeasValue = float.Parse(Iresult);
                    //BP1.ChargingProgress = ((float.Parse(Iresult) - min) / (max - min)) * 100;
                    BP1.MeasValue = float.Parse(Iresult2);
                    if (((float.Parse(Iresult2) - min) > 0) && ((float.Parse(Iresult2) - min) <= (max - min)))
                    { BP1.ChargingProgress = ((float.Parse(Iresult2) - min) / (max - min)) * 100; }
                    if ((float.Parse(Iresult2) - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                    if (((float.Parse(Iresult2) - min) > 0) && ((float.Parse(Iresult2) - min) > (max - min)))
                    { BP1.ChargingProgress = 99; }

                }));
                //MessageBox.Show("dd");
                if ((maxvalue_m88 > float.Parse(Iresult2)) && (minvalue_m88 < float.Parse(Iresult2))) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;

                Thread.Sleep(1);

            }//while

            while ((flagloop == true) && (loopcount < rc) && (laststring == "OK"))
            {
              //  MessageBox.Show((relaystring_m88.Length - 2).ToString());
                for (int ix = 1; ix < relaystring_m88.Length-2; ix++)
                {
                    if (relaystring_m88[ix].Length > 3)
                    { out_PCI2300_3(relaystring_m88[ix]); Delay(delaytime_m88); }
                }
                sendbuf = Encoding.UTF8.GetBytes("MEAS:CURR?\n");
                readm88 = true;
                int comi = 0, loopcounti = 0; m88count = true;
                while ((loopflag2 == false) && (loopcounti < 5))
                {
                    m88source.Write(sendbuf, 0, sendbuf.Length);
                    while ((comi < 1000) && (m88count == true))
                    {
                        Delay(1); comi++;


                    }
                    //   Delay(1000);
                    //    manualReset_m8852.Reset(); manualReset_m8852.WaitOne();
                    if (Iresult.Length > 4) { loopflag2 = IsFloat(Iresult); }
                    if (Iresult.Length <= 4) { loopflag2 = false; }
                    readm88 = true; m88source.DiscardOutBuffer(); loopcounti++;
                }//loopflag2





                readm88 = false;
                //  if (Iresult.Length > 4)
                // MessageBox.Show(Iresult);
                if (Iresult.Length > 4) { Iresult2 = Iresult.Substring(1, Iresult.IndexOf("\n")); }
                if (Iresult.Length <= 4) { Iresult2 = "0"; }
                    //  MessageBox.Show((float.Parse(Iresult)).ToString());
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    // BP1.MeasValue = float.Parse(Iresult);
                    //BP1.ChargingProgress = ((float.Parse(Iresult) - min) / (max - min)) * 100;
                    BP1.MeasValue = float.Parse(Iresult);
                    if (((float.Parse(Iresult) - min) > 0) && ((float.Parse(Iresult) - min) <= (max - min)))
                    { BP1.ChargingProgress = ((float.Parse(Iresult) - min) / (max - min)) * 100; }
                    if ((float.Parse(Iresult) - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                    if (((float.Parse(Iresult) - min) > 0) && ((float.Parse(Iresult) - min) > (max - min)))
                    { BP1.ChargingProgress = 99; }

                }));
                //MessageBox.Show("dd");
                if ((maxvalue_m88 > float.Parse(Iresult)) && (minvalue_m88 < float.Parse(Iresult))) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;

                Thread.Sleep(1);

            }//while

            if (laststring == "OK") {MessageBox.Show(relaystring_m88[relaystring_m88.Length - 2]); out_PCI2300_3(relaystring_m88[relaystring_m88.Length - 2]); }



            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                
               MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                btn1.RaiseEvent(args);
            }));



        }//thread





        bool xflag,xflag2;

        private void m88source_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            /*  if (readm88 == true)
              {
                  int i = 0;
                  Byte[] receivedData = new Byte[m88source.BytesToRead];
                  m88source.Read(receivedData, 0, receivedData.Length);
                  // resultbuff = sp_M88[0].ReadLine();
                  //  string[] seq, seq1;

                  Iresult = new UTF8Encoding().GetString(receivedData);
                  //  MessageBox.Show(Iresult);
                  readm88 = false;
                  m88count = false;
                  //  manualReset_m8852.Set();
              }*/
           
            Byte[] receivedData = new Byte[m88source.BytesToRead];
            xflag = true;
            if (m88source.BytesToRead > 1)
            {
                xflag2 = true;
                m88source.Read(receivedData, 0, receivedData.Length);

                MessageBox.Show("Recive Length:" + receivedData.Length.ToString());
                string xbuf2 = BitConverter.ToString(receivedData, 0);
                MessageBox.Show("Recive Byte:" + xbuf2);
                string xbuf = new UTF8Encoding().GetString(receivedData);
                // Iresult= Iresult+ new UTF8Encoding().GetString(receivedData);
                MessageBox.Show("Recive :" + xbuf);
                Iresult = xbuf;
                MessageBox.Show("Recive2 :" + Iresult);
            }
        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            TransfloatfEvent(float.Parse(Iresult2));
            this.Close();
        }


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



        private void out_PCI2300_3(string s)
        {
            /*    string binaryText, dostr;
                binaryText = Convert.ToString(Convert.ToInt32(s, 16), 2).PadLeft(16, '0');
                // for(int ix=0;ix<16;ix++)
                // { dostr = "DO" + (15 - ix).ToString();DOmark[dostr] = Convert.ToByte(binaryText.Substring(ix, 1), 16); }
                ParaDO.DO0 = Convert.ToByte(binaryText.Substring(15, 1), 16); ParaDO.DO1 = Convert.ToByte(binaryText.Substring(14, 1), 16);
                ParaDO.DO2 = Convert.ToByte(binaryText.Substring(13, 1), 16); ParaDO.DO3 = Convert.ToByte(binaryText.Substring(12, 1), 16);
                ParaDO.DO4 = Convert.ToByte(binaryText.Substring(11, 1), 16); ParaDO.DO5 = Convert.ToByte(binaryText.Substring(10, 1), 16);
                ParaDO.DO6 = Convert.ToByte(binaryText.Substring(9, 1), 16); ParaDO.DO7 = Convert.ToByte(binaryText.Substring(8, 1), 16);
                ParaDO.DO8 = Convert.ToByte(binaryText.Substring(7, 1), 16); ParaDO.DO9 = Convert.ToByte(binaryText.Substring(6, 1), 16);
                ParaDO.DO10 = Convert.ToByte(binaryText.Substring(5, 1), 16); ParaDO.DO11 = Convert.ToByte(binaryText.Substring(4, 1), 16);
                ParaDO.DO12 = Convert.ToByte(binaryText.Substring(3, 1), 16); ParaDO.DO13 = Convert.ToByte(binaryText.Substring(2, 1), 16);
                ParaDO.DO14 = Convert.ToByte(binaryText.Substring(1, 1), 16); ParaDO.DO15 = Convert.ToByte(binaryText.Substring(0, 1), 16);
                Art.PCI2300_SetDeviceDO(hDevice2300_3, ref ParaDO);
                //  ParaDO.DO15 = Convert.ToByte(binaryText.Substring(0,1),16); ParaDO.DO14 = Convert.ToByte(binaryText.Substring(1, 1), 16);
                // MessageBox.Show(ParaDO.DO15.ToString()); MessageBox.Show(ParaDO.DO14.ToString());
                //  Art.PCI2300_GetDeviceDI(hDevice2300, ref ParaDI);*/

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
                    Art.PCI2300_SetDeviceDO(hDevice2300_3[h - 1 - ix], ref ParaDO);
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
                         s2 = revresehex(s2);s2 = s2.Substring(2,2);
                        // MessageBox.Show("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString());
                        // MessageBox.Show(s2);
                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2,16));

                    }



                }//ix


            }//6009true



        }
        bool IsFloat(string str)
        {
            string regextext = @"^\d+\.\d+$";
            Regex regex = new Regex(regextext, RegexOptions.None);
            return regex.IsMatch(str);
        }






    }
}
