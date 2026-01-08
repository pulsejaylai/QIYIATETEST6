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
    /// LEDM.xaml 的交互逻辑
    /// </summary>
    public partial class LEDM : Window
    {
        public LEDM()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            BitmapImage bitmapImage02 = new BitmapImage();
            bitmapImage02.BeginInit();
            bitmapImage02.UriSource = new Uri(@System.AppDomain.CurrentDomain.BaseDirectory + "\\" + "LEDDOC.jpg"); // BitmapImage.UriSource 必须在 BeginInit/EndInit 之间
            bitmapImage02.EndInit();
            image_1.Source = bitmapImage02;


        }
   
    
    
    }
}
