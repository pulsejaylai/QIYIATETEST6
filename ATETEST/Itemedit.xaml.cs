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
    /// Itemedit.xaml 的交互逻辑
    /// </summary>
    public partial class Itemedit : Window
    {
        public Itemedit()
        {
            InitializeComponent();
        }
        private DataTable testsource;
        public DataTable dtvsource
        {
            set
            {
                testsource = value;
            }
        }

        private string testspecpath;
        public string testspecpath2
        {
            set
            {
                testspecpath = value;
            }
        }
        System.Text.Encoding codemethod2;
        DataRow dr;
        DataTable testsource2;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           /* testsource2 = new DataTable();
            //testsource2 = new DataTable();
            testsource2.Columns.Add("Time", System.Type.GetType("System.String"));
            testsource2.Columns.Add("Pass", System.Type.GetType("System.String"));
            testsource2.Columns.Add("Fail", System.Type.GetType("System.String"));
            testsource2.Columns.Add("Total", System.Type.GetType("System.String"));
            testsource2.Columns.Add("Rate", System.Type.GetType("System.String"));
            string tstr;
            for (int ix = 0; ix < 12; ix++)
            {
                tstr = (ix * 2).ToString() + ":00-" + ((ix * 2) + 2).ToString() + ":00";
                DataRow dr = testsource2.NewRow();
                dr[0] = tstr; //MessageBox.Show(testsepcdt.Rows[ix][1].ToString());
                testsource2.Rows.Add(dr);
            }*/
            testdt.ItemsSource = testsource.DefaultView;
            
            



        }

        /*  private void datagrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
          {
              ContextMenu menu1 = new ContextMenu();
              MenuItem menuitemFunc = new MenuItem();
              menuitemFunc.Header = "删除";
              menuitemFunc.Click += menuitemRow_Click;
              menu1.Items.Add(menuitemFunc);
              testdt.ContextMenu = menu1;
              menu1.StaysOpen = true;
          }
          void menuitemRow_Click(object sender, RoutedEventArgs e)
          {

          }*/
        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
         //  int xi2= testdt.CurrentCell.Column.DisplayIndex; MessageBox.Show(xi2.ToString());
            int xi = testdt.SelectedIndex; testsource.Rows[xi].Delete(); testsource.AcceptChanges();
           // MessageBox.Show(testsource.Rows.Count.ToString());
       for(int i=0;i< testsource.Rows.Count;i++)
            { testsource.Rows[i][0] = (i + 1).ToString(); }
            testsource.AcceptChanges();
        }

        private void MenuItem2_Click(object sender, RoutedEventArgs e)
        {
            int xi = testdt.SelectedIndex;
             dr = testsource.NewRow();
            for (int i = 0; i < testsource.Columns.Count; i++)
            {dr[i]= testsource.Rows[xi][i]; }
                testsource.Rows.InsertAt(dr, xi+1);                     
            for (int i = 0; i < testsource.Rows.Count; i++)
            { testsource.Rows[i][0] = (i + 1).ToString(); }
            testsource.AcceptChanges();
            
        }
        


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

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            StreamReader sr2;
            string specstr1="",s1;
            int specmark = 0,xi2=0,writeable=0;
            codemethod2 = TextEncodingType.GetType(testspecpath);
            FileStream fs = new FileStream(testspecpath, FileMode.Open, FileAccess.Read);
            
                sr2 = new StreamReader(fs, codemethod2);
                while (!sr2.EndOfStream)
                {
                     s1 = sr2.ReadLine();
                    if (s1.IndexOf("Test Start") != -1) { specmark = 1; }
                    if (s1.IndexOf("Test End") != -1) { specmark = 0; }
                   if((specmark== 0)||( s1.IndexOf("Test Start") != -1)) { specstr1 = specstr1 + s1 + "\r\n"; }
                    if ((s1.IndexOf("Test Start") == -1) && (specmark == 1))
                    {
                    writeable = writeable + 1;
                    if (writeable == 1)
                    {
                        string data2 = string.Empty;
                        //拼接行数据
                        for (xi2 = 0; xi2 < testsource.Rows.Count; xi2++)
                        {
                            for (int cNum1 = 0; cNum1 < testsource.Columns.Count; cNum1++)
                            {
                                data2 = data2 + testsource.Rows[xi2][testsource.Columns[cNum1].ColumnName].ToString() + "\t";
                              //  MessageBox.Show(data2);
                            }
                        specstr1 = specstr1 + data2 + "\r\n";// MessageBox.Show(specstr1);
                             data2 = "";
                        } 
                    }//writeable==1
                }



                }
            sr2.Close();fs.Close();
            File.SetAttributes(testspecpath, FileAttributes.Normal);
            System.IO.File.Delete(testspecpath);            
            FileStream Debuginfo = new FileStream(testspecpath, FileMode.Create, FileAccess.ReadWrite);
            StreamWriter sw4 = new StreamWriter(Debuginfo);
            sw4.Write(specstr1); sw4.Flush(); sw4.Close(); Debuginfo.Close();
          //  ImportToCSV(testsource,"d:\\1.csv");


        }







        public static void ImportToCSV(DataTable dt, string fileName)
        {
            FileStream fs = null;
            StreamWriter sw = null;
            try
            {
                fs = new FileStream(fileName, FileMode.Create, FileAccess.Write);
                sw = new StreamWriter(fs, Encoding.Default);
                string head = "";
                //拼接列头
                for (int cNum = 0; cNum < dt.Columns.Count; cNum++)
                {
                    head += dt.Columns[cNum].ColumnName + "\t";
                }
                //csv文件写入列头
                sw.WriteLine(head);
                string data = "";
                //csv写入数据
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string data2 = string.Empty;
                    //拼接行数据
                    for (int cNum1 = 0; cNum1 < dt.Columns.Count; cNum1++)
                    {
                        data2 = data2+ dt.Rows[i][dt.Columns[cNum1].ColumnName].ToString() + "\t";
                  
                    }
                    bool flag = data != data2;
                    if (flag)
                    {
                        sw.WriteLine(data2);
                    }
                    data = data2;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("导出csv失败！" + ex.Message);
                return;
            }
            finally
            {
                if (sw != null)
                {
                    sw.Close();
                }
                if (fs != null)
                {
                    fs.Close();
                }
                sw = null;
                fs = null;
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
        int newcolum = 1;
        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            int xi2 = testdt.CurrentCell.Column.DisplayIndex;
            
            testsource.Columns.Add("New"+ newcolum.ToString()).SetOrdinal(xi2); newcolum++;
          //  DataColumn
            for(int i=0;i< testsource.Rows.Count;i++)
            { testsource.Rows[i][xi2]="*"; }
            testdt.ItemsSource = null; testdt.ItemsSource = testsource.DefaultView;
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            int xi2 = testdt.CurrentCell.Column.DisplayIndex;

            testsource.Columns.Add("New" + newcolum.ToString()).SetOrdinal(xi2+1); newcolum++;
            //  DataColumn
            for (int i = 0; i < testsource.Rows.Count; i++)
            { testsource.Rows[i][xi2+1] = "*"; }
            testdt.ItemsSource = null; testdt.ItemsSource = testsource.DefaultView;
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            int xi = testdt.SelectedIndex;
            dr = testsource.NewRow();
            for (int i = 0; i < testsource.Columns.Count; i++)
            { dr[i] = testsource.Rows[xi][i]; }
            testsource.Rows.InsertAt(dr, xi);
            for (int i = 0; i < testsource.Rows.Count; i++)
            { testsource.Rows[i][0] = (i + 1).ToString(); }
            testsource.AcceptChanges();
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            int xi2 = testdt.CurrentCell.Column.DisplayIndex;
            // MessageBox.Show(xi2.ToString());
          string dname= testsource.Columns[xi2].ColumnName;
            testsource.Columns.Remove(dname);
            testdt.ItemsSource = null; testdt.ItemsSource = testsource.DefaultView;



        }
   
    
    }
}
