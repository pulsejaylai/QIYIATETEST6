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
    /// KEYINSN.xaml 的交互逻辑
    /// </summary>
    public partial class KEYINSN : Window
    {
        public KEYINSN()
        {
            InitializeComponent();
        }
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;

        static string pm3sucessstr;
        static string pm3errstr;
        Thread thread1;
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

        private bool barjudge;
        public bool Barjudge
        {
            set
            {
                barjudge = value;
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
            snbox.Focus();
      if(iscan==true)
            {
                thread1 = new Thread(Thread_Test);
                thread1.IsBackground = true;
                thread1.Start();
            }
        }

        private void keyinok_Click(object sender, RoutedEventArgs e)
        {
            if (iscan == false)
            {
                if (barjudge == true)
                {
                    if (snbox.Text.Length == iscanleng)
                    { TransfEvent(snbox.Text); }
                    else { MessageBox.Show("BarCode Length: "+ snbox.Text.Length.ToString()+"Spec Length: "+ iscanleng.ToString()); }
                }
                if (barjudge == false)
                {
                    if (snbox.Text.Length != 0)
                    { TransfEvent(snbox.Text); }

                }

            }//iscan == false

            if (iscan == true)
            {
              //  MessageBox.Show("111");
                if (snbox.Text.Length == iscanleng)
                { TransfEvent(snbox.Text); }
            }



            this.Close();
        }

        private void snbox_KeyDown(object sender, KeyEventArgs e)
        {
           
            if (e.KeyboardDevice.IsKeyDown(Key.Enter))
            {
                MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                args.RoutedEvent = Button.ClickEvent;
                keyinok.RaiseEvent(args);
            }
        
        
       
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
             if (snbox.Text.Length == 0) { TransfEvent("0000"); }
          //  TransfEvent("0000");
        }

        void Thread_Test()
        {

            string fs = "";
            var result = ExternalExeExecutor.Execute(apppathx + "icatsn", " -rsn");

            fs = result.StandardOutput;
           // fs = pm3sucessstr;
          while(fs.Length< iscanleng)
            {
                result = ExternalExeExecutor.Execute(apppathx + "icatsn", " -rsn");

                fs = result.StandardOutput;

                Delay(10);
            }
            
            
            
            if (fs.Length >= iscanleng)
            { fs = fs.Substring(0, iscanleng); }
          
          //   MessageBox.Show(fs.Length.ToString());
             Dispatcher.Invoke(DispatcherPriority.Normal, new Action(delegate
             {
                // MessageBox.Show(pm3sucessstr);
                 snbox.Text = fs;
                 if (snbox.Text.Length == iscanleng)
                 {
                     MouseButtonEventArgs args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left);
                     args.RoutedEvent = Button.ClickEvent;
                     keyinok.RaiseEvent(args);
                 }


             }));


        }




        public class Command
        {
            private const int _ReadSize = 1024;
            private Process _CMD;//cmd进程
            private Encoding _OutEncoding;//输出字符编码
            private Stream _OutStream;//基础输出流
            private Stream _ErrorStream;//错误输出流
            public event Action<string> Output;//输出事件
            public event Action<string> Error;//错误事件
            public event Action Exited;//退出事件
            private bool _Run;//循环控制
            private byte[] _TempBuffer;//临时缓冲
            private byte[] _ReadBuffer;//读取缓存区

            private byte[] _ETempBuffer;//临时缓冲
            private byte[] _ErrorBuffer;//错误读取缓存区
            public Command()
            {
                _CMD = new Process();
                _CMD.StartInfo.FileName = "c:\\windows\\system32\\cmd.exe";
                _CMD.StartInfo.UseShellExecute = false;//是否使用操作系统shell启动
                _CMD.StartInfo.RedirectStandardInput = true;//接受来自调用程序的输入信息
                _CMD.StartInfo.RedirectStandardOutput = true;//由调用程序获取输出信息
                _CMD.StartInfo.RedirectStandardError = true;//重定向标准错误输出
                _CMD.StartInfo.CreateNoWindow = true;//不显示程序窗口
                _CMD.Exited += _CMD_Exited;
                _ReadBuffer = new byte[_ReadSize];
                _ErrorBuffer = new byte[_ReadSize];
                ReStart();
            }

            /// <summary>
            /// 停止使用，关闭进程和循环线程
            /// </summary>
            public void Stop()
            {
                _Run = false;
                _CMD.Close();
            }


            /// <summary>
            /// 重新启用
            /// </summary>
            public void ReStart()
            {
                Stop();
                _CMD.Start();
                _OutEncoding = _CMD.StandardOutput.CurrentEncoding;
                _OutStream = _CMD.StandardOutput.BaseStream;
                _ErrorStream = _CMD.StandardError.BaseStream;
                _Run = true;
                _CMD.StandardInput.AutoFlush = true;
                ReadResult();
                ErrorResult();
            }

            //退出事件
            private void _CMD_Exited(object sender, EventArgs e)
            {
                Exited?.Invoke();
            }

            /// <summary>
            /// 执行cmd命令
            /// </summary>
            /// <param name="cmd">需要执行的命令</param>
            public void RunCMD(string cmd)
            {

                if (!_Run)
                {
                    if (cmd.Trim().Equals("/restart", StringComparison.CurrentCultureIgnoreCase))
                    {
                        ReStart();
                    }
                    return;
                }
                if (_CMD.HasExited)
                {
                    Stop();
                    return;
                }
                _CMD.StandardInput.WriteLine(cmd);
            }



            //异步读取输出结果
            private void ReadResult()
            {
                if (!_Run)
                {
                    return;
                }
                _OutStream.BeginRead(_ReadBuffer, 0, _ReadSize, ReadEnd, null);
            }

            //一次异步读取结束
            private void ReadEnd(IAsyncResult ar)
            {
                int count = _OutStream.EndRead(ar);

                if (count < 1)
                {
                    if (_CMD.HasExited)
                    {
                        Stop();
                    }
                    return;
                }

                if (_TempBuffer == null)
                {
                    _TempBuffer = new byte[count];
                    Buffer.BlockCopy(_ReadBuffer, 0, _TempBuffer, 0, count);
                }
                else
                {
                    byte[] buff = _TempBuffer;
                    _TempBuffer = new byte[buff.Length + count];
                    Buffer.BlockCopy(buff, 0, _TempBuffer, 0, buff.Length);
                    Buffer.BlockCopy(_ReadBuffer, 0, _TempBuffer, buff.Length, count);
                }

                if (count < _ReadSize)
                {
                    string str = _OutEncoding.GetString(_TempBuffer);
                    //   MessageBox.Show(str);
                  //  pm3sucessstr = str;
                    Output?.Invoke(str);
                    _TempBuffer = null;
                }

                ReadResult();
            }


            //异步读取错误输出
            private void ErrorResult()
            {
                if (!_Run)
                {
                    return;
                }
                _ErrorStream.BeginRead(_ErrorBuffer, 0, _ReadSize, ErrorCallback, null);
            }

            private void ErrorCallback(IAsyncResult ar)
            {
                int count = _ErrorStream.EndRead(ar);

                if (count < 1)
                {
                    if (_CMD.HasExited)
                    {
                        Stop();
                    }
                    return;
                }

                if (_ETempBuffer == null)
                {
                    _ETempBuffer = new byte[count];
                    Buffer.BlockCopy(_ErrorBuffer, 0, _ETempBuffer, 0, count);
                }
                else
                {
                    byte[] buff = _ETempBuffer;
                    _ETempBuffer = new byte[buff.Length + count];
                    Buffer.BlockCopy(buff, 0, _ETempBuffer, 0, buff.Length);
                    Buffer.BlockCopy(_ErrorBuffer, 0, _ETempBuffer, buff.Length, count);
                }

                if (count < _ReadSize)
                {
                    string str = _OutEncoding.GetString(_ETempBuffer);
                    //  MessageBox.Show(str);
                    // pm3errstr = str;
                    Error?.Invoke(str);
                    _ETempBuffer = null;
                }

                ErrorResult();
            }

            ~Command()
            {
                _Run = false;
                _CMD?.Close();
                _CMD?.Dispose();
            }

        }


        private static void Command_Output(string msg)
        {
            // MessageBox.Show(msg);
            pm3sucessstr = msg;
        }

        private static void Command_Errput(string msg)
        {
            // MessageBox.Show(msg);
            pm3errstr = msg;
        }




    }
}
