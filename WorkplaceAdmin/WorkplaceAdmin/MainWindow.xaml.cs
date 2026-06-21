using System.Windows;

namespace WorkplaceAdmin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new WorkplaceViewModel();
        }
    }
}