using KJF_Xiaoman2.ViewModel;
using System.Windows.Controls;

namespace KJF_Xiaoman2.Pages
{
    public partial class Page_Run : UserControl
    {
        public Page_Run(RunViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }
    }
}