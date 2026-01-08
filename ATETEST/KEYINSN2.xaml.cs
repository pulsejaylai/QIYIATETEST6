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
    /// KEYINSN2.xaml 的交互逻辑
    /// </summary>
    public partial class KEYINSN2 : Window
    {
        public KEYINSN2()
        {
            InitializeComponent();
        }
        Dictionary<string, System.Windows.Controls.TextBox> textboxList = new Dictionary<string, System.Windows.Controls.TextBox>();
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;

        static string[] pm3sucessstr2 = new string[4];
        static string pm3errstr, pm3sucessstr;
        static int[] scanno = new int[4];
        static bool[] scanjudge = new bool[4];
        Thread thread1;
        Thread[] thread_snkeyin = new Thread[4];
        private bool iscan;

        public bool Iscan
        {
            set
            {
                iscan = value;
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





        string apppathx = System.AppDomain.CurrentDomain.BaseDirectory;

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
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

            if (iscan == true)
            {
                Task.Run(() => Thread_Test2());
                for (int ixx = 0; ixx < iscanno; ixx++)

                {
                    thread_snkeyin[ixx] = new Thread(new ParameterizedThreadStart(Thread_Test));
                    thread_snkeyin[ixx].IsBackground = true;
                    thread_snkeyin[ixx].SetApartmentState(ApartmentState.STA);
                    thread_snkeyin[ixx].Start(ixx);
                }

            }




        }

        private void keyinok_Click(object sender, RoutedEventArgs e)
        {
            if (iscan == true)
            {
                // MessageBox.Show("111");
                //  if (snbox1.Text.Length == iscanleng)
                // { TransfEvent(snbox1.Text); }
                string sncoent = "";

                for (int ixx = 0; ixx < iscanno; ixx++)
                { sncoent = sncoent + textboxList["snbox" + (ixx + 1).ToString()].Text + ","; }
                sncoent = sncoent.Substring(0, sncoent.Length - 1);
                TransfEvent(sncoent);
            }//iscan == true



            this.Close();
        }

        void Thread_Test2()
        {
            bool buttionj = false;
            while (buttionj == false)
            {
                buttionj = true;
                for (int ixx = 0; ixx < iscanno; ixx++)
                {
                    if (scanjudge[ixx] == false) { buttionj = false; }
                }


               // Delay(5);
            }//while
             //  MessageBox.Show("OK");
            Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
            {
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                keyinok.RaiseEvent(args);
            }));

        }


        void Thread_Test(object obj)
        {

            string fs = "";
            var result = ExternalExeExecutor.Execute(apppathx + "icatsn", " -rsn " + ((int)obj + 1).ToString());

            fs = result.StandardOutput;//MessageBox.Show(fs.Length.ToString());
                                       // if (fs.Length == iscanleng)
                                       // { fs = fs.Substring(0, iscanleng); }

            //   MessageBox.Show(fs.Length.ToString());
            while (scanjudge[(int)obj] == false)
            {

                Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
                {
                    // MessageBox.Show(pm3sucessstr);
                    // snbox1.Text = fs;
                    textboxList["snbox" + ((int)obj + 1).ToString()].Text = fs;
                    // MessageBox.Show(iscanleng.ToString());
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

                }

             //   Delay(500);

            }//while

        }








    }
}
