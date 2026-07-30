using KJF_Xiaoman2.ViewModel;
using System.Windows.Controls;

namespace KJF_Xiaoman2.Pages
{

    public partial class Page_MotionIO : UserControl
    {
        public Page_MotionIO(MotionIOViewModel vm)
        {
            InitializeComponent();
            //DataContext = vm;
        }
    }
}