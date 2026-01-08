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
using System.Text.RegularExpressions;

namespace ATETEST
{
    /// <summary>
    /// Loadadj.xaml 的交互逻辑
    /// </summary>
    public partial class Loadadj : Window
    {
        public delegate void TransfloatfDelegate(float[] valuet);
        public event TransfloatfDelegate TransfloatfEvent;
        public Loadadj()
        {
            InitializeComponent();
        }
        Dictionary<string, System.Windows.Controls.Label> labelList = new Dictionary<string, System.Windows.Controls.Label>();
        Dictionary<string, ATETEST.BattaryProgress> BRList = new Dictionary<string, ATETEST.BattaryProgress>();
        static Art.PCI2300_PARA_DI ParaDI;   // 对应开关量输入的各通道
        static Art.PCI2300_PARA_DO ParaDO;   // 对应开关量输出的各通道
        Dictionary<string, byte> inputd = new Dictionary<string, byte>();

        bool endflag = true;
        private IntPtr[] hDevice2300_X;
        public IntPtr[] source1
        {
            set
            {
                hDevice2300_X = value;
            }
        }
        
        bool adjflag = true;
        
        
        float[] finalresult;
        
        private int trigs;
        public int Trigs
        {
            set
            {
                trigs = value;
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
        private string gpibstring;
        public string Gpibstring
        {
            set
            {
                gpibstring = value;
            }
        }

        private int measno;
        public int MeasNo
        {
            set
            {
                measno = value;
            }
        }
        
        private int ldtype;
        public int LDType
        {
            set
            {
                ldtype = value;
            }
        }
        private int[] ld_addr;
        public int[] LD_Addr
        {
            set
            {
                ld_addr = value;
            }
        }
        private string[] ld_ch;
        public string[] LD_CH
        {
            set
            {
                ld_ch = value;
            }
        }
        int[] laddr;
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
            bool addflag=true;
            UIElementCollection uiControls = this.rootGrid.Children;
            foreach (UIElement element in uiControls)
            {
                if (element is System.Windows.Controls.Label)
                {
                    System.Windows.Controls.Label textblockkBox = (element as System.Windows.Controls.Label);
                    string key1 = textblockkBox.Name;
                  //  MessageBox.Show(key1);
                    //string value = checkBox.Text;
                    labelList.Add(key1, (System.Windows.Controls.Label)(element));
                }
                if (element is ATETEST.BattaryProgress)
                {
                    ATETEST.BattaryProgress textblockkBox = (element as ATETEST.BattaryProgress);
                    string key1 = textblockkBox.Name;
                    //  MessageBox.Show(key1);
                    //string value = checkBox.Text;
                    BRList.Add(key1, (ATETEST.BattaryProgress)(element));
                }

            }//foreach
            for (int ix = 0; ix < measno; ix++)
            {
                BRList["BP"+(ix+1).ToString()].Fsize = 20;
                BRList["BP" + (ix + 1).ToString()].Visibility = Visibility.Visible; //MessageBox.Show(ld_ch[measno].ToString());
            }
            
            finalresult = new float[measno];
            inputd.Add("DI0", ParaDI.DI0); inputd.Add("DI1", ParaDI.DI1); inputd.Add("DI2", ParaDI.DI2); inputd.Add("DI3", ParaDI.DI3); inputd.Add("DI4", ParaDI.DI4);
            inputd.Add("DI5", ParaDI.DI5); inputd.Add("DI6", ParaDI.DI6); inputd.Add("DI7", ParaDI.DI7); inputd.Add("DI8", ParaDI.DI8); inputd.Add("DI9", ParaDI.DI9);
            inputd.Add("DI10", ParaDI.DI10); inputd.Add("DI11", ParaDI.DI11); inputd.Add("DI12", ParaDI.DI12); inputd.Add("DI13", ParaDI.DI13); inputd.Add("DI14", ParaDI.DI14);
            inputd.Add("DI15", ParaDI.DI15);
            Task.Run(() => Thread_Test());
            laddr = ld_addr.Distinct().ToArray();
          //  MessageBox.Show(laddr.Length.ToString());
            for (int ix = 0; ix < laddr.Length; ix++)
            {
                var j = ix;
                Task.Run(() => Thread_Test4(j)); 
            }


        }
        void Thread_Test()
        {
            int begin = 1;
            
            while (begin == 1)
            {
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    Art.PCI2300_GetDeviceDI(hDevice2300_X[0], ref ParaDI);
                    inputd["DI0"] = ParaDI.DI0; inputd["DI1"] = ParaDI.DI1; inputd["DI2"] = ParaDI.DI2; inputd["DI3"] = ParaDI.DI3; inputd["DI4"] = ParaDI.DI4;
                    inputd["DI5"] = ParaDI.DI5; inputd["DI6"] = ParaDI.DI6; inputd["DI7"] = ParaDI.DI7; inputd["DI8"] = ParaDI.DI8; inputd["DI9"] = ParaDI.DI9;
                    inputd["DI10"] = ParaDI.DI10; inputd["DI11"] = ParaDI.DI11; inputd["DI12"] = ParaDI.DI12; inputd["DI13"] = ParaDI.DI13; inputd["DI14"] = ParaDI.DI14; inputd["DI15"] = ParaDI.DI15;
                    if (inputd["DI" + trigs.ToString()] == 1)
                    {
                        begin = 0; adjflag = false; Delay(50); this.Close();

                    }



                }));//
                Delay(200);
          
            }//begin == 1
           /* MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
            args.RoutedEvent = Button.ClickEvent;
            button1.RaiseEvent(args);*/


        }//Thread_Test


        void Thread_Test4(int obj)
        {
            int retcount=0; endflag = false;
            byte[] buff = new byte[256];
            string resultbuf="";
            string[] tdata = new string[8];
            float judgeresult=-1.0f;
            //  MessageBox.Show(obj.ToString());
            while (adjflag == true)
            {
                
                try 
                { 
                Vi2.viWrite(laddr[obj], Encoding.UTF8.GetBytes(gpibstring), gpibstring.Length, out retcount);
                }
                catch
                {
                    MessageBox.Show("false");
                    
                }
                try
                {
                    Vi2.viRead(laddr[obj], buff, 256, out retcount); //resultbuf = new UTF8Encoding().GetString(buff); resultbuf = resultbuf.Substring(0, resultbuf.IndexOf("\r") - 1);
                }
                catch
                {
                   // MessageBox.Show("false");
                    resultbuf = "0 ,0 ,0 ,0 ,0 ,0 ,0 ,0 \r";
                }
              //  MessageBox.Show(retcount.ToString());
                if (retcount <= 0) { resultbuf = "0 ,0 ,0 ,0 ,0 ,0 ,0 ,0 \r";/* MessageBox.Show(resultbuf);*/ }
                if (retcount > 0) { resultbuf = new UTF8Encoding().GetString(buff); resultbuf = resultbuf.Substring(0, resultbuf.IndexOf("\r") - 1); }//MessageBox.Show(resultbuf);
                tdata = resultbuf.Split(',');
                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    for (int ix = 0; ix < measno; ix++)
                    {
                        if (ContainsNoLetters(ld_ch[ix]) == true)
                        {
                           judgeresult = float.Parse(tdata[int.Parse(ld_ch[ix]) - 1]);


                        }//true
                        if (ContainsNoLetters(ld_ch[ix]) == false)
                        {
                            string xtotal = tdata[int.Parse(ld_ch[ix].Substring(0, 1)) - 1];
                            string[] xtotal2;
                            xtotal2 = xtotal.Split(' ');
                            if (ld_ch[ix].IndexOf("A") != -1)
                            {
                                judgeresult = float.Parse(xtotal2[0]);
                            }//A
                            if (ld_ch[ix].IndexOf("B") != -1)
                            {
                                judgeresult = float.Parse(xtotal2[2]);
                            }//B


                        }//false

                        BRList["BP" + (ix + 1).ToString()].MeasValue = judgeresult;
                        if ((judgeresult - minvalue) > 0)
                        {
                            if ((judgeresult - minvalue) / (maxvalue - minvalue) < 1)
                            { BRList["BP" + (ix + 1).ToString()].ChargingProgress = ((judgeresult - minvalue) / (maxvalue - minvalue)) * 100; }
                            if ((judgeresult - minvalue) / (maxvalue - minvalue) >= 1)
                            { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 99; }
                        }
                        if ((judgeresult - minvalue) <= 0)
                        { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 0; }
                        if ((judgeresult > minvalue) && (judgeresult < maxvalue))
                        {
                            labelList["Result" + (ix + 1).ToString()].Content = "正常"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Green);
                        }
                        if (judgeresult >= maxvalue)
                        {
                            labelList["Result" + (ix + 1).ToString()].Content = "偏高"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Red);
                        }
                        if (judgeresult <= minvalue)
                        {
                            labelList["Result" + (ix + 1).ToString()].Content = "偏低"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Yellow);
                        }
                        finalresult[ix] = judgeresult;







                        /*  if (ldtype == 0)
                        {
                            if (ld_ch[ix] <= tdata.Length)
                            {
                                tdata[ld_ch[ix] - 1] = tdata[ld_ch[ix] - 1].Substring(0, tdata[ld_ch[ix] - 1].IndexOf(" "));
                                BRList["BP" + (ix + 1).ToString()].MeasValue = float.Parse(tdata[ld_ch[ix] - 1]);
                                if ((float.Parse(tdata[ld_ch[ix] - 1]) - minvalue) > 0)
                                {
                                    if ((float.Parse(tdata[ld_ch[ix] - 1]) - minvalue) / (maxvalue - minvalue) < 1)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = ((float.Parse(tdata[ld_ch[ix] - 1]) - minvalue) / (maxvalue - minvalue)) * 100; }
                                    if ((float.Parse(tdata[ld_ch[ix] - 1]) - minvalue) / (maxvalue - minvalue) >= 1)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 99; }
                                }
                                if ((float.Parse(tdata[ld_ch[ix] - 1]) - minvalue) <= 0)
                                { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 0; }
                                if ((float.Parse(tdata[ld_ch[ix] - 1]) > minvalue) && (float.Parse(tdata[ld_ch[ix] - 1]) < maxvalue))
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "正常"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Green);
                                }
                                if (float.Parse(tdata[ld_ch[ix] - 1]) >= maxvalue)
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "偏高"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Red);
                                }
                                if (float.Parse(tdata[ld_ch[ix] - 1]) <= minvalue)
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "偏低"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Yellow);
                                }
                                finalresult[ix] = float.Parse(tdata[ld_ch[ix] - 1]);

                            }//if (ld_ch[ix] <= tdata.Length) 
                            if ((ld_ch[ix] > tdata.Length) && ((ld_ch[ix] / tdata.Length) == obj))
                            {
                                int n = ld_ch[ix] % tdata.Length;
                                tdata[n - 1] = tdata[n - 1].Substring(0, tdata[n - 1].IndexOf(" "));
                                BRList["BP" + (ix + 1).ToString()].MeasValue = float.Parse(tdata[n - 1]);
                                if ((float.Parse(tdata[n - 1]) - minvalue) > 0)
                                {
                                    if ((float.Parse(tdata[n - 1]) - minvalue) / (maxvalue - minvalue) < 1)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = ((float.Parse(tdata[n - 1]) - minvalue) / (maxvalue - minvalue)) * 100; }
                                    if ((float.Parse(tdata[n - 1]) - minvalue) / (maxvalue - minvalue) >= 1)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 99; }
                                }
                                if ((float.Parse(tdata[n - 1]) - minvalue) <= 0)
                                { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 0; }
                                if ((float.Parse(tdata[n - 1]) > minvalue) && (float.Parse(tdata[n - 1]) < maxvalue))
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "正常"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Green);
                                }
                                if (float.Parse(tdata[ld_ch[ix] - 1]) >= maxvalue)
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "偏高"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Red);
                                }
                                if (float.Parse(tdata[n - 1]) <= minvalue)
                                {
                                    labelList["Result" + (ix + 1).ToString()].Content = "偏低"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Orange);
                                }
                                finalresult[ix] = float.Parse(tdata[n - 1]);


                            }//(ld_ch[ix] > tdata.Length)
                        }//ldtype==0
                     */
                        /*    if (ldtype == 1)
                            {
                                int resultchannl;
                                resultchannl = (ld_ch[ix] - 1) / 2; //MessageBox.Show(resultchannl.ToString());
                                string[] resulttdata;
                                resulttdata = tdata[resultchannl].Split(' ');
                                if ((ld_ch[ix] - 1) % 2 == 0)
                                {
                                    BRList["BP" + (ix + 1).ToString()].MeasValue = float.Parse(resulttdata[0]);
                                    if ((float.Parse(resulttdata[0]) - minvalue) > 0)
                                    {
                                        if ((float.Parse(resulttdata[0]) - minvalue) / (maxvalue - minvalue) < 1)
                                        { BRList["BP" + (ix + 1).ToString()].ChargingProgress = ((float.Parse(resulttdata[0]) - minvalue) / (maxvalue - minvalue)) * 100; }
                                        if ((float.Parse(resulttdata[0]) - minvalue) / (maxvalue - minvalue) >= 1)
                                        { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 99; }
                                    }
                                    if ((float.Parse(resulttdata[0]) - minvalue) <= 0)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 0; }
                                    if ((float.Parse(resulttdata[0]) > minvalue) && (float.Parse(resulttdata[0]) < maxvalue))
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "正常"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Green);
                                    }
                                    if (float.Parse(resulttdata[0]) >= maxvalue)
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "偏高"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Red);
                                    }
                                    if (float.Parse(resulttdata[0]) <= minvalue)
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "偏低"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Yellow);
                                    }
                                    finalresult[ix] = float.Parse(resulttdata[0]);


                                }//(ld_ch[ix] - 1) % 2 == 0

                                if ((ld_ch[ix] - 1) % 2 != 0)
                                {
                                    BRList["BP" + (ix + 1).ToString()].MeasValue = float.Parse(resulttdata[2]);
                                    if ((float.Parse(resulttdata[2]) - minvalue) > 0)
                                    {
                                        if ((float.Parse(resulttdata[2]) - minvalue) / (maxvalue - minvalue) < 1)
                                        { BRList["BP" + (ix + 1).ToString()].ChargingProgress = ((float.Parse(resulttdata[2]) - minvalue) / (maxvalue - minvalue)) * 100; }
                                        if ((float.Parse(resulttdata[2]) - minvalue) / (maxvalue - minvalue) >= 1)
                                        { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 99; }
                                    }
                                    if ((float.Parse(resulttdata[2]) - minvalue) <= 0)
                                    { BRList["BP" + (ix + 1).ToString()].ChargingProgress = 0; }
                                    if ((float.Parse(resulttdata[2]) > minvalue) && (float.Parse(resulttdata[2]) < maxvalue))
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "正常"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Green);
                                    }
                                    if (float.Parse(resulttdata[2]) >= maxvalue)
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "偏高"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Red);
                                    }
                                    if (float.Parse(resulttdata[2]) <= minvalue)
                                    {
                                        labelList["Result" + (ix + 1).ToString()].Content = "偏低"; labelList["Result" + (ix + 1).ToString()].Visibility = Visibility.Visible; labelList["Result" + (ix + 1).ToString()].Foreground = new SolidColorBrush(Colors.Yellow);
                                    }
                                    finalresult[ix] = float.Parse(resulttdata[2]);


                                }//(ld_ch[ix] - 1) % 2 != 0




                            }//ldtype==1

                            */



                    }//ix = 0; ix < measno; ix++



                }));//  Dispatcher.Invoke

                Delay(20);
            }// while (adjflag == true)
            endflag = true;


        }//Thread_Test4

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //  for (int ix = 0; ix < measno; ix++)
            adjflag = false;
   while(endflag==false)
            {
                Delay(100);
            }

            TransfloatfEvent(finalresult);
           // Delay(90);
            this.Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.Space))
            {
                
                    MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                    args.RoutedEvent = Button.ClickEvent;
                    button1.RaiseEvent(args);
                
            }
        }

        bool ContainsNoLetters(string input)
        {
            return !Regex.IsMatch(input, "[a-zA-Z]");
        }




    }
}
