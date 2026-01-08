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
using System.Globalization;

namespace ATETEST
{
    /// <summary>
    /// VR_34970.xaml 的交互逻辑
    /// </summary>
    public partial class VR_34401 : Window
    {

        public delegate void TransfloatfDelegate(float valuet);
        public event TransfloatfDelegate TransfloatfEvent;

        public VR_34401()
        {
            InitializeComponent();
        }
        private int hpsource;
        public int HPSource
        {
            set
            {
                hpsource = value;
            }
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

        private string gpibstring;
        public string Gpibstring
        {
            set
            {
                gpibstring = value;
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
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            /*MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
            args.RoutedEvent = Button.ClickEvent;
            button1.RaiseEvent(args);*/
          
            thread1 = new Thread(Thread_Test);
            thread1.IsBackground = true;
            thread1.Start();
        }
        bool flagloop = true;
        static Art.PCI2300_PARA_DO ParaDO;
        int loopcount = 0,retcount=0;
       
        string results="";
        
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //  MessageBox.Show("VR");
          /*  int decp = 0;
            string rm = (minvalue - System.Math.Abs(minvalue) * 0.5f).ToString();
            int deci = rm.IndexOf('.');
            if (deci == -1) { decp = 0; }
            if (deci != -1)
            { decp = rm.Length - deci - 1; }
            string rx = ConvertScientificToDecimal(results,decp);
            TransfloatfEvent(float.Parse(rx));*/
            TransfloatfEvent(float.Parse(results));
            this.Close();
        }
          void Thread_Test()
        {
            float max = maxvalue + System.Math.Abs( maxvalue) * 0.5f,min= minvalue -System.Math.Abs( minvalue) * 0.5f;
            loopcount = 0;
            byte[] buff = new byte[256];
            while ((flagloop==true)&&(loopcount<rc)&&(laststring=="NO"))
            {
               // MessageBox.Show((relaystring.Length).ToString());
                for (int ix=1;ix< relaystring.Length;ix++)
                {
                    if (relaystring[ix].Length > 3)
                    { out_PCI2300_2(relaystring[ix]); Delay(delaytime);  }
                    }
                Vi2.viWrite(hpsource, Encoding.UTF8.GetBytes(gpibstring), gpibstring.Length, out retcount);
                try
                { Vi2.viRead(hpsource, buff, 256, out retcount); }
                catch
                { results = min.ToString(); }
               
                if(retcount == 0) { results = min.ToString(); }
                if (retcount > 0) 
                { 
                    byte[] buffxx = new byte[retcount]; 
                   for(int xxx = 0; xxx < retcount; xxx++) { buffxx[xxx] = buff[xxx]; }
                    results = new UTF8Encoding().GetString(buffxx); //results = results.Replace("\r","").Replace("\n",""); 
                    StringBuilder sb = new StringBuilder();
                    foreach (char c in results)
                    {
                        if ((c != '\r')&&(c != '\n')&&(c != '*')) // 只保留不是 'o' 的字符
                        {
                            sb.Append(c);
                        }
                       
                   
                    }
                    results = sb.ToString();
                }
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = float.Parse(results);
                    if ((float.Parse(results) - min) > 0)
                    {
                        if ((float.Parse(results) - min) / (max - min) < 1)
                        { BP1.ChargingProgress = ((float.Parse(results) - min) / (max - min)) * 100; }
                        if ((float.Parse(results) - min) / (max - min) >=1)
                        { BP1.ChargingProgress = 99;  }
                    }
                    if ((float.Parse(results) - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                }));
                if ((maxvalue > float.Parse(results)) && (minvalue < float.Parse(results))) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;




                Thread.Sleep(1);

            }//while
            while ((flagloop == true) && (loopcount < rc) && (laststring == "OK"))
            {
               // MessageBox.Show((relaystring.Length - 1).ToString());
                for (int ix = 1; ix < relaystring.Length-2; ix++)
                {
                   // MessageBox.Show(relaystring[ix]);
                    if (relaystring[ix].Length > 3)
                    { out_PCI2300_2(relaystring[ix]); Delay(delaytime); }
                }
                Vi2.viWrite(hpsource, Encoding.UTF8.GetBytes(gpibstring), gpibstring.Length, out retcount);
                Vi2.viRead(hpsource, buff, 256, out retcount);
                if (retcount == 0) { results = min.ToString(); }
                if (retcount > 0) { results = new UTF8Encoding().GetString(buff); results = results.Substring(0, results.IndexOf("\n")); }
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = float.Parse(results);
                 //   MessageBox.Show("33");
                    if (((float.Parse(results) - min) > 0)&&((float.Parse(results) - min) <= (max - min)))
                    { BP1.ChargingProgress = ((float.Parse(results) - min) / (max - min)) * 100; }
                    if ((float.Parse(results) - min) <= 0)                   
                    { BP1.ChargingProgress = 0; }
                    if (((float.Parse(results) - min) > 0) && ((float.Parse(results) - min) > (max - min)))
                    { BP1.ChargingProgress = 99; }
                 //   MessageBox.Show("44");

                }));
                if ((maxvalue > float.Parse(results)) && (minvalue < float.Parse(results))) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;




                Thread.Sleep(1);

            }//while
if(laststring == "OK") { out_PCI2300_2(relaystring[relaystring.Length - 2]); }



            // this.Close();
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
            args.RoutedEvent = Button.ClickEvent;
            button1.RaiseEvent(args);
            }));
        }//threadtest


        /* float max = 200, min = 0;
         private void mySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
         {
             BP1.MeasValue = (float)mySlider.Value;
             BP1.ChargingProgress = (((float)(mySlider.Value) - min) / (max - min)) * 100;
             //((float)(mySlider.Value)/(_maxvalue-_minvalue))*100
             //BP_Big.ChargingProgress = mySlider.Value;
         }*/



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


        private void out_PCI2300_2(string s)
        {
            // string binaryText, dostr;
            /* string binaryText, dostr, s1, s2, binaryText2;
             int h;
             h = s.Length / 4;
             for (int ix = 0; ix < h; ix++)
             {
                 s1 = s.Substring(4 * ix, 4);
               //  MessageBox.Show(s1);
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
             }*/

            string binaryText, dostr, s1, s2, binaryText2;
            int h, h2;
            if (usb6009== false)//6009flase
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
                         s2 = revresehex(s2);s2 = s2.Substring(2,2);
                        // MessageBox.Show("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString());
                        // MessageBox.Show(s2);
                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2,16));

                    }



                }//ix


            }//6009true

            /* binaryText = Convert.ToString(Convert.ToInt32(s, 16), 2).PadLeft(16, '0');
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
            Art.PCI2300_SetDeviceDO(hDevice2300_2, ref ParaDO);*/


            //  ParaDO.DO15 = Convert.ToByte(binaryText.Substring(0,1),16); ParaDO.DO14 = Convert.ToByte(binaryText.Substring(1, 1), 16);
            // MessageBox.Show(ParaDO.DO15.ToString()); MessageBox.Show(ParaDO.DO14.ToString());
            //  Art.PCI2300_GetDeviceDI(hDevice2300, ref ParaDI);

        }

        string ConvertScientificToDecimal(string scientificNumber, int xx)
        {
            try
            {
                // 解析科学计数法字符串为decimal类型
                decimal number = decimal.Parse(scientificNumber, NumberStyles.Float, CultureInfo.InvariantCulture);

                // 转换为十进制字符串，避免科学计数法
                // return number.ToString(CultureInfo.InvariantCulture);
                string b = "";// = "f"+xx.ToString();
                if (xx < 4) { b = "f4"; }
                if (xx >= 4) { b = "f" + xx.ToString(); }
                return number.ToString(b);
            }
            catch (FormatException)
            {
                //  throw new ArgumentException("输入的字符串格式无效。");
                return "0";
            }
            catch (OverflowException)
            {
                //  throw new ArgumentException("数值超出decimal类型的范围。");
                return "9999999999999999999999999999";
            }
        }







    }
}
