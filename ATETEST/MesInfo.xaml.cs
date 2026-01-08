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
using System.Threading.Tasks;
using System.Diagnostics;

namespace ATETEST
{
    /// <summary>
    /// MesInfo.xaml 的交互逻辑
    /// </summary>
    public partial class MesInfo : Window
    {
        public MesInfo()
        {
            InitializeComponent();
        }
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;
        private string testspecpath;
        public string testspecpath4
        {
            set
            {
                testspecpath = value;
            }
        }

        private string apppath;
        public string Apppath
        {
            set
            {
                apppath = value;
            }
        }
        System.Text.Encoding codemethod2;

        public class IPType
        {
            public string ID { get; set; }
            public string add { get; set; }
        }



        [DllImport("kernel32")]
        private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);
        //声明INI文件的读操作函数 GetPrivateProfileString()
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);

        public static string ReadIniString2(string section, string key, string path)
        {
            int buffer = 6000;
            StringBuilder temp = new StringBuilder(buffer);
            GetPrivateProfileString(section, key, "", temp, buffer, path);
            return temp.ToString();
        }

        public static void WriteIniString2(string section, string key, string val, string path)
        {
            WritePrivateProfileString(section, key, val, path);
        }

        private void MesOk_Click(object sender, RoutedEventArgs e)
        {
            WriteIniString2("MesInfo", "EMP", Empleerno.Text, apppath + "\\" + "MesInfo.ini");
            WriteIniString2("MesInfo", "Station", Station.Text, apppath + "\\" + "MesInfo.ini");
            WriteIniString2("MesInfo", "Res", LineNo.Text, apppath + "\\" + "MesInfo.ini");
            WriteIniString2("MesInfo", "Equipment", EquipmentNo.Text, apppath + "\\" + "MesInfo.ini");
            WriteIniString2("MesInfo", "Fixture", FixturetNo.Text, apppath + "\\" + "MesInfo.ini");
            WriteIniString2("MesInfo", "WorkOrder", WorkOrderNo.Text, apppath + "\\" + "MesInfo.ini");
           // MessageBox.Show(Serveradd.SelectedValue.ToString());
            WriteIniString2("MesInfo", "ServerIP", Serveradd.SelectedValue.ToString(), apppath + "\\" + "MesInfo.ini");
            string tt = Empleerno.Text + ";" + Station.Text + ";" + LineNo.Text + ";" + EquipmentNo.Text + ";" + FixturetNo.Text + ";" + WorkOrderNo.Text + ";" + Serveradd.SelectedValue.ToString();
            TransfEvent(tt);

            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            List<IPType> list = new List<IPType>();
            list.Add(new IPType { ID = "China_DG_QIYI", add = "192.168.0.204:88" });
            list.Add(new IPType { ID = "Vietnam_KA_QIYI", add = "192.168.0.227" });
            Serveradd.ItemsSource = list;
            if (!File.Exists(apppath + "\\" + "MesInfo.ini"))
            {
                FileStream date_no;
                date_no = new FileStream(apppath + "\\" + "MesInfo.ini", FileMode.Create);
                date_no.Close();
                WriteIniString2("MesInfo", "EMP", "001", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "Station", "半成品ATE", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "Res", "line01", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "Equipment", "", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "Fixture", "", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "WorkOrder", "", apppath + "\\" + "MesInfo.ini");
                WriteIniString2("MesInfo", "ServerIP", "192.168.0.204:88", apppath + "\\" + "MesInfo.ini");
                Empleerno.Text = ReadIniString2("MesInfo", "EMP", apppath + "\\" + "MesInfo.ini");
                Station.Text = ReadIniString2("MesInfo", "Station", apppath + "\\" + "MesInfo.ini");
                LineNo.Text = ReadIniString2("MesInfo", "Res", apppath + "\\" + "MesInfo.ini");
                EquipmentNo.Text = ReadIniString2("MesInfo", "Equipment", apppath + "\\" + "MesInfo.ini");
                FixturetNo.Text = ReadIniString2("MesInfo", "Fixture", apppath + "\\" + "MesInfo.ini");
                WorkOrderNo.Text = ReadIniString2("MesInfo", "WorkOrder", apppath + "\\" + "MesInfo.ini");
                string xip = ReadIniString2("MesInfo", "ServerIP", apppath + "\\" + "MesInfo.ini");
                int xx = 0;
                xx = list.FindIndex(delegate (IPType user) { return user.add == xip.ToString(); });
                int index = Serveradd.Items.IndexOf(list[xx]);
                // MessageBox.Show(list[1].add.ToString());
                Serveradd.SelectedIndex = index;
            }
            else
            {
                Empleerno.Text = ReadIniString2("MesInfo", "EMP", apppath + "\\" + "MesInfo.ini");
                Station.Text= ReadIniString2("MesInfo", "Station", apppath + "\\" + "MesInfo.ini");
                LineNo.Text= ReadIniString2("MesInfo", "Res", apppath + "\\" + "MesInfo.ini");
                EquipmentNo.Text= ReadIniString2("MesInfo", "Equipment", apppath + "\\" + "MesInfo.ini");
                FixturetNo.Text= ReadIniString2("MesInfo", "Fixture", apppath + "\\" + "MesInfo.ini");          
                WorkOrderNo.Text= ReadIniString2("MesInfo", "WorkOrder", apppath + "\\" + "MesInfo.ini");
             string xip=   ReadIniString2("MesInfo", "ServerIP", apppath + "\\" + "MesInfo.ini");
                int xx = 0;
                xx = list.FindIndex(delegate (IPType user) { return user.add == xip.ToString(); });
              int  index = Serveradd.Items.IndexOf(list[xx]);
                // MessageBox.Show(list[1].add.ToString());
                Serveradd.SelectedIndex = index;

            }
       
       
        }
   
    
    }
}
