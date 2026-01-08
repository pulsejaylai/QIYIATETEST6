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

namespace ATETEST
{
    /// <summary>
    /// Deckey.xaml 的交互逻辑
    /// </summary>
    public partial class Deckey : Window
    {
        public Deckey()
        {
            InitializeComponent();
        }
        public delegate void TransfDelegate(String value);
        public delegate void TransintfDelegate(int valuet);
        public event TransfDelegate TransfEvent;
        public event TransintfDelegate TransintfEvent;
        private void keyinok_Click(object sender, RoutedEventArgs e)
        {
            TransfEvent(snbox.Password);
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            snbox.Focus();
        }
    }
}
