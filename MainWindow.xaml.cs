using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace KJF_Xiaoman2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // 默认加载运行界面
            MainFrame.Source = new Uri("Pages/Page_Run.xaml", UriKind.Relative);
        }

        // 左侧导航按钮切换页面
        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string pagePath = btn.Tag.ToString();
            MainFrame.Source = new Uri(pagePath, UriKind.Relative);

            // 切换按钮高亮
            foreach (var child in ((StackPanel)btn.Parent).Children)
            {
                if (child is Button b)
                    b.Background = new System.Windows.Media.SolidColorBrush(Color.FromRgb(208, 208, 208));
            }
            btn.Background = new System.Windows.Media.SolidColorBrush(Color.FromRgb(153, 204, 255));
        }

        // 设备复位按钮
        private void BtnResetDev_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("执行设备复位流程：伺服回零、机器人复位、IO初始化");
            // 此处对接汇川伺服/固高卡复位逻辑
        }

        // 退出系统
        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}