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
using System.IO.Ports;
using System.Text.RegularExpressions;
using System.Diagnostics;
namespace ATETEST
{
    /// <summary>
    /// VR_Lux.xaml 的交互逻辑
    /// </summary>

    

    public partial class VR_Lux : Window
    {

        public delegate void TransintDelegate(float valuet);
        public event TransintDelegate TransintEvent;


        private int relayflag;
        public VR_Lux()
        {
            InitializeComponent();
        }
        private SerialPort luxsource;
       
        private string luxsourcestring;
        public string LuxSource
        {
            set
            {
                luxsourcestring = value;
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
        private string[] dtstring;
        public string[] DTstring
        {
            set
            {
                dtstring = value;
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

        Int32 luxresult;
        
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

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            luxsource.Close();
            TransintEvent((float)luxresult);
            this.Close();
        }
        bool flagloop = true;
        static Art.PCI2300_PARA_DO ParaDO;
        int loopcount = 0, retcount = 0;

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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            luxsource = new SerialPort(luxsourcestring);
            luxsource.BaudRate = 9600;
            luxsource.DataBits = 8;
            luxsource.Parity = Parity.None;
            luxsource.StopBits = StopBits.One;
            luxsource.Handshake = Handshake.None;
            luxsource.ReceivedBytesThreshold = 1;
            luxsource.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(modulport_DataReceived);
            luxsource.Open();
            /*  string binaryText, dostr, s1, s2, binaryText2;
              int h, h2;
              if (usb6009 == false)//6009flase
              {
                  h = relaystring[0].Length / 4;
                  for (int ix = 0; ix < h; ix++)
                  {
                      s1 = relaystring[0].Substring(4 * ix, 4);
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

                  }

              } //6009false*/
            out_PCI2300_2(relaystring[0]);
           // MessageBox.Show(dtstring[0]); MessageBox.Show(dtstring[1]);
            thread1 = new Thread(Thread_Test);
            thread1.IsBackground = true;
            thread1.Start();


        }
        public static byte[] CRC16B(byte[] data)
        {
            //crc计算赋初始值
            int crc = 0xffff;
            for (int i = 0; i < data.Length; i++)
            {
                crc = crc ^ data[i];
                for (int j = 0; j < 8; j++)
                {
                    int temp;
                    temp = crc & 1;
                    crc = crc >> 1;
                    crc = crc & 0x7fff;
                    if (temp == 1)
                    {
                        crc = crc ^ 0xa001;
                    }
                    crc = crc & 0xffff;
                }
            }
            //CRC寄存器的高低位进行互换
            byte[] crc16 = new byte[2];
            //CRC寄存器的高8位变成低8位，
            crc16[1] = (byte)((crc >> 8) & 0xff);
            //CRC寄存器的低8位变成高8位
            crc16[0] = (byte)(crc & 0xff);
            return crc16;
        }


        public static byte[] CRC16S(string data)
        {
            //分隔符是空格还是逗号进行分类，并去除输入字符串中的多余空格
            IEnumerable<string> datac = data.Contains(",") ? data.Replace(" ", "").Replace("0x", "").Replace("0X", "").Trim().Split(',') : data.Replace("0x", "").Replace("0X", "").Split(' ').ToList().Where(u => u != "");
            List<byte> bytedata = new List<byte>();
            foreach (string str in datac)
            {
                bytedata.Add(byte.Parse(str, System.Globalization.NumberStyles.HexNumber));
            }
            byte[] crcbuf = bytedata.ToArray();
            //crc计算赋初始值
            int crc = 0xffff;
            for (int i = 0; i < crcbuf.Length; i++)
            {
                crc = crc ^ crcbuf[i];
                for (int j = 0; j < 8; j++)
                {
                    int temp;
                    temp = crc & 1;
                    crc = crc >> 1;
                    crc = crc & 0x7fff;
                    if (temp == 1)
                    {
                        crc = crc ^ 0xa001;
                    }
                    crc = crc & 0xffff;
                }
            }
            //CRC寄存器的高低位进行互换
            byte[] crc16 = new byte[2];
            //CRC寄存器的高8位变成低8位
            crc16[1] = (byte)((crc >> 8) & 0xff);
            //CRC寄存器的低8位变成高8位
            crc16[0] = (byte)(crc & 0xff);

            return crc16;
        }




        string recivebuf;
        int databuflength;
        private void modulport_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Byte[] receivedData = new Byte[luxsource.BytesToRead];

            luxsource.Read(receivedData, 0, receivedData.Length);
         
            for (int i = 0; i < receivedData.Length; i++)
            {
                recivebuf = recivebuf + " " + receivedData[i].ToString("X2");
               
            }
            databuflength = databuflength + receivedData.Length;


        }
        void Thread_Test()
        {
            float max = maxvalue + maxvalue * 0.5f, min = minvalue - minvalue * 0.5f;
            loopcount = 0;
            int relayflag2,h;
            string binaryText,s1;
            // string luxsenddata="0A 04 00 00 00 02";
          
            // MessageBox.Show(gpibstring);
            while ((flagloop == true) && (loopcount < rc) && (laststring == "NO"))
            {
                for (int ix = 1; ix < relaystring.Length; ix++)
                {
                    if (relaystring[ix].Length > 3)
                    {
                        { outpoint_PCI2300_2(relaystring[ix]);/* Delay(Convert.ToUInt32(float.Parse(dtstring[0]) * 1000));*/ }


                    }//if (relaystring[ix].Length > 3)
                }//ix < relaystring.Length; ix++


                //  MessageBox.Show(gpibstring);
                Delay(Convert.ToUInt32(float.Parse(dtstring[1]) * 1000));
                luxresult = getluxdata(luxsource,ref gpibstring);
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = (float)luxresult;
                    if (((luxresult - min) > 0)&&(luxresult!=-1))
                    {
                        if ((luxresult - min) / (max - min) < 1)
                        { BP1.ChargingProgress = ((luxresult - min) / (max - min)) * 100; }
                        if ((luxresult - min) / (max - min) >= 1)
                        { BP1.ChargingProgress = 99; }
                    }
                    if ((luxresult - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                }));
                if ((maxvalue > luxresult) && (minvalue < luxresult)) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;

                Thread.Sleep(1);



            }//while no

            while ((flagloop == true) && (loopcount < rc) && (laststring == "OK"))
            {
                // MessageBox.Show((relaystring.Length - 1).ToString());
                for (int ix = 1; ix < relaystring.Length-2; ix++)
                {
                    // MessageBox.Show(relaystring[ix]);
                    if (relaystring[ix].Length > 3)
                    { out_PCI2300_2(relaystring[ix]); /*Delay(Convert.ToUInt32(float.Parse(dtstring[0]) * 1000)); */}
                }
                Delay(Convert.ToUInt32(float.Parse(dtstring[1]) * 1000));
                luxresult = getluxdata(luxsource, ref gpibstring);
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    BP1.MeasValue = (float)luxresult;
                    if ((luxresult - min) > 0)
                    {
                        if ((luxresult - min) / (max - min) < 1)
                        { BP1.ChargingProgress = ((luxresult - min) / (max - min)) * 100; }
                        if ((luxresult - min) / (max - min) >= 1)
                        { BP1.ChargingProgress = 99; }
                    }
                    if ((luxresult - min) <= 0)
                    { BP1.ChargingProgress = 0; }
                }));
                if ((maxvalue > luxresult) && (minvalue < luxresult)) { flagloop = false; }
                else { flagloop = true; }
                loopcount++;

                Thread.Sleep(1);



            }//while ok

          //  if (laststring == "OK") { out_PCI2300_2(relaystring[relaystring.Length - 2]); }



            // this.Close();
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                button1.RaiseEvent(args);
            }));

        }//thread test






        Int32 getluxdata(SerialPort add, ref string data)
        {
            Int32 result = -1;
            bool flagcom;
            IEnumerable<string> datac = data.Contains(",") ? data.Replace(" ", "").Replace("0x", "").Replace("0X", "").Trim().Split(',') : data.Replace("0x", "").Replace("0X", "").Split(' ').ToList().Where(u => u != "");
            List<byte> bytedata = new List<byte>();
            foreach (string str in datac)
            {
                bytedata.Add(byte.Parse(str, System.Globalization.NumberStyles.HexNumber));
            }
            byte[] buf = bytedata.ToArray();
            int sendlength = buf.Length + 2;
            byte[] crcdata;
            crcdata = CRC16S(data);
            byte[] senddata = new byte[sendlength];
            for (int i = 0; i < buf.Length; i++)
            { senddata[i] = buf[i]; }
            for (int i = 0; i < crcdata.Length; i++)
            { senddata[buf.Length + i] = crcdata[i]; }
            recivebuf = ""; databuflength = 0; flagcom = true;
         //   for (int i = 0; i < senddata.Length; i++)
            //{ MessageBox.Show(senddata[i].ToString("X2")); }
            add.Write(senddata, 0, senddata.Length);
            /*   Stopwatch swtimeout = new Stopwatch();
               swtimeout.Start();
               while ((flagcom == true) && (swtimeout.ElapsedMilliseconds < 8000))
               {
                   if (luxdatabuflength[no] == 9) { flagcom = false; }
                   Delay(1);
               }
               swtimeout.Stop(); swtimeout.Reset();*/
            Stopwatch swtimeout = new Stopwatch();
            swtimeout.Start();
            while ((flagcom == true) && (swtimeout.ElapsedMilliseconds < 1300))
            {
              //  MessageBox.Show(databuflength.ToString());
                if (databuflength == 9) { flagcom = false; }
                Delay(1);
            }
            swtimeout.Stop(); swtimeout.Reset();
            //  if (luxrecivebuf[0].Length >= 9)
            //{ luxrecivebuf[no] = luxrecivebuf[no].Substring(1, luxrecivebuf[0].Length - 1); }
            if (databuflength >= 9)
            { recivebuf = recivebuf.Substring(1, recivebuf.Length - 1); }
            string strbuf = "";
            /*for (int i = 0; i < senddata.Length; i++)
            {strbuf=strbuf+ " " + senddata[i].ToString("X2"); }*/
            string[] signalbyte;
            signalbyte = recivebuf.Split(' ');
            int datalength = 0;
            if (signalbyte.Length >= 9)
            { datalength = Int32.Parse(signalbyte[2], System.Globalization.NumberStyles.HexNumber); } //MessageBox.Show(signalbyte[3]);
            strbuf = "";
            for (int i = 0; i < datalength; i++)
            {
                strbuf = strbuf + signalbyte[3 + i];
            }
            if (Ishexstr(strbuf) == true)
            { result = Int32.Parse(strbuf, System.Globalization.NumberStyles.HexNumber); }

            return result;
        }//get luxdata


        bool Ishexstr(string input)
        {

            if (string.IsNullOrEmpty(input)) { return false; }
            return Regex.IsMatch(input, @"^[0-9a-fA-F]+$");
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
                     
                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2, 16));

                    }



                }//ix


            }//6009true

          

        }

        private void outpoint_PCI2300_2(string s)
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
                  
                    if(binaryText.Substring(0, 1) == "1") { ParaDO.DO15 = 1; }
                    if (binaryText.Substring(1, 1) == "1") { ParaDO.DO14 = 1; }
                    if (binaryText.Substring(2, 1) == "1") { ParaDO.DO13 = 1; }
                    if (binaryText.Substring(3, 1) == "1") { ParaDO.DO12 = 1; }
                    if (binaryText.Substring(4, 1) == "1") { ParaDO.DO11 = 1; }
                    if (binaryText.Substring(5, 1) == "1") { ParaDO.DO10 = 1; }
                    if (binaryText.Substring(6, 1) == "1") { ParaDO.DO9 = 1; }
                    if (binaryText.Substring(7, 1) == "1") { ParaDO.DO8 = 1; }
                    if (binaryText.Substring(8, 1) == "1") { ParaDO.DO7 = 1; }
                    if (binaryText.Substring(9, 1) == "1") { ParaDO.DO6 = 1; }
                    if (binaryText.Substring(10, 1) == "1") { ParaDO.DO5 = 1; }
                    if (binaryText.Substring(11, 1) == "1") { ParaDO.DO4 = 1; }
                    if (binaryText.Substring(12, 1) == "1") { ParaDO.DO3 = 1; }
                    if (binaryText.Substring(13, 1) == "1") { ParaDO.DO2 = 1; }
                    if (binaryText.Substring(14, 1) == "1") { ParaDO.DO1 = 1; }
                    if (binaryText.Substring(15, 1) == "1") { ParaDO.DO0 = 1; }
                    //ParaDO.DO0 = Convert.ToByte(binaryText.Substring(15, 1), 16); ParaDO.DO1 = Convert.ToByte(binaryText.Substring(14, 1), 16);
                    /*   ParaDO.DO2 = Convert.ToByte(binaryText.Substring(13, 1), 16); ParaDO.DO3 = Convert.ToByte(binaryText.Substring(12, 1), 16);
                       ParaDO.DO4 = Convert.ToByte(binaryText.Substring(11, 1), 16); ParaDO.DO5 = Convert.ToByte(binaryText.Substring(10, 1), 16);
                       ParaDO.DO6 = Convert.ToByte(binaryText.Substring(9, 1), 16); ParaDO.DO7 = Convert.ToByte(binaryText.Substring(8, 1), 16);
                       ParaDO.DO8 = Convert.ToByte(binaryText.Substring(7, 1), 16); ParaDO.DO9 = Convert.ToByte(binaryText.Substring(6, 1), 16);
                       ParaDO.DO10 = Convert.ToByte(binaryText.Substring(5, 1), 16); ParaDO.DO11 = Convert.ToByte(binaryText.Substring(4, 1), 16);
                       ParaDO.DO12 = Convert.ToByte(binaryText.Substring(3, 1), 16); ParaDO.DO13 = Convert.ToByte(binaryText.Substring(2, 1), 16);
                       ParaDO.DO14 = Convert.ToByte(binaryText.Substring(1, 1), 16); ParaDO.DO15 = Convert.ToByte(binaryText.Substring(0, 1), 16);*/
                    Art.PCI2300_SetDeviceDO(hDevice2300_2[h - 1 - ix], ref ParaDO); Delay(Convert.ToUInt32(float.Parse(dtstring[0]) * 1000));
                    if (binaryText.Substring(0, 1) == "1") { ParaDO.DO15 = 0; }
                    if (binaryText.Substring(1, 1) == "1") { ParaDO.DO14 = 0; }
                    if (binaryText.Substring(2, 1) == "1") { ParaDO.DO13 = 0; }
                    if (binaryText.Substring(3, 1) == "1") { ParaDO.DO12 = 0; }
                    if (binaryText.Substring(4, 1) == "1") { ParaDO.DO11 = 0; }
                    if (binaryText.Substring(5, 1) == "1") { ParaDO.DO10 = 0; }
                    if (binaryText.Substring(6, 1) == "1") { ParaDO.DO9 = 0; }
                    if (binaryText.Substring(7, 1) == "1") { ParaDO.DO8 = 0; }
                    if (binaryText.Substring(8, 1) == "1") { ParaDO.DO7 = 0; }
                    if (binaryText.Substring(9, 1) == "1") { ParaDO.DO6 = 0; }
                    if (binaryText.Substring(10, 1) == "1") { ParaDO.DO5 = 0; }
                    if (binaryText.Substring(11, 1) == "1") { ParaDO.DO4 = 0; }
                    if (binaryText.Substring(12, 1) == "1") { ParaDO.DO3 = 0; }
                    if (binaryText.Substring(13, 1) == "1") { ParaDO.DO2 = 0; }
                    if (binaryText.Substring(14, 1) == "1") { ParaDO.DO1 = 0; }
                    if (binaryText.Substring(15, 1) == "1") { ParaDO.DO0 = 0; }
                    Art.PCI2300_SetDeviceDO(hDevice2300_2[h - 1 - ix], ref ParaDO);
                }

            } //6009false
        /*    if (usb6009 == true)//6009true
            {
               
                h = s.Length / 4;
                for (int ix = 0; ix < h; ix++)
                {
                    s1 = s.Substring(4 * ix, 4);
                    h2 = s1.Length / 2;
                    for (int ix2 = 0; ix2 < h2; ix2++)
                    {
                        s2 = s1.Substring(2 * ix2, 2);
                        s2 = revresehex(s2); s2 = s2.Substring(2, 2);

                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2, 16));

                    }



                }//ix


            }//6009true
            */


        }









        private int findflag(string ss)
        {
            int goal = -1, i = 0, ix = -1, h;
            // h = ss.Length / 4;
            /*  do
            {
                if (ss[i] == "1") { ix = i; }
                if (ss[i] == "0") { i++; }
            } while ((i < 8) && (ix == -1));
            goal = ix;*/
            ss = Convert.ToString(Convert.ToInt32(ss, 16), 2).PadLeft(16, '0');
            do
            {
                if (ss.Substring(i, 1) == "1") { ix = i; }
                if (ss.Substring(i, 1) == "0") { i++; }

            } while ((i < ss.Length) && (ix == -1));
            goal = ix;



            return goal;
        }




    }
}
