using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO.Ports;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Security.Permissions;
using System.ComponentModel;
using System.Text.RegularExpressions;
//using Ivi.Visa.Interop;
using System.Threading;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Controls.Primitives;
using System.Diagnostics;

namespace ATETEST
{
    /// <summary>
    /// IO.xaml 的交互逻辑
    /// </summary>
    public partial class IO : Window
    {
        public IO()
        {
            InitializeComponent();
        }
        private IntPtr[] hDevice2300_1;
        public IntPtr[] source
        {
            set
            {
                hDevice2300_1 = value;
            }
        }
        /*  private IntPtr hDevice2300_1X;
          public IntPtr source2
          {
              set
              {
                  hDevice2300_1X = value;
              }
          }*/
        private int hp34970source;
        public int HP34970Source_IO
        {
            set
            {
                hp34970source = value;
            }
        }


        public class LineType
        {
            public int ID { get; set; }
            public string line { get; set; }
        }
      


        static Art.PCI2300_PARA_DI ParaDI;   // 对应开关量输入的各通道
        static Art.PCI2300_PARA_DO ParaDO;   // 对应开关量输出的各通道
        static Art.PCI2300_PARA_AD Para;
        int[] dos = new int[16];
        Dictionary<string, System.Windows.Controls.Image> imageList = new Dictionary<string, System.Windows.Controls.Image>();
        Dictionary<string, byte> inputd = new Dictionary<string, byte>();
        Dictionary<string, System.Windows.Controls.TextBox> textboxList = new Dictionary<string, System.Windows.Controls.TextBox>();
        Dictionary<string, System.Windows.Controls.Button> buttonList = new Dictionary<string, System.Windows.Controls.Button>();
        Dictionary<int, int[]> DOStatue = new Dictionary<int, int[]>();
        public Thread thread1, thread2,thread3;
        int begin1 = 1, begin2 = 1;
        bool niusbuse = false,S34970=false;
        private void OUTD0_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            if (niusbuse == false)
            {
                fs = OUTD0.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO0 = 1; OUTD0.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][0] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO0 = 0; OUTD0.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][0] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD0.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0;//Delay(300);
                  //  MessageBox.Show(USB6009C.Text + "/port0/line" + "0:0");
                    outline(USB6009C.Text+ "/port0/line"+"0:0",0);
                    OUTD0.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "0:0", 1); //begin1 = 1;
                  /*  thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                     OUTD0.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true






        }
       
        
        int DeviceID;
      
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



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //  DeviceID = 0; hDevice2300 = Art.PCI2300_CreateDevice(DeviceID);
            for (int ix = 0; ix < 4; ix++)
            {
                for (int iy = 0; iy < 16; iy++)
                {
                    dos[iy] = 0;
                    ;
                }
                int[] array3 = dos.ToArray();
                DOStatue.Add(ix, array3);
            }
            UIElementCollection uiControls3 = this.pciio.Children;
            foreach (UIElement element in uiControls3)
            {
                if (element is System.Windows.Controls.Button)
                {
                    System.Windows.Controls.Button textblockkBox = (element as System.Windows.Controls.Button);
                    string key1 = textblockkBox.Name;
                    //  MessageBox.Show(key1);
                    //string value = checkBox.Text;
                    buttonList.Add(key1, (System.Windows.Controls.Button)(element));
                }
            }


            string bufx = "P2300-",bufx2="Dev",bufx3="34970-";
            List<LineType> list = new List<LineType>();
            List<LineType> list2 = new List<LineType>();
            List<LineType> list3 = new List<LineType>();
            List<LineType> list4 = new List<LineType>();
            for (int ix = 0; ix < 4; ix++)
            {
              //  if (ix < 10) { bufx = "EP1-L0" + ix.ToString(); }
               // if (ix >= 10) { bufx = "EP1-L" + ix.ToString(); }
                list.Add(new LineType { ID = ix , line = bufx+(ix+1).ToString() });
            }

            linesn.ItemsSource = list;
            linesn.SelectedIndex = 0;
            

            for (int ix = 0; ix < 3; ix++)
            {
                //  if (ix < 10) { bufx = "EP1-L0" + ix.ToString(); }
                // if (ix >= 10) { bufx = "EP1-L" + ix.ToString(); }
                list4.Add(new LineType { ID = ix, line = bufx3 + (ix + 1).ToString() });
            }

            HPLine.ItemsSource = list4;
           HPLine.SelectedIndex = 0;

            for (int ix = 0; ix < 4; ix++)
            {
                //  if (ix < 10) { bufx = "EP1-L0" + ix.ToString(); }
                // if (ix >= 10) { bufx = "EP1-L" + ix.ToString(); }
                list2.Add(new LineType { ID = ix, line = bufx2 + (ix + 1).ToString() });
            }

            USB6009C.ItemsSource = list2;
            USB6009C.SelectedIndex = 0;
            //  MessageBox.Show(USB6009C.SelectedIndex);
            list3.Add(new LineType { ID = 0, line = "数字输出" });
            list3.Add(new LineType { ID = 1, line = "数字输入" });
            USB6009C_2.ItemsSource = list3;
            USB6009C_2.SelectedIndex = 0;
            
            out_PCI2300("00000000");
             UIElementCollection uiControls = this.pciio.Children;
            foreach (UIElement element in uiControls)
            {
                if (element is System.Windows.Controls.Image)
                {
                    System.Windows.Controls.Image textblockkBox = (element as System.Windows.Controls.Image);
                    string key1 = textblockkBox.Name;
                  //  MessageBox.Show(key1);
                    //string value = checkBox.Text;
                    imageList.Add(key1, (System.Windows.Controls.Image)(element));
                }
            }
            UIElementCollection uiControls2 = this.pciio.Children;
            foreach (UIElement element in uiControls2)
            {
                if (element is System.Windows.Controls.TextBox)
                {
                    System.Windows.Controls.TextBox textblockkBox = (element as System.Windows.Controls.TextBox);
                    string key1 = textblockkBox.Name;
                    //  MessageBox.Show(key1);
                    //string value = checkBox.Text;
                    textboxList.Add(key1, (System.Windows.Controls.TextBox)(element));
                }
            }

           

            inputd.Add("DI0", ParaDI.DI0); inputd.Add("DI1", ParaDI.DI1); inputd.Add("DI2", ParaDI.DI2); inputd.Add("DI3", ParaDI.DI3); inputd.Add("DI4", ParaDI.DI4);
            inputd.Add("DI5", ParaDI.DI5); inputd.Add("DI6", ParaDI.DI6); inputd.Add("DI7", ParaDI.DI7); inputd.Add("DI8", ParaDI.DI8); inputd.Add("DI9", ParaDI.DI9);
            inputd.Add("DI10", ParaDI.DI10); inputd.Add("DI11", ParaDI.DI11); inputd.Add("DI12", ParaDI.DI12); inputd.Add("DI13", ParaDI.DI13); inputd.Add("DI14", ParaDI.DI14);
            inputd.Add("DI15", ParaDI.DI15);
            for (int ix = 0; ix < 16; ix++)
            {
                BitmapImage bitmapImage01 = new BitmapImage();
                bitmapImage01.BeginInit();
                //   bitmapImage01.UriSource = new Uri(@"D:\LED-gray.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-gray.png");
                bitmapImage01.EndInit();
                imageList["image_"+(ix+1).ToString()].Source = bitmapImage01;
            }
          
            
            
            thread1 = new Thread(Thread_Test);
            thread1.IsBackground = true;
            thread1.Start();
            thread2 = new Thread(Thread2_Test);
            thread2.IsBackground = true;
            thread2.Start();





        }
        void Thread_Test()
        {
            int f = 0,InputD=0;

            while (begin1 == 1)
            {
                
                if (niusbuse==false)
                {
                   // MessageBox.Show("nouseni");
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                 { 
                Art.PCI2300_GetDeviceDI(hDevice2300_1[linesn.SelectedIndex], ref ParaDI);
            }));
            //Art.PCI2300_GetDeviceDI(hDevice2300_1, ref ParaDI);
                inputd["DI0"] = ParaDI.DI0; inputd["DI1"] = ParaDI.DI1; inputd["DI2"] = ParaDI.DI2; inputd["DI3"] = ParaDI.DI3; inputd["DI4"] = ParaDI.DI4;
                inputd["DI5"] = ParaDI.DI5; inputd["DI6"] = ParaDI.DI6; inputd["DI7"] = ParaDI.DI7; inputd["DI8"] = ParaDI.DI8; inputd["DI9"] = ParaDI.DI9;
                inputd["DI10"] = ParaDI.DI10; inputd["DI11"] = ParaDI.DI11; inputd["DI12"] = ParaDI.DI12; inputd["DI13"] = ParaDI.DI13; inputd["DI14"] = ParaDI.DI14; inputd["DI15"] = ParaDI.DI15;

                      // MessageBox.Show(inputd["DI5"] .ToString());
                    // MessageBox.Show(ParaDI.DI7.ToString());
                    for (int ix = 0; ix < 16; ix++)
                    {

                        if (inputd["DI" + ix.ToString()] == 0)
                        {
                            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                               {
                                   BitmapImage bitmapImage01 = new BitmapImage();
                                   bitmapImage01.BeginInit();
                                   bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory+"\\" + "LED-gray.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                               bitmapImage01.EndInit();
                               //MessageBox.Show("image_" + (ix + 1).ToString());
                               imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                               }));

                        }
                        if (inputd["DI" + ix.ToString()] == 1)
                        {
                            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                            {
                                BitmapImage bitmapImage01 = new BitmapImage();
                                bitmapImage01.BeginInit();
                                bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-green.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                            bitmapImage01.EndInit();
                            //MessageBox.Show("image_" + (ix + 1).ToString());
                            imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                            }));

                        }
                    }//ix
                    




                }//niusb=false
              
                if (niusbuse == true)
                {
                    // MessageBox.Show("useni");
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                    {
                        if (USB6009C_2.SelectedIndex == 1) { InputD = 1; }
                        if (USB6009C_2.SelectedIndex == 0) { InputD = 0; }
                    }));


                    if (InputD == 1)

                    {
                       
                        for (int ix = 0; ix < 8; ix++)
                        {
                            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                            {
                                inputd["DI" + ix.ToString()] = Convert.ToByte(readdaqinput(USB6009C.SelectedIndex + 1, 0, ix));
                            }));
                            if (inputd["DI" + ix.ToString()] == 1)
                            {
                                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                                {
                                    BitmapImage bitmapImage01 = new BitmapImage();
                                    bitmapImage01.BeginInit();
                                    // bitmapImage01.UriSource = new Uri(@"D:\LED-gray.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                                    bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-gray.png");
                                    bitmapImage01.EndInit();
                                //MessageBox.Show("image_" + (ix + 1).ToString());
                                imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                                }));

                            }
                            if (inputd["DI" + ix.ToString()] == 0)
                            {
                                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                                {
                                    BitmapImage bitmapImage01 = new BitmapImage();
                                    bitmapImage01.BeginInit();
                                    //  bitmapImage01.UriSource = new Uri(@"D:\LED-green.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                                    bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-green.png");
                                    bitmapImage01.EndInit();
                                //MessageBox.Show("image_" + (ix + 1).ToString());
                                imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                                }));

                            }

                        }//ix
                        for (int ix = 8; ix < 12; ix++)
                        {
                            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                            {
                                inputd["DI" + ix.ToString()] = Convert.ToByte(readdaqinput(USB6009C.SelectedIndex + 1, 1, ix - 8));
                            }));
                            if (inputd["DI" + ix.ToString()] == 1)
                            {
                                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                                {
                                    BitmapImage bitmapImage01 = new BitmapImage();
                                    bitmapImage01.BeginInit();
                                    //bitmapImage01.UriSource = new Uri(@"D:\LED-gray.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                                    bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-gray.png");
                                    bitmapImage01.EndInit();
                                //MessageBox.Show("image_" + (ix + 1).ToString());
                                imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                                }));

                            }
                            if (inputd["DI" + ix.ToString()] == 0)
                            {
                                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                                {
                                    BitmapImage bitmapImage01 = new BitmapImage();
                                    bitmapImage01.BeginInit();
                                    // bitmapImage01.UriSource = new Uri(@"D:\LED-green.png"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
                                    bitmapImage01.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LED-green.png");
                                    bitmapImage01.EndInit();
                                //MessageBox.Show("image_" + (ix + 1).ToString());
                                imageList["image_" + (ix + 1).ToString()].Source = bitmapImage01;

                                }));

                            }

                        }//ix






                    }//inputd==1
                }//niusb=true

                Delay(100);
            }//begin


        }//THREAD

        void Thread3_Test()
        {
            begin2 = 0;
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                string mesvcommon = "100,", mesvcommon2, mesvcommon3, resultbuf, resultbuf2;
                string[] seq6;
                int retcount = 0,testpoint=0,p=0;
                byte[] buff = new byte[1024];
              
                mesvcommon = "CONF:VOLT:DC " + mesvcommon + "0.001,"+"(@" + (HPLine.SelectedIndex+1).ToString() + "01:" + (HPLine.SelectedIndex + 1).ToString() + "20)" + "\n";
                mesvcommon2 = "ROUT:SCAN " + "(@" + (HPLine.SelectedIndex+1).ToString() + "01:" + (HPLine.SelectedIndex + 1).ToString() + "20)" + "\n";
                mesvcommon3 = "ROUT:CHAN:DEL 0," + "(@" + (HPLine.SelectedIndex+1).ToString() + "01:" + (HPLine.SelectedIndex + 1).ToString() + "20)" + "\n";
                // MessageBox.Show(mesvcommon);
                Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon), mesvcommon.Length, out retcount);
                Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon3), mesvcommon3.Length, out retcount);
                Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon2), mesvcommon2.Length, out retcount);
                mesvcommon3 = "TRIG:COUN 5000\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon3), mesvcommon3.Length, out retcount);
                mesvcommon2 = "INIT\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon2), mesvcommon2.Length, out retcount);
                mesvcommon3 = "DATA:POIN?\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon3), mesvcommon3.Length, out retcount);
                Vi2.viRead(hp34970source, buff, 1024, out retcount);
                resultbuf2 = new UTF8Encoding().GetString(buff); resultbuf2 = resultbuf2.Substring(0, resultbuf2.IndexOf("\n"));
                testpoint = int.Parse(resultbuf2);
                while(testpoint == 0)
                {
                    Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon3), mesvcommon3.Length, out retcount);
                    Vi2.viRead(hp34970source, buff, 1024, out retcount);
                    resultbuf2 = new UTF8Encoding().GetString(buff); resultbuf2 = resultbuf2.Substring(0, resultbuf2.IndexOf("\n"));
                    testpoint = int.Parse(resultbuf2);
                    Delay(1);
                }

                while (S34970==true)
                {
                    if (p == (5000*20))
                    { mesvcommon2 = "INIT\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon2), mesvcommon2.Length, out retcount);p = 0; }
                  
                    mesvcommon3 = "DATA:POIN?\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon3), mesvcommon3.Length, out retcount);
                    Vi2.viRead(hp34970source, buff, 1024, out retcount);
                    resultbuf2 = new UTF8Encoding().GetString(buff); resultbuf2 = resultbuf2.Substring(0, resultbuf2.IndexOf("\n"));
                    testpoint = int.Parse(resultbuf2);
                    //p = testpoint % 20;
                    //   Delay(500);
                    if (testpoint>=20)
                    {
                        for (int ix3 = 0; ix3 < 20; ix3++)
                        {
                            mesvcommon2 = "DATA:REM? 1\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon2), mesvcommon2.Length, out retcount);
                            Vi2.viRead(hp34970source, buff, 1024, out retcount);
                            resultbuf = new UTF8Encoding().GetString(buff); resultbuf = resultbuf.Substring(0, resultbuf.IndexOf("\n"));
                            seq6 = resultbuf.Split(',');
                            //  for (int ix = 0; ix < seq6.Length; ix++)
                            // {
                            textboxList["vol34970_" + (ix3 + 1).ToString()].Text = ConvertScientificToDecimal(seq6[0], 4);

                            //  }//ix<seq6

                        }//ix3
                        p = p + 20;
                    }//testpoint>=20
                    Delay(1);
                }//while
                mesvcommon2 = "ABOR\n"; Vi2.viWrite(hp34970source, Encoding.UTF8.GetBytes(mesvcommon2), mesvcommon2.Length, out retcount);

            }));
       
        }//Thread3


        void Thread2_Test()
        {
            UInt16[] ADBuffer = new UInt16[8192];
            float PerLsbVolt = (float)10000.0 / 4096;
            UInt16 BufV=0;
            float actv;
            double actv2=0;
          //  Para.FirstChannel = 0;
           // Para.LastChannel = 31;
            while (begin2 == 1)
            {
                if (niusbuse == false)
                {
                    Art.PCI2300_PARA_AD Para;
                    Para.FirstChannel = 0;
                    Para.LastChannel = 15;
                    UInt32 ReadSizeWords = 16;
                   
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                    {
                        Art.PCI2300_ReadDevBulkAD(hDevice2300_1[linesn.SelectedIndex], ADBuffer, ReadSizeWords, ref Para);
                    }));
                    float[] result = new float[16];
                    for (int Index = 0; Index < 16; Index++)
                    {
                        /*Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                        {
                            BufV = Art.PCI2300_ReadDevOneAD(hDevice2300_1[linesn.SelectedIndex], Index);
                        }));*/
                        actv = (float)((ADBuffer[Index] & 0xfff)) * PerLsbVolt;
                        actv = actv / 1000;
                        Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                        {
                            textboxList["AD" + Index.ToString()].Text = actv.ToString("f3");

                        }));
                    }//index
              
                
                }//niusb=false
                if (niusbuse == true)
                {
                    for (int Index = 0; Index < 4; Index++)
                    {
                        Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                        {
                          //  MessageBox.Show(USB6009C.Text + "/ai" + Index.ToString());
                            actv2 = measvol(USB6009C.Text+"/ai"+Index.ToString());
                        }));
                        Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                        {
                            textboxList["AD" + Index.ToString()].Text = actv2.ToString();

                        }));




                    }//index




                }//niusb=true




                    Delay(1);
          
            
            
            
            }//while






        }//thread2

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


        public delegate int Readdaqin(int Eindex,int Port, int Chan);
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
            parm1 = "Dev"+ Eindex.ToString()+ "/port" + Port.ToString() + "/line" + Chan.ToString() + ":" + Chan.ToString();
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
            //    MessageBox.Show("OK");
            errcode = StartTask(pA);
            errcode = Writeport(pA, 1, 1, 5.0, Data, out writenum);
            /*  if (errcode != 0)
              {
                  intPtr = GetErr(errcode);
                  message = Marshal.PtrToStringAnsi(intPtr);
                  // Marshal.FreeHGlobal(intPtr);
              }*/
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
            ConfigChann(pA, Chan, "", 10106, -10.0, 10.0, 10348); ConfigSampleClk(pA, 10000.0, 10280, 10178, 1000); StartTask(pA);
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







        private void out_PCI2300(string s)
        {
            /*  string binaryText, dostr, s1, s2, binaryText2;
              int h;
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
                  Art.PCI2300_SetDeviceDO(hDevice2300_1[h - 1 - ix], ref ParaDO);
              }*/
            string binaryText, dostr, s1, s2, binaryText2;
            int h, h2;
            UInt16 ss;
            if (niusbuse == false)//6009flase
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
                    Art.PCI2300_SetDeviceDO(hDevice2300_1[h - 1 - ix], ref ParaDO);
                }

            } //6009false
            if (niusbuse == true)//6009true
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
                       // ss = UInt16.Parse("0A", System.Globalization.NumberStyles.HexNumber);
                        // MessageBox.Show("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString());
                        // MessageBox.Show(ss.ToString());
                        outport("Dev" + (h - ix).ToString() + "/port" + (h2 - 1 - ix2).ToString(), Convert.ToUInt16(s2,16));

                    }



                }//ix


            }//6009true












        }

    
        
        
        
        
        
        
        
        private void OUTD1_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //MessageBox.Show(linesn.Text);
            //  if (linesn.Text.IndexOf("P2300-1")!=-1)
            // {
            /* fs = OUTD1.Foreground;
             if (fs == System.Windows.Media.Brushes.Black)
             {
                 ParaDO.DO1 = 1; OUTD1.Foreground = System.Windows.Media.Brushes.Red;
                 //MessageBox.Show("BLACK");
             }
             if (fs == System.Windows.Media.Brushes.Red)
             {
                 ParaDO.DO1 = 0; OUTD1.Foreground = System.Windows.Media.Brushes.Black; ;
                 //MessageBox.Show("BLACK");
             }
             Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }

          
            if (niusbuse == false)
            {
                fs = OUTD1.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO1 = 1; OUTD1.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][1] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO1 = 0; OUTD1.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][1] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD1.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0;// Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "1:1", 0);
                    OUTD1.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "1:1", 1); //begin1 = 1;
                   /* thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                     OUTD1.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true





        }

        private void OUTD2_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
            /*  fs = OUTD2.Foreground;
              if (fs == System.Windows.Media.Brushes.Black)
              {
                  ParaDO.DO2 = 1; OUTD2.Foreground = System.Windows.Media.Brushes.Red;
                  //MessageBox.Show("BLACK");
              }
              if (fs == System.Windows.Media.Brushes.Red)
              {
                  ParaDO.DO2 = 0; OUTD2.Foreground = System.Windows.Media.Brushes.Black; ;
                  //MessageBox.Show("BLACK");
              }
              Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            //}
        
            if (niusbuse == false)
            {
                fs = OUTD2.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO2 = 1; OUTD2.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][2] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO2 = 0; OUTD2.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][2] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD2.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0;// Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "2:2", 0);
                    OUTD2.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "2:2", 1); //begin1 = 1;
                    /*thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                     OUTD2.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true



        }

        private void OUTD3_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //  if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
            /*   fs = OUTD3.Foreground;
               if (fs == System.Windows.Media.Brushes.Black)
               {
                   ParaDO.DO3 = 1; OUTD3.Foreground = System.Windows.Media.Brushes.Red;
                   //MessageBox.Show("BLACK");
               }
               if (fs == System.Windows.Media.Brushes.Red)
               {
                   ParaDO.DO3 = 0; OUTD3.Foreground = System.Windows.Media.Brushes.Black; ;
                   //MessageBox.Show("BLACK");
               }
               Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }

            if (niusbuse == false)
            {
                fs = OUTD3.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO3 = 1; OUTD3.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][3] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO3 = 0; OUTD3.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][3] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD3.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0;// Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "3:3", 0);
                    OUTD3.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "3:3", 1);// begin1 = 1;
                 /*   thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD3.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true


        }

        private void OUTD4_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /*fs = OUTD4.Foreground;
            if (fs == System.Windows.Media.Brushes.Black)
            {
                ParaDO.DO4 = 1; OUTD4.Foreground = System.Windows.Media.Brushes.Red;
                //MessageBox.Show("BLACK");
            }
            if (fs == System.Windows.Media.Brushes.Red)
            {
                ParaDO.DO4 = 0; OUTD4.Foreground = System.Windows.Media.Brushes.Black; ;
                //MessageBox.Show("BLACK");
            }
            Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }
            if (niusbuse == false)
            {
                fs = OUTD4.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO4 = 1; OUTD4.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][4] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO4 = 0; OUTD4.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][4] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD4.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "4:4", 0);
                    OUTD4.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "4:4", 1); //begin1 = 1;
                  /*  thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD4.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD5_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //  if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /* fs = OUTD5.Foreground;
             if (fs == System.Windows.Media.Brushes.Black)
             {
                 ParaDO.DO5 = 1; OUTD5.Foreground = System.Windows.Media.Brushes.Red;
                 //MessageBox.Show("BLACK");
             }
             if (fs == System.Windows.Media.Brushes.Red)
             {
                 ParaDO.DO5 = 0; OUTD5.Foreground = System.Windows.Media.Brushes.Black; ;
                 //MessageBox.Show("BLACK");
             }
             Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            //}
            if (niusbuse == false)
            {
                fs = OUTD5.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO5 = 1; OUTD5.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][5] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO5 = 0; OUTD5.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][5] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD5.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "5:5", 0);
                    OUTD5.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "5:5", 1); //begin1 = 1;
                    /*thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD5.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD6_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /*fs = OUTD6.Foreground;
            if (fs == System.Windows.Media.Brushes.Black)
            {
                ParaDO.DO6 = 1; OUTD6.Foreground = System.Windows.Media.Brushes.Red;
                //MessageBox.Show("BLACK");
            }
            if (fs == System.Windows.Media.Brushes.Red)
            {
                ParaDO.DO6 = 0; OUTD6.Foreground = System.Windows.Media.Brushes.Black; ;
                //MessageBox.Show("BLACK");
            }
            Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }
            if (niusbuse == false)
            {
                fs = OUTD6.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO6 = 1; OUTD6.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][6] = 1;
                   //  MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO6 = 0; OUTD6.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][6] = 0;
                   // MessageBox.Show("RED");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD6.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "6:6", 0);
                    OUTD6.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "6:6", 1); //begin1 = 1;
                   /* thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD6.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD7_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
            /*  fs = OUTD7.Foreground;
              if (fs == System.Windows.Media.Brushes.Black)
              {
                  ParaDO.DO7 = 1; OUTD7.Foreground = System.Windows.Media.Brushes.Red;
                  //MessageBox.Show("BLACK");
              }
              if (fs == System.Windows.Media.Brushes.Red)
              {
                  ParaDO.DO7 = 0; OUTD7.Foreground = System.Windows.Media.Brushes.Black; ;
                  //MessageBox.Show("BLACK");
              }
              Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }
            if (niusbuse == false)
            {
                fs = OUTD7.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO7 = 1; OUTD7.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][7] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO7 = 0; OUTD7.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][7] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD7.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port0/line" + "7:7", 0);
                    OUTD7.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port0/line" + "7:7", 1);// begin1 = 1;
                    /*thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD7.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD8_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /*  fs = OUTD8.Foreground;
              if (fs == System.Windows.Media.Brushes.Black)
              {
                  ParaDO.DO8 = 1; OUTD8.Foreground = System.Windows.Media.Brushes.Red;
                  //MessageBox.Show("BLACK");
              }
              if (fs == System.Windows.Media.Brushes.Red)
              {
                  ParaDO.DO8 = 0; OUTD8.Foreground = System.Windows.Media.Brushes.Black; ;
                  //MessageBox.Show("BLACK");
              }
              Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }
            if (niusbuse == false)
            {
                fs = OUTD8.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO8 = 1; OUTD8.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][8] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO8 = 0; OUTD8.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][8] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD8.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port1/line" + "0:0", 0);
                    OUTD8.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port1/line" + "0:0", 1);// begin1 = 1;
                  /*  thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD8.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD9_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
            /* fs = OUTD9.Foreground;
             if (fs == System.Windows.Media.Brushes.Black)
             {
                 ParaDO.DO9 = 1; OUTD9.Foreground = System.Windows.Media.Brushes.Red;
                 //MessageBox.Show("BLACK");
             }
             if (fs == System.Windows.Media.Brushes.Red)
             {
                 ParaDO.DO9 = 0; OUTD9.Foreground = System.Windows.Media.Brushes.Black; ;
                 //MessageBox.Show("BLACK");
             }
             Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            //}
            if (niusbuse == false)
            {
                fs = OUTD9.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO9 = 1; OUTD9.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][9] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO9 = 0; OUTD9.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][9] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD9.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port1/line" + "1:1", 0);
                    OUTD9.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port1/line" + "1:1", 1); //begin1 = 1;
                  /*  thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD9.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD10_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /* fs = OUTD10.Foreground;
             if (fs == System.Windows.Media.Brushes.Black)
             {
                 ParaDO.DO10 = 1; OUTD10.Foreground = System.Windows.Media.Brushes.Red;
                 //MessageBox.Show("BLACK");
             }
             if (fs == System.Windows.Media.Brushes.Red)
             {
                 ParaDO.DO10 = 0; OUTD10.Foreground = System.Windows.Media.Brushes.Black; ;
                 //MessageBox.Show("BLACK");
             }
             Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            //}
            if (niusbuse == false)
            {
                fs = OUTD10.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO10 = 1; OUTD10.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][10] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO10 = 0; OUTD10.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][10] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD10.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port1/line" + "2:2", 0);
                    OUTD10.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port1/line" + "2:2", 1); //begin1 = 1;
                 /*   thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD10.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD11_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            // if (linesn.Text.IndexOf("P2300-1") != -1)
            // {
            /*    fs = OUTD11.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO11 = 1; OUTD11.Foreground = System.Windows.Media.Brushes.Red;
                    //MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO11 = 0; OUTD11.Foreground = System.Windows.Media.Brushes.Black; ;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);*/
            // }
            if (niusbuse == false)
            {
                fs = OUTD11.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO11 = 1; OUTD11.Foreground = System.Windows.Media.Brushes.Red;
                    DOStatue[linesn.SelectedIndex][11] = 1;
                    // MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO11 = 0; OUTD11.Foreground = System.Windows.Media.Brushes.Black;
                    DOStatue[linesn.SelectedIndex][11] = 0;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            }//niusb=false

            if (niusbuse == true)
            {
                fs = OUTD11.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    begin1 = 0; //Delay(300);
                    outline(USB6009C.Text + "/port1/line" + "3:3", 0);
                    OUTD11.Foreground = System.Windows.Media.Brushes.Red;

                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    outline(USB6009C.Text + "/port1/line" + "3:3", 1); //begin1 = 1;
                  /*  thread1 = new Thread(Thread_Test);
                    thread1.IsBackground = true;
                    thread1.Start();*/
                    OUTD11.Foreground = System.Windows.Media.Brushes.Black;

                }

            }//niusb=true
        }

        private void OUTD12_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //if (linesn.Text.IndexOf("P2300-1") != -1)
           // {
                fs = OUTD12.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO12 = 1; OUTD12.Foreground = System.Windows.Media.Brushes.Red;
                DOStatue[linesn.SelectedIndex][12] = 1;
                //MessageBox.Show("BLACK");
            }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO12 = 0; OUTD12.Foreground = System.Windows.Media.Brushes.Black; ;
                DOStatue[linesn.SelectedIndex][12] = 0;
                //MessageBox.Show("BLACK");
            }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
          // }
          /*  if (linesn.Text.IndexOf("P2300-2") != -1)
            {
                fs = OUTD12.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO12 = 1; OUTD12.Foreground = System.Windows.Media.Brushes.Red;
                    //MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO12 = 0; OUTD12.Foreground = System.Windows.Media.Brushes.Black; ;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1X, ref ParaDO);
            }*/
        }

        private void OUTD13_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
            //if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
                fs = OUTD13.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO13 = 1; OUTD13.Foreground = System.Windows.Media.Brushes.Red;
                DOStatue[linesn.SelectedIndex][13] = 1;
                //MessageBox.Show("BLACK");
            }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO13 = 0; OUTD13.Foreground = System.Windows.Media.Brushes.Black; ;
                DOStatue[linesn.SelectedIndex][13] = 0;
                //MessageBox.Show("BLACK");
            }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
           // }
           /* if (linesn.Text.IndexOf("P2300-2") != -1)
            {
                fs = OUTD13.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO13 = 1; OUTD13.Foreground = System.Windows.Media.Brushes.Red;
                    //MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO13 = 0; OUTD13.Foreground = System.Windows.Media.Brushes.Black; ;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1X, ref ParaDO);
            }*/
        }

        private void OUTD14_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
          //  if (linesn.Text.IndexOf("P2300-1") != -1)
           // {
                fs = OUTD14.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO14 = 1; OUTD14.Foreground = System.Windows.Media.Brushes.Red;
                DOStatue[linesn.SelectedIndex][14] = 1;
                //MessageBox.Show("BLACK");
            }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO14 = 0; OUTD14.Foreground = System.Windows.Media.Brushes.Black; ;
                DOStatue[linesn.SelectedIndex][14] = 0;
                //MessageBox.Show("BLACK");
            }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
          //  }
            /*if (linesn.Text.IndexOf("P2300-2") != -1)
            {
                fs = OUTD14.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO14 = 1; OUTD14.Foreground = System.Windows.Media.Brushes.Red;
                    //MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO14 = 0; OUTD14.Foreground = System.Windows.Media.Brushes.Black; ;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1X, ref ParaDO);
            }*/
        }

        private void Checker1_Click(object sender, RoutedEventArgs e)
        {
            if (Checker1.IsChecked == true) 
            {
                if(S34970==false)
                {
                    S34970 = true;
                    thread3 = new Thread(Thread3_Test);
                    thread3.IsBackground = true;
                    thread3.Start();
                }//s34970=f
            }//true
          
            if (Checker1.IsChecked == false)
            {
                S34970 = false;


            }



        }

        private void Window_Closed(object sender, EventArgs e)
        {
           begin1=0 ;//Art.PCI2300_ReleaseDevice(hDevice2300);
            S34970 = false;
        }

        private void Ext_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start("Kst34970a.exe");
                //Console.WriteLine("成功启动记事本");
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"错误: {ex.Message}");
                MessageBox.Show(ex.Message);
            }
        }

        private void linesn_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          //   MessageBox.Show(linesn.SelectedIndex.ToString());
            for (int xx = 0; xx < 16; xx++)
            {
                if (DOStatue[linesn.SelectedIndex][xx] == 0)
                { buttonList["OUTD" + xx.ToString()].Foreground = System.Windows.Media.Brushes.Black; }
                if (DOStatue[linesn.SelectedIndex][xx] == 1)
                { buttonList["OUTD" + xx.ToString()].Foreground = System.Windows.Media.Brushes.Red; }

            }

        }

        private void portrelay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.Enter))
            {
                out_PCI2300(portrelay.Text);
                string binaryText, dostr, s1, s2, binaryText2;
                int h, h2;
                UInt16 ss;
                if (niusbuse == false)//6009flase
                {
                    h = portrelay.Text.Length / 4;
                    for (int ix = 0; ix < h; ix++)
                    {
                        s1 = portrelay.Text.Substring(4 * ix, 4);
                        //   MessageBox.Show(s1);
                        binaryText = Convert.ToString(Convert.ToInt32(s1, 16), 2).PadLeft(16, '0');
                        for (int xx = 0; xx < 16; xx++)
                        { 
                            buttonList["OUTD" + xx.ToString()].Foreground = (binaryText.Substring(15 - xx, 1) == "0") ? System.Windows.Media.Brushes.Black : System.Windows.Media.Brushes.Red;
                            DOStatue[h - 1 - ix][xx] = (binaryText.Substring(15 - xx, 1) == "0") ? 0 : 1;
                            //buttonList["OUTD" + xx.ToString()].Foreground = (binaryText.Substring(15 - xx, 1) == "0") ? DOStatue[linesn.SelectedIndex][xx]=0 : DOStatue[linesn.SelectedIndex][xx] = 1;
                        }
                     
                    }

                } //6009false 






            }//(e.KeyboardDevice.IsKeyDown(Key.Enter))


        }// portrelay_KeyDown

        private void CheckBox1_Click(object sender, RoutedEventArgs e)
        {
             if (CheckBox1.IsChecked == false)
             {
               //  MessageBox.Show("false");
                 niusbuse = false;
               //  CheckBox1.IsChecked = true;
             }
             if (CheckBox1.IsChecked == true)
             {
               // MessageBox.Show("true");
                niusbuse = true;  Delay(300); out_PCI2300("00000000");
                // CheckBox1.IsChecked = false;
            }
           
        }

        private void OUTD15_Click(object sender, RoutedEventArgs e)
        {
            Brush fs;
           // if (linesn.Text.IndexOf("P2300-1") != -1)
            //{
                fs = OUTD15.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO15 = 1; OUTD15.Foreground = System.Windows.Media.Brushes.Red;
                DOStatue[linesn.SelectedIndex][15] = 1;
                //MessageBox.Show("BLACK");
            }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO15 = 0; OUTD15.Foreground = System.Windows.Media.Brushes.Black; ;
                DOStatue[linesn.SelectedIndex][15] = 0;
                //MessageBox.Show("BLACK");
            }
                Art.PCI2300_SetDeviceDO(hDevice2300_1[linesn.SelectedIndex], ref ParaDO);
            //}
           /* if (linesn.Text.IndexOf("P2300-2") != -1)
            {
                fs = OUTD15.Foreground;
                if (fs == System.Windows.Media.Brushes.Black)
                {
                    ParaDO.DO15 = 1; OUTD15.Foreground = System.Windows.Media.Brushes.Red;
                    //MessageBox.Show("BLACK");
                }
                if (fs == System.Windows.Media.Brushes.Red)
                {
                    ParaDO.DO15 = 0; OUTD15.Foreground = System.Windows.Media.Brushes.Black; ;
                    //MessageBox.Show("BLACK");
                }
                Art.PCI2300_SetDeviceDO(hDevice2300_1X, ref ParaDO);
            }*/
        }


        string ConvertScientificToDecimal(string scientificNumber, int xx)
        {
            try
            {
                // 解析科学计数法字符串为decimal类型
                decimal number = decimal.Parse(scientificNumber, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture);

                // 转换为十进制字符串，避免科学计数法
                // return number.ToString(CultureInfo.InvariantCulture);
                string b = "";// = "f"+xx.ToString();
                if (xx < 4) { b = "f4"; }
                if (xx >= 4) { b = "f" + xx.ToString(); }
                return number.ToString(b);
            }
            catch (FormatException)
            {
                //throw new ArgumentException("输入的字符串格式无效。");
                return "0";
            }
            catch (OverflowException)
            {
                // throw new ArgumentException("数值超出decimal类型的范围。");
                return "9999999999999999999999999999";
            }
        }





    }
}
