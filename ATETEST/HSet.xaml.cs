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
    /// HSet.xaml 的交互逻辑
    /// </summary>
    public partial class HSet : Window
    {
        public HSet()
        {
            InitializeComponent();
        }
        private string testspecpath;
        public string testspecpath3
        {
            set
            {
                testspecpath = value;
            }
        }
        System.Text.Encoding codemethod2;
        string specstr1 = "";
        DataTable loadtable = new DataTable("loaodconfigtable");
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            StreamReader sr2;
            string s1;
            string[] seq1;
            int loadmark = 0;
            codemethod2 = TextEncodingType.GetType(testspecpath);
            FileStream fs = new FileStream(testspecpath, FileMode.Open, FileAccess.Read);
            sr2 = new StreamReader(fs, codemethod2);

            while (!sr2.EndOfStream)
            {
                s1 = sr2.ReadLine();
                specstr1 = specstr1 + s1 + "\r\n";
                if (s1.IndexOf("Loader Set") != -1) { loadmark = 1; }
                if (s1.IndexOf("Loader SET End") != -1) { loadmark = 0; }
                if (s1.IndexOf("Loader(Mode)_Output_Number:") != -1)
                {
                    seq1 = s1.Split(':');loadno.Text = seq1[1];
               
                }//Loader(Mode)_Output_Number:
                if (s1.IndexOf("Test Number:") != -1)
                {
                    seq1 = s1.Split(':'); uutno.Text = seq1[1];
                    for (int i = 0; i < int.Parse(uutno.Text); i++)
                    {
                        loadtable.Columns.Add("UUT" + (i + 1).ToString(), System.Type.GetType("System.String"));
                    }// for(int i=0;i<int.Parse(uutno.Text);i++)
                }//Test Number:

                if ((s1.IndexOf("Loader Set") == -1) && (loadmark == 1))
                    {
                    seq1 = s1.Split('\t');
                    DataRow dr = loadtable.NewRow();                  
                    for (int i = 0; i < int.Parse(uutno.Text); i++)
                    {
                        dr[i] = seq1[i];
                    }
                    loadtable.Rows.Add(dr);
               
                }// if ((s1.IndexOf("Loader Set") == -1) && (loadmark == 1)



            }//while (!sr2.EndOfStream)

            sr2.Close(); fs.Close();




            dataGridViewLD.ItemsSource = loadtable.DefaultView;

        }

        private void Input_Click(object sender, RoutedEventArgs e)
        {
            string[] seq;
            StringBuilder temps = new StringBuilder(specstr1);
            seq = specstr1.Split('\n');
            int len1=specstr1.IndexOf("Loader Set"),len2= specstr1.IndexOf("Loader SET End");           
            string laods = specstr1.Substring(len1+12,len2-len1-12),nstr="",data2="",strx;
            for (int xi2 = 0; xi2 < loadtable.Rows.Count; xi2++)
            {
                for (int cNum1 = 0; cNum1 < loadtable.Columns.Count; cNum1++)
                {
                    data2 = data2 + loadtable.Rows[xi2][loadtable.Columns[cNum1].ColumnName].ToString() + "\t";
                    //  MessageBox.Show(data2);
                }
                nstr = nstr + data2 + "\r\n";// MessageBox.Show(specstr1);
                data2 = "";
            }
            // MessageBox.Show(nstr);
           // MessageBox.Show(laods);
            temps.Replace(laods, nstr);//load
           
             for(int i=0;i<seq.Length;i++)
            {
                if(seq[i].IndexOf("Test Number") != -1) {len2= seq[i].Length; break; }
            }
            len1 = specstr1.IndexOf("Test Number");laods = specstr1.Substring(len1, len2-1);//MessageBox.Show(laods);
            nstr = "Test Number:"+uutno.Text; temps.Replace(laods, nstr);

            for (int i = 0; i < seq.Length; i++)
            {
                if (seq[i].IndexOf("Loader(Mode)_Output_Number") != -1) { len2 = seq[i].Length; break; }
            }
            len1 = specstr1.IndexOf("Loader(Mode)_Output_Number"); laods = specstr1.Substring(len1, len2 - 1);
            nstr = "Loader(Mode)_Output_Number:" + loadno.Text;  temps.Replace(laods, nstr);

            //len1 = specstr1.IndexOf("Loader(Mode)_Output_Number"); laods = specstr1.Substring(len1, 13);//MessageBox.Show(laods);
            //nstr = "Test Number:" + loadno.Text; temps.Replace(laods, nstr, len1, nstr.Length);


            specstr1 = temps.ToString();
         
            File.SetAttributes(testspecpath, FileAttributes.Normal);
            System.IO.File.Delete(testspecpath);
            FileStream Debuginfo = new FileStream(testspecpath, FileMode.Create, FileAccess.ReadWrite);
            StreamWriter sw4 = new StreamWriter(Debuginfo);
            sw4.Write(specstr1); sw4.Flush(); sw4.Close(); Debuginfo.Close();

            //MessageBox.Show(laods);
        }

        private void loadno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.Enter))
            {
                loadtable = new DataTable();
                if ((int.Parse(uutno.Text) > 0)&&(int.Parse(loadno.Text) > 0))

                {
                    for (int i = 0; i < int.Parse(uutno.Text); i++)
                    {
                        loadtable.Columns.Add("UUT" + (i + 1).ToString(), System.Type.GetType("System.String"));
                    }
                    for (int i = 0; i < int.Parse(loadno.Text); i++)
                    {
                        DataRow dr = loadtable.NewRow();
                        for (int i2 = 0; i2 < int.Parse(uutno.Text); i2++)
                        {
                            dr[i2] = "";
                        }
                        loadtable.Rows.Add(dr);
                    }

                }//((int.Parse(uutno.Text) > 0)&&(int.Parse(loadno.Text) > 0))

             
                dataGridViewLD.ItemsSource = loadtable.DefaultView; // MessageBox.Show("66");
           
            
            }// if (e.KeyboardDevice.IsKeyDown(Key.Enter))


        }

        private void uutno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyboardDevice.IsKeyDown(Key.Enter))
            {
                loadtable = new DataTable();
                if ((int.Parse(uutno.Text) > 0) && (int.Parse(loadno.Text) > 0))

                {
                    for (int i = 0; i < int.Parse(uutno.Text); i++)
                    {
                        loadtable.Columns.Add("UUT" + (i + 1).ToString(), System.Type.GetType("System.String"));
                    }
                    for (int i = 0; i < int.Parse(loadno.Text); i++)
                    {
                        DataRow dr = loadtable.NewRow();
                        for (int i2 = 0; i2 < int.Parse(uutno.Text); i2++)
                        {
                            dr[i2] = "";
                        }
                        loadtable.Rows.Add(dr);
                    }

                }//((int.Parse(uutno.Text) > 0)&&(int.Parse(loadno.Text) > 0))


            //    dataGridViewLD.ItemsSource = loadtable.DefaultView; // MessageBox.Show("66");


            }// if (e.KeyboardDevice.IsKeyDown(Key.Enter))

        }
   
    
    
    
    
    }
}
