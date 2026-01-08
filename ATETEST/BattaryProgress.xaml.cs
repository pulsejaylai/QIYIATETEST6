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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;

namespace ATETEST
{
    /// <summary>
    /// BattaryProgress.xaml 的交互逻辑
    /// </summary>
    public partial class BattaryProgress : UserControl
    {
        public BattaryProgress()
        {
            InitializeComponent();
        }
        
        private float _measvalue = 0;
        public float MeasValue
        {


            set
            {
                _measvalue = value;
                TextBlockProgress.Text = _measvalue.ToString(); 
            }
        }
        private float _fsize = 25;
        public float Fsize
        {


            set
            {
                _fsize = value;
                TextBlockProgress.FontSize = _fsize;
            }
        }


        [Description("电池是否在充电")]
        [Category("Simon Properties")]

        public bool IsOnCharge
        {
            get
            {
                if (Polygon_Charge.Visibility == Visibility.Visible)
                    return true;
                else
                    return false;
            }
            set
            {
                if (value == true)
                {
                    Polygon_Charge.Visibility = Visibility.Visible;
                }
                else
                {
                    Polygon_Charge.Visibility = Visibility.Hidden;
                }
            }
        }

        [Description("电池的充电百分比")]
        [Category("Simon Progress Properties")]
        public double ChargingProgress
        {
            get
            {
                return ChargingProgress;
            }
            set
            {
                //FF0000-FFFF00 红到黄 FFFF00-00FF00黄到绿
                /* if (((float)(value)/(_maxvalue-_minvalue))*100 <= 75)
                 {
                     //BatteryProgressBarBig.Foreground = new SolidColorBrush(Color.FromArgb(255, 255, Convert.ToByte(255 * (value / 75)), 0));
                     GS_0.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 225) * (((float)(value) / (_maxvalue - _minvalue)) * 100 / 75) + 225), 225);
                     GS_1.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 96) * (((float)(value) / (_maxvalue - _minvalue)) * 100 / 75) + 96), 96);
                     GS_2.Color = Color.FromArgb(192, 192, Convert.ToByte((192 - 0) * (((float)(value) / (_maxvalue - _minvalue)) * 100 / 75) + 0), 0);
                     GS_3.Color = Color.FromArgb(192, 128, Convert.ToByte((128 - 0) * (((float)(value) / (_maxvalue - _minvalue)) * 100 / 75) + 0), 0);
                 }
                 else
                 {
                     //BatteryProgressBarBig.Foreground = new SolidColorBrush(Color.FromArgb(255, Convert.ToByte(255 * ((100 - value) / 25)), 255, 0));
                     GS_0.Color = Color.FromArgb(192, Convert.ToByte(225 + (255 - 225) * ((100 - ((float)(value) / (_maxvalue - _minvalue)) * 100) / 25)), 205, 225);
                     GS_1.Color = Color.FromArgb(192, Convert.ToByte(96 + (255 - 96) * ((100 - ((float)(value) / (_maxvalue - _minvalue)) * 100) / 25)), 205, 96);
                     GS_2.Color = Color.FromArgb(192, Convert.ToByte(0 + (192 - 0) * ((100 - ((float)(value) / (_maxvalue - _minvalue)) * 100) / 25)), 102, 0);
                     GS_3.Color = Color.FromArgb(192, Convert.ToByte(0 + (128 - 0) * ((100 - ((float)(value) / (_maxvalue - _minvalue)) * 100) / 25)), 98, 0);
                 }*/
                if (value <= 20)
                {
                    //BatteryProgressBarBig.Foreground = new SolidColorBrush(Color.FromArgb(255, 255, Convert.ToByte(255 * (value / 75)), 0));
                    GS_0.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 225) * (value / 20) + 225), 225);
                    GS_1.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 96) * (value / 20) + 96), 96);
                    GS_2.Color = Color.FromArgb(192, 192, Convert.ToByte((192 - 0) * (value / 20) + 0), 0);
                    GS_3.Color = Color.FromArgb(192, 128, Convert.ToByte((128 - 0) * (value / 20) + 0), 0);
                }
                if ((value > 20) && (value < 80))
                {
                    //BatteryProgressBarBig.Foreground = new SolidColorBrush(Color.FromArgb(255, Convert.ToByte(255 * ((100 - value) / 25)), 255, 0));
                    GS_0.Color = Color.FromArgb(192, Convert.ToByte(225 + (255 - 225) * ((100 - value) / 80)), 255, 225);
                    GS_1.Color = Color.FromArgb(192, Convert.ToByte(96 + (255 - 96) * ((100 - value) / 80)), 255, 96);
                    GS_2.Color = Color.FromArgb(192, Convert.ToByte(0 + (192 - 0) * ((100 - value) / 80)), 192, 0);
                    GS_3.Color = Color.FromArgb(192, Convert.ToByte(0 + (128 - 0) * ((100 - value) / 80)), 128, 0);
                }
                if (value >= 80)
                {
                    //BatteryProgressBarBig.Foreground = new SolidColorBrush(Color.FromArgb(255, 255, Convert.ToByte(255 * (value / 75)), 0));
                    GS_0.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 225) * ((100 - value) / 20) + 225), 225);
                    GS_1.Color = Color.FromArgb(192, 255, Convert.ToByte((255 - 96) * ((100 - value) / 20) + 96), 96);
                    GS_2.Color = Color.FromArgb(192, 192, Convert.ToByte((192 - 0) * ((100 - value) / 20) + 0), 0);
                    GS_3.Color = Color.FromArgb(192, 128, Convert.ToByte((128 - 0) * ((100 - value) / 20) + 0), 0);
                }




                //if (value == 100)
                //    BatteryCapBig.Fill = new SolidColorBrush(Color.FromArgb(255, 0, 255, 0));
                //else
                //    BatteryCapBig.Fill = new SolidColorBrush(Color.FromArgb(255, 128, 128, 128));
                //  TextBlockProgress.Text = Convert.ToString(Convert.ToInt16(Math.Floor(value))) + "%";
                BatteryProgressBar.Value = value;
            }
        }






    }
}
