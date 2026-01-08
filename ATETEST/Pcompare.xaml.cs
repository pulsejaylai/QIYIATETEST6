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

namespace ATETEST
{
    /// <summary>
    /// Pcompare.xaml 的交互逻辑
    /// </summary>
   




    public partial class Pcompare : Window
    {
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;




        public Pcompare()
        {
            InitializeComponent();
        }
        [DllImport("DEC.dll", EntryPoint = "DES_Encrypt", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public static extern int Enc(IntPtr dec, IntPtr key, IntPtr enc);
        [DllImport("DEC.dll", EntryPoint = "DES_Decrypt", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        // public static extern int Dec(IntPtr enc, IntPtr key, IntPtr dec);
        public static extern int Dec([MarshalAs(UnmanagedType.LPStr)] string enc, [MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string dec);
        [DllImport("DEC.dll", EntryPoint = "DES_Encrypt_StrToStr", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public static extern IntPtr Enc_StrToStr(IntPtr enc, IntPtr keyword);
        [DllImport("DEC.dll", EntryPoint = "DES_Encrypt_StrToFile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Winapi)]
        public static extern int Enc_StrToFile(IntPtr enc, IntPtr keyword, IntPtr enc2);

        private DataTable comparesource;
        public DataTable Comparesource
        {
            set
            {
                comparesource = value;
            }
        }

        private string comparepath;
        public string Comparepath
        {
            set
            {
                comparepath = value;
            }
        }

        private string comparename;
        public string Comparename
        {
            set
            {
                comparename = value;
            }
        }
        DataTable psource=new DataTable();


        private void datagrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            //  MessageBox.Show("ff");
            string columnName = e.PropertyName;
            if (e.Column is DataGridBoundColumn &&
                (columnName.Contains(".") ||
                 columnName.Contains("\\") ||
                 columnName.Contains("/") ||
                 columnName.Contains("[") ||
                 columnName.Contains("]") ||
                 columnName.Contains("(") ||
                 columnName.Contains(")")))
            {

                DataGridBoundColumn dataGridBoundColumn = e.Column as DataGridBoundColumn;
                dataGridBoundColumn.Binding = new Binding("[" + e.PropertyName + "]");

            }
        }
        private void testdt_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            string columnName = e.Column.Header.ToString();

            if (e.Column is DataGridBoundColumn &&
                (columnName.Contains(".") ||
                 columnName.Contains("\\") ||
                 columnName.Contains("/") ||
                 columnName.Contains("[") ||
                 columnName.Contains("]") ||
                 columnName.Contains("(") ||
                 columnName.Contains(")")))
            {
                //MessageBox.Show((e.Column.GetCellContent(e.Row) as TextBlock).Text);
                DataGridBoundColumn dataGridBoundColumn = e.Column as DataGridBoundColumn;
                dataGridBoundColumn.Binding = new Binding("[" + e.Column.Header.ToString() + "]");

            }
        }

        private void testdt_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            string columnName = e.Column.Header.ToString();
            if (e.Column is DataGridBoundColumn &&
                (columnName.Contains(".") ||
                 columnName.Contains("\\") ||
                 columnName.Contains("/") ||
                 columnName.Contains("[") ||
                 columnName.Contains("]") ||
                 columnName.Contains("(") ||
                 columnName.Contains(")")))
            {
                //  MessageBox.Show((e.Column.GetCellContent(e.Row) as TextBlock).Text);
                DataGridBoundColumn dataGridBoundColumn = e.Column as DataGridBoundColumn;
                dataGridBoundColumn.Binding = new Binding("[" + e.Column.Header.ToString() + "]");

            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // MessageBox.Show(comparepath);MessageBox.Show(comparename);
          //  MessageBox.Show(comparepath + "\\" + comparename + ".asc");
            IntPtr ptrstr, ptrstr1, ptrstr2;
             ptrstr = Marshal.StringToHGlobalAnsi(comparepath+"\\"+comparename+".asc");
             ptrstr1 = Marshal.StringToHGlobalAnsi("qiyitest");
             ptrstr2 = Marshal.StringToHGlobalAnsi(comparepath + "\\" + "buf"+ ".ini");
            /*   ptrstr = Marshal.StringToHGlobalAnsi("D:\\work\\WPF_qiyiatetest\\E131.ini");
               ptrstr1 = Marshal.StringToHGlobalAnsi("qiyitest");
               ptrstr2 = Marshal.StringToHGlobalAnsi("D:\\work\\WPF_qiyiatetest\\E131.ini");*/
            //Dec(ptrstr, ptrstr1, ptrstr2);
            Dec(comparepath + "\\" + comparename + ".asc", "qiyitest", comparepath + "\\" + "buf" + ".ini");
            Encoding codemethod;
            codemethod = TextEncodingType.GetType(comparepath + "\\" + "buf" + ".ini");
            StreamReader sr2;
            string specstr2;
            string[] seq;
            int specitem = 0,specmark=0,specdtcount=0;
            using (FileStream fs = new FileStream(comparepath + "\\" + "buf" + ".ini", FileMode.Open, FileAccess.Read))
            {
                sr2 = new StreamReader(fs, codemethod);
                // while ((len = readRow(fs)) != -1)
                while (!sr2.EndOfStream)
                {
                    specstr2 = sr2.ReadLine();
                    if ((specstr2.IndexOf("SetHead") != -1) && (specstr2.IndexOf("End") == -1)) { specitem = 1; }
                    if (specstr2.IndexOf("SetHead End") != -1) { specitem = 0; }
                    if ((specstr2.IndexOf("Test Item") != -1) && (specitem == 1))
                    {
                        
                        int fx = 0;
                        seq = specstr2.Split('\t');
                        foreach (string azu in seq)
                        {
                            if (azu != "")
                            {
                                string fbuf = azu;
                                fbuf = fbuf.Replace("(", ""); fbuf = fbuf.Replace(")", ""); fbuf = fbuf.Replace("/", "");
                                // testsepcdt.Columns.Add(fbuf, System.Type.GetType("System.String"));
                                psource.Columns.Add(azu, System.Type.GetType("System.String"));

                                fx++;

                            }
                        }
                      
                    }//testitem
                        specdtcount = psource.Columns.Count;
                        if (specstr2.IndexOf("Test Start") != -1) { specmark = 1; }
                        if (specstr2.IndexOf("Test End") != -1) { specmark = 0; }
                        if ((specstr2.IndexOf("Test Start") == -1) && (specmark == 1))
                        {
                            //MessageBox.Show("Test Start");
                            int fx2 = 0;
                            DataRow dr = psource.NewRow();  seq = specstr2.Split('\t');
                            foreach (string azu in seq)
                            {
                                if (fx2 < specdtcount) { dr[fx2] = azu; /*MessageBox.Show(dr[fx2].ToString());*/ fx2++; }
                            }
                            psource.Rows.Add(dr); 
                        }










                    }//sr2

                sr2.Close();




            }//using
                actspec.ItemsSource = psource.DefaultView;
            customerspec.ItemsSource = comparesource.DefaultView;
            string result="OK";
            if((psource.Columns.Count!= comparesource.Columns.Count)||(psource.Rows.Count != comparesource.Rows.Count)) { result = "NG"; var row = actspec.GetRow(psource.Rows.Count-1); row.Background = Brushes.Gray; }
            if(result!="NG")
            {
              //  MessageBox.Show("22");
                for (int i = 0; i < psource.Rows.Count; i++)
                {
                    for (int i2 = 0; i2 < psource.Columns.Count; i2++)
                    {
                        if ((psource.Columns[i2].ColumnName.IndexOf("Command String") == -1)&&(psource.Columns[i2].ColumnName.IndexOf("Delay") == -1)&& (psource.Columns[i2].ColumnName.IndexOf("TimeOut") == -1))
                        {
                           // MessageBox.Show(psource.Rows[i][i2].ToString());
                            if (psource.Rows[i][i2].ToString()!= comparesource.Rows[i][i2].ToString())
                            {
                                    var row = actspec.GetRow(i); row.Background = Brushes.Gray;
                                     var cell = actspec.GetCell(i,i2); cell.Background = System.Windows.Media.Brushes.Red;
                                result = "NG";
                                // actspec.SelectedIndex = i;
                                /*     DataGridRow row = (DataGridRow)this.actspec.ItemContainerGenerator.ContainerFromIndex(i);
                                     if (!Window.GetWindow(actspec).IsVisible)
                                     {
                                         Window.GetWindow(actspec).Show();
                                     }
                                     actspec.UpdateLayout();
                                     DataGridCellsPresenter presenter = GetVisualChild<DataGridCellsPresenter>(row);
                                     DataGridCell cell = (DataGridCell)presenter.ItemContainerGenerator.ContainerFromIndex(1);
                                     cell.Background = new SolidColorBrush(Colors.Red);*/


                            }
                       
                        
                        
                        }

                    }//i2




                }//i



            }//result
            






            File.Delete(comparepath + "\\" + "buf" + ".ini");
            TransfEvent(result);
        }
    
    
    
    
    
    
    }
}
