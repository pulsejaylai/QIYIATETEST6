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
using System.Diagnostics;

namespace ATETEST
{
    /// <summary>
    /// KEYINSN3.xaml 的交互逻辑
    /// </summary>
    public partial class KEYINSN3 : Window
    {
        public KEYINSN3()
        {
            InitializeComponent();
        }
        Dictionary<string, System.Windows.Controls.TextBox> textboxList = new Dictionary<string, System.Windows.Controls.TextBox>();
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;
        int begin1 = 1;
        static string[] pm3sucessstr2 = new string[4];
        static string pm3errstr, pm3sucessstr;
        static int[] scanno = new int[4],p=new int[4];
        static bool[] scanjudge = new bool[4];
        Thread thread1;
        Thread[] thread_snkeyin = new Thread[4];
        static Art.PCI2300_PARA_DI ParaDI;   // 对应开关量输入的各通道
        static Art.PCI2300_PARA_DO ParaDO;   // 对应开关量输出的各通道
        static Art.PCI2300_PARA_AD Para;
        Dictionary<string, byte> inputd = new Dictionary<string, byte>();
        bool tj = true;
        private IntPtr[] hDevice2300_1;
        public IntPtr[] source221
        {
            set
            {
                hDevice2300_1 = value;
            }
        }

        private int iscanno;
        public int Iscanno
        {
            set
            {
                iscanno = value;
            }
        }

        private int iscanleng;
        public int Iscanleng
        {
            set
            {
                iscanleng = value;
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

        [DllImport("kernel32")]
        private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);
        //声明INI文件的读操作函数 GetPrivateProfileString()
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileSectionNames(byte[] lpszReturnBuffer, int nSize, string filePath);


        public static string ReadIniString(string section, string key, string path)
        {
            int buffer = 6000;
            StringBuilder temp = new StringBuilder(buffer);
            GetPrivateProfileString(section, key, "", temp, buffer, path);
            return temp.ToString();
        }

        public static void WriteIniString(string section, string key, string val, string path)
        {
            WritePrivateProfileString(section, key, val, path);
        }

        public void ReceiveBoolValue(bool value)
        {
            // 处理接收到的bool值
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {

                if (value)
            {
                this.Title = "接收到True";
                tj = true;
            }
            else
            {
                this.Title = "接收到False";
                tj = false;
            }
            }));
            // 可以添加其他处理逻辑


        }



        private void keyinok_Click(object sender, RoutedEventArgs e)
        {
           // MessageBox.Show("112");
            keyinok.IsEnabled = false; keyinok.Foreground = new SolidColorBrush(Colors.Gray);
            for (int ixx = 0; ixx < 4; ixx++)
            {
                p[ixx] = 0; textboxList["snbox" + (ixx + 1).ToString()].Text="";

            }
                for (int ixx = 0; ixx < iscanno; ixx++)

            {
                thread_snkeyin[ixx] = new Thread(new ParameterizedThreadStart(Thread_Test));
                thread_snkeyin[ixx].IsBackground = true;
                thread_snkeyin[ixx].SetApartmentState(ApartmentState.STA);
                thread_snkeyin[ixx].Start(ixx);
            }
            bool pp = true;
         //   MessageBox.Show("222");
            while (pp==true)
            {
                pp = false;
                for (int ixx = 0; ixx < iscanno; ixx++)
                {
                    if (scanjudge[ixx] == false) {/*MessageBox.Show(ixx.ToString()+"Err");*/ pp = true; }
                }
                Delay(50);
            }// while(pp==true)
            string sncoent = "";
          //  MessageBox.Show("223");
            for (int ixx = 0; ixx < iscanno; ixx++)
            { /*MessageBox.Show(textboxList["snbox" + (ixx + 1).ToString()].Text);*/  sncoent = sncoent + textboxList["snbox" + (ixx + 1).ToString()].Text + ","; }
            sncoent = sncoent.Substring(0, sncoent.Length - 1);
          //  MessageBox.Show(sncoent);
            
            //  ParaDO.DO3 = 1; ParaDO.DO7 = 1; Art.PCI2300_SetDeviceDO(hDevice2300_1[1], ref ParaDO);Delay(1500); ParaDO.DO3 = 0; ParaDO.DO7 = 0; Art.PCI2300_SetDeviceDO(hDevice2300_1[1], ref ParaDO);
           while(tj==false)
            {
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {

                    this.Title = "等待传送";
                }));
                Delay(1);
            }
            tj = false;
            ParaDO.DO0 = 1; ParaDO.DO4 = 1; Art.PCI2300_SetDeviceDO(hDevice2300_1[1], ref ParaDO); Delay(3000); ParaDO.DO0 = 0; ParaDO.DO4 = 0; Art.PCI2300_SetDeviceDO(hDevice2300_1[1], ref ParaDO);
            TransfEvent(sncoent);
            
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {

                this.Title = "接收到False";
            }));
            for (int ixx = 0; ixx < iscanno; ixx++)
            { scanjudge[ixx] = false; }
                keyinok.IsEnabled = true; keyinok.Foreground = new SolidColorBrush(Colors.Black);

        }

        string apppathx = System.AppDomain.CurrentDomain.BaseDirectory;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           out_PCI2300("00000000");//MessageBox.Show("wait");
            for (int ix = 0; ix < iscanno; ix++)
            {
                scanno[ix] = ix + 1; scanjudge[ix] = false;
            }
            //  ExecuteCommand();
            //  MessageBox.Show(apppathx);
            snbox1.Focus();
            UIElementCollection uiControls2 = this.pciio2.Children;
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
            Task.Run(() => Thread_Test2());



        }

        void Thread_Test(object obj)
        {

            string fs = "";
            var result = ExternalExeExecutor.Execute(apppathx + "icatsn", " -rsn " + ((int)obj + 1).ToString());

            fs = result.StandardOutput;//MessageBox.Show(fs.Length.ToString());
                                       // if (fs.Length == iscanleng)
                                       // { fs = fs.Substring(0, iscanleng); }
            fs = Regex.Replace(fs, @"[^a-zA-Z0-9]", "");
            //   MessageBox.Show(fs.Length.ToString());
            while ((scanjudge[(int)obj] == false)&&(p[(int)obj] < 15))
            {

                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    // MessageBox.Show(pm3sucessstr);
                    // snbox1.Text = fs;
                    textboxList["snbox" + ((int)obj + 1).ToString()].Text = fs;
                    // MessageBox.Show("SPEC: "+iscanleng.ToString()); MessageBox.Show("ACT: "+textboxList["snbox" + ((int)obj + 1).ToString()].Text.Length.ToString());
                    if (textboxList["snbox" + ((int)obj + 1).ToString()].Text.Length == iscanleng)
                    {
                        scanjudge[(int)obj] = true;
                        /* MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                        args.RoutedEvent = Button.ClickEvent;
                        keyinok.RaiseEvent(args);*/
                        // burncomd.Exited();
                    }




                }));
                if (scanjudge[(int)obj] == false)
                {
                    result = ExternalExeExecutor.Execute(apppathx + "icatsn", " -rsn " + ((int)obj + 1).ToString());

                    fs = result.StandardOutput;
                    fs = Regex.Replace(fs, @"[^a-zA-Z0-9]", "");
                }

                //   Delay(500);
                p[(int)obj]++;
            }//while
if(scanjudge[(int)obj] == false)
            {
              //  MessageBox.Show("221");
               // textboxList["snbox" + ((int)obj + 1).ToString()].Text = "0";
                scanjudge[(int)obj] = true;
          /* if(scanjudge[(int)obj]==true)
                {
                    MessageBox.Show("TRUE");
                }*/
            
            }
          
           
                    }

        void Thread_Test2()
        {
          
            while (begin1 == 1)
            {
                Art.PCI2300_GetDeviceDI(hDevice2300_1[0], ref ParaDI);
                inputd["DI0"] = ParaDI.DI0; inputd["DI1"] = ParaDI.DI1; inputd["DI2"] = ParaDI.DI2; inputd["DI3"] = ParaDI.DI3; inputd["DI4"] = ParaDI.DI4;
                inputd["DI5"] = ParaDI.DI5; inputd["DI6"] = ParaDI.DI6; inputd["DI7"] = ParaDI.DI7; inputd["DI8"] = ParaDI.DI8; inputd["DI9"] = ParaDI.DI9;
                inputd["DI10"] = ParaDI.DI10; inputd["DI11"] = ParaDI.DI11; inputd["DI12"] = ParaDI.DI12; inputd["DI13"] = ParaDI.DI13; inputd["DI14"] = ParaDI.DI14; inputd["DI15"] = ParaDI.DI15;
                if (inputd["DI0" ] == 1)
                {
                    Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                    {
                        if (keyinok.IsEnabled == true)
                        {
                            MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                            args.RoutedEvent = Button.ClickEvent;
                            keyinok.RaiseEvent(args);
                        }

                    }));
                }


                Delay(50);

            } //while (begin1 == 1)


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
          //  if (niusbuse == false)//6009flase
           // {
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

        //    } //6009false
           












        }





    }
}
