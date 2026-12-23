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
using RikkaCompanion.App.Interaction;
using RikkaCompanion.App.Services;
using Forms=System.Windows.Forms;

namespace RikkaCompanion.App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            _interactionController = new WindowInteractionController(this);

            _menuController = new WindowMenuController(this);

            _trayIconController = new TrayIconController(this);

        }

        private readonly WindowInteractionController _interactionController;
        private readonly WindowMenuController _menuController;

        private readonly TrayIconController _trayIconController;


    }
        
    
}