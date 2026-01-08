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
    /// MesBox1.xaml 的交互逻辑
    /// </summary>
    public partial class MesBox1 : Window
    {
        public MesBox1()
        {
            InitializeComponent();
        }
        static Art.PCI2300_PARA_DI ParaDI;   // 对应开关量输入的各通道
        static Art.PCI2300_PARA_DO ParaDO;   // 对应开关量输出的各通道
        Dictionary<string, byte> inputd = new Dictionary<string, byte>();

        bool endflag = true;
        private IntPtr[] hDevice2300_X;
        public IntPtr[] source12
        {
            set
            {
                hDevice2300_X = value;
            }
        }
        private string messtring;
        public string Messtring
        {
            set
            {
                messtring = value;
            }
        }

        private int trigs;
        public int Trigs1
        {
            set
            {
                trigs = value;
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Mes.Content = messtring;
            inputd.Add("DI0", ParaDI.DI0); inputd.Add("DI1", ParaDI.DI1); inputd.Add("DI2", ParaDI.DI2); inputd.Add("DI3", ParaDI.DI3); inputd.Add("DI4", ParaDI.DI4);
            inputd.Add("DI5", ParaDI.DI5); inputd.Add("DI6", ParaDI.DI6); inputd.Add("DI7", ParaDI.DI7); inputd.Add("DI8", ParaDI.DI8); inputd.Add("DI9", ParaDI.DI9);
            inputd.Add("DI10", ParaDI.DI10); inputd.Add("DI11", ParaDI.DI11); inputd.Add("DI12", ParaDI.DI12); inputd.Add("DI13", ParaDI.DI13); inputd.Add("DI14", ParaDI.DI14);
            inputd.Add("DI15", ParaDI.DI15);
            Task.Run(() => Thread_Test());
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
                        begin = 0;
                         MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                         args.RoutedEvent = Button.ClickEvent;
                         button1.RaiseEvent(args);
                       // MessageBox.Show("OK");
                    }



                }));//
                Delay(50);
            }//begin == 1
        //    MessageBox.Show("OK");


        }//Thread_Test

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyboardDevice.IsKeyDown(Key.Space))|| (e.KeyboardDevice.IsKeyDown(Key.Enter)))
            {
              //  begin = 0;
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                button1.RaiseEvent(args);
            }

        }
    
    
    }
}
