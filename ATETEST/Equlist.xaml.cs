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
using System.ComponentModel;
namespace ATETEST
{
    /// <summary>
    /// Equlist.xaml 的交互逻辑
    /// </summary>
    public class Model
    {
        public string Equ { get; set; }
    }

   



    public partial class Equlist : Window
    {
        public Equlist()
        {
            InitializeComponent();
        }
        private int visasource2;
        public int VISASOURCE2
        {
            set
            {
                visasource2 = value;
            }
        }
        string[] seq;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            int equsource, retcount;
            byte[] buffer = new byte[256];
            string s2 = "*IDN?\r\n", result;
            string equipment;

            equipment = Vi2.VIEQULIST(visasource2);
            seq = equipment.Split(',');
           // this.listequ.ItemsSource = GetEqu();

            BindingList<HostList> s = new BindingList<HostList>();
            for (int i = 0; i < seq.Length; i++)
            {
                s.Add(new HostList { equadd = seq[i], equname = "" });

            }

            equview.ItemsSource = s;
            for (int i = 0; i < seq.Length; i++)
            {
                if (seq[i].IndexOf("GPIB") != -1)
                {
                    result = "";
                    Vi2.viOpen(visasource2, seq[i], 0, 0, out equsource);
                    Vi2.viWrite(equsource, Encoding.UTF8.GetBytes(s2), s2.Length, out retcount); Vi2.viRead(equsource, buffer, 256, out retcount);
                    if (retcount > 2)
                    {
                        result = new UTF8Encoding().GetString(buffer); result = result.Substring(0, retcount);
                        //MessageBox.Show(result);
                        HostList li = equview.Items[i] as HostList;
                        li.equname = "";
                        li.equname = result;
                    }
                }
            }
        }


        private List<Model> GetEqu()
        {
            List<Model> list1 = new List<Model>();
            for (int i = 0; i < seq.Length; i++)
            {
                list1.Add(new Model() { Equ = seq[i] });
            }
            return list1;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            string address= (sender as ListBox).SelectedItem.ToString();
            int equsource,retcount;
            byte[] buffer = new byte[256];
            string s2 = "IDN?\r\n", result;
            Vi2.viOpen(visasource2, address, 0, 0, out equsource);
            Vi2.viWrite(equsource, Encoding.UTF8.GetBytes(s2), s2.Length, out retcount); Vi2.viRead(equsource, buffer, 256, out retcount);
            result = new UTF8Encoding().GetString(buffer);
            MessageBox.Show(result);
            // ListBoxItem lbi = ((sender as ListBox).SelectedItem as ListBoxItem);

        }


        class HostList : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;
            private string _equadd;
            public string equadd
            {
                get { return _equadd; }
                set
                {
                    _equadd = value;
                    if (PropertyChanged != null)
                    {
                        PropertyChanged(this, new PropertyChangedEventArgs("equadd"));
                    }
                }
            }
            private string _equname;
            public string equname
            {
                get { return _equname; }
                set
                {
                    _equname = value;
                    if (PropertyChanged != null)
                    {
                        PropertyChanged(this, new PropertyChangedEventArgs("equname"));
                    }
                }
            }


        }












    }
}
