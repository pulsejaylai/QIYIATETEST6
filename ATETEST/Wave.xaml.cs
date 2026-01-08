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
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using System.ComponentModel;
using System.Threading;
using System.IO;
using System.Data;

namespace ATETEST
{
    /// <summary>
    /// Wave.xaml 的交互逻辑
    /// </summary>
    public partial class Wave : Window
    {
        public Wave()
        {
            InitializeComponent();
        }
        DataTable[] dataTable = null;
        private int testnumber;
        public int testq
        {
            set
            {
                testnumber = value;
            }
        }

        private short[] channl1data;
        public short[] channltest1data
        {
            set
            {
                channl1data = value;
            }
        }
        private short[] channl2data;
        public short[] channltest2data
        {
            set
            {
                channl2data = value;
            }
        }
        private short[] channl3data;
        public short[] channltest3data
        {
            set
            {
                channl3data = value;
            }
        }

        private short[] channl4data;
        public short[] channltest4data
        {
            set
            {
                channl4data = value;
            }
        }
        Dictionary<string, short[]> allchannl = new Dictionary<string, short[]>();




        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            short[] channl1buf=new short[4096];
            short[] channl2buf= new short[4096];
            short[] channl3buf= new short[4096];
            short[] channl4buf= new short[4096];
            allchannl.Add("channl1", channl1buf); allchannl.Add("channl2", channl2buf); allchannl.Add("channl3", channl3buf); allchannl.Add("channl4", channl4buf);
            allchannl["channl1"] = channl1data; allchannl["channl2"] = channl2data; allchannl["channl3"] = channl3data; allchannl["channl4"] = channl4data;

            Chart_HistoryFlow.BackColor = System.Drawing.Color.FromArgb(211, 223, 240);
            Chart_HistoryFlow.BackGradientStyle = GradientStyle.None;
            //图表的边框颜色、
            Chart_HistoryFlow.BorderlineColor = System.Drawing.Color.FromArgb(26, 59, 105);
            //图表的边框线条样式
            Chart_HistoryFlow.BorderlineDashStyle = ChartDashStyle.Solid;
            //图表边框线条的宽度
            Chart_HistoryFlow.BorderlineWidth = 2;
            //图表边框的皮肤
            Chart_HistoryFlow.BorderSkin.SkinStyle = BorderSkinStyle.None;
            Title title = new Title();
            //标题内容
            title.Text = "Wave Test";
            //标题的字体
            //  title.Font = new System.Drawing.Font("", 12, FontStyle);
            Chart_HistoryFlow.Titles.Add(title);
            ChartArea chartArea = new ChartArea("Default");

            //y轴刻度
            chartArea.AxisY.Interval = 10;
            //y轴范围
            chartArea.AxisY.Maximum = 256;
            chartArea.AxisY.Minimum = -256;

            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MinorTickMark.Interval = 1;
            chartArea.BackColor = System.Drawing.Color.White;// Color.FromArgb(64, 165, 191, 228);

            //背景渐变方式

            chartArea.BackGradientStyle = GradientStyle.None;

            //渐变和阴影的辅助背景色

            chartArea.BackSecondaryColor = System.Drawing.Color.White;

            //边框颜色

            chartArea.BorderColor = System.Drawing.Color.Blue;

            //边框线条宽度

            chartArea.BorderWidth = 2;

            //边框线条样式

            chartArea.BorderDashStyle = ChartDashStyle.Solid;
            //阴影颜色

            //chartArea.ShadowColor = Color.Transparent;



            //设置X轴和Y轴线条的颜色和宽度

            chartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);

            chartArea.AxisX.LineWidth = 1;

            chartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);

            chartArea.AxisY.LineWidth = 1;



            //设置X轴和Y轴的标题

            //chartArea.AxisX.Title = "time";

            //chartArea.AxisY.Title = "count";

            //chartArea.AxisX.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Regular);

            //chartArea.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 10, FontStyle.Regular);
            //缩放
            /*  chartArea.AxisX.ScaleView.Zoom(0, 31536000);
              chartArea.CursorX.IsUserEnabled = true;
              chartArea.CursorX.IsUserSelectionEnabled = true;
              chartArea.AxisX.ScaleView.Zoomable = true;
              chartArea.AxisX.ScrollBar.IsPositionedInside = true;
              chartArea.AxisX.ScrollBar.Size = 10;
              chartArea.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.All;
              chartArea.AxisX.ScaleView.SmallScrollMinSize = double.NaN;
              chartArea.AxisX.ScaleView.SmallScrollMinSize = 2;*/

            //缩放

            //设置图表区网格横纵线条的颜色和宽度

            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);

            chartArea.AxisX.MajorGrid.LineWidth = 1;
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(64, 64, 64, 64);
            chartArea.AxisY.MajorGrid.LineWidth = 1;
            Chart_HistoryFlow.ChartAreas.Add(chartArea);
            Legend legend = new Legend();
            legend.Alignment = StringAlignment.Center;
            legend.Docking = Docking.Bottom;
            legend.BackColor = System.Drawing.Color.Transparent;
            this.Chart_HistoryFlow.Legends.Add(legend);
            // SetSeriesStyle(0);
            int seriesnum = 0;
            for (seriesnum = 0; seriesnum < 10; seriesnum++)
            { Chart_HistoryFlow.Series.Add(SetSeriesStyle(seriesnum)); }
            dataTable = new DataTable[4];
            DataRow[] dataRowlist = new DataRow[4];
            DataColumn column = null;
           
            for (int tabnum = 0; tabnum < testnumber; tabnum++)
            {

                dataTable[tabnum] = new DataTable();
                column = new DataColumn("Time", typeof(int));
                //  MessageBox.Show("col1"+ tabnum.ToString());
                dataTable[tabnum].Columns.Add(column);
                //  MessageBox.Show("acol1");
                column = new DataColumn("Volt", typeof(float));
                //MessageBox.Show("col2"+ tabnum.ToString());
                dataTable[tabnum].Columns.Add(column);
               
                for (int ix=0;ix<4096;ix++)
                {
                    dataRowlist[tabnum] = dataTable[tabnum].NewRow();
                    dataRowlist[tabnum]["Time"] = ix;
                  //  System.Windows.MessageBox.Show(channl1data[0].ToString());
                    dataRowlist[tabnum]["Volt"] = allchannl["channl"+ (tabnum+1).ToString()][ix];
                   
                    dataTable[tabnum].Rows.Add(dataRowlist[tabnum]);
                }
              
                Chart_HistoryFlow.Series[tabnum].Points.DataBind(dataTable[tabnum].AsEnumerable(), "Time", "Volt", "");
            }




        }


        private Series SetSeriesStyle(int i)

        {

            //  System.Windows.MessageBox.Show((i+1).ToString());
            Series series = new Series(string.Format("Channel{00}", i + 1));


            //Series的类型

            series.ChartType = SeriesChartType.Line;

            //Series的边框颜色

            series.BorderColor = System.Drawing.Color.FromArgb(180, 26, 59, 105);

            //线条宽度

            series.BorderWidth = 2;

            //线条阴影颜色

            //series.ShadowColor = Color.Black;

            //阴影宽度

            //series.ShadowOffset = 2;

            //是否显示数据说明

            series.IsVisibleInLegend = true;

            //线条上数据点上是否有数据显示

            series.IsValueShownAsLabel = false;

            //线条上的数据点标志类型

            series.MarkerStyle = MarkerStyle.None;

            //线条数据点的大小

            //series.MarkerSize = 8;

            //线条颜色

            switch (i)

            {

                case 0:

                    series.Color = System.Drawing.Color.FromArgb(220, 65, 140, 240);

                    break;

                case 1:

                    series.Color = System.Drawing.Color.FromArgb(220, 40, 64, 10);

                    break;

                case 2:

                    series.Color = System.Drawing.Color.FromArgb(220, 90, 224, 185);

                    break;

                case 3:

                    series.Color = System.Drawing.Color.FromArgb(220, 255, 215, 0);

                    break;

                case 4:

                    series.Color = System.Drawing.Color.FromArgb(220, 30, 240, 60);

                    break;

                case 5:

                    series.Color = System.Drawing.Color.FromArgb(220, 190, 75, 200);

                    break;

                case 6:

                    // series.Color = Color.FromArgb(220, 90, 224, 185);
                    series.Color = System.Drawing.Color.FromArgb(220, 250, 10, 10);
                    break;

                case 7:

                    series.Color = System.Drawing.Color.FromArgb(220, 250, 80, 110);

                    break;

                case 8:

                    series.Color = System.Drawing.Color.FromArgb(220, 150, 180, 110);

                    break;
                case 9:

                    series.Color = System.Drawing.Color.FromArgb(220, 70, 170, 120);

                    break;


            }

            return series;

        }
















    }
}
