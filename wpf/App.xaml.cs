using System.Configuration;
using System.Data;
using System.Windows;
using wpf.Model;
using wpf.ViewModel;

namespace wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private FindTheCellModel _model;
        private FindTheCellViewModel _viewModel;
        private MainWindow _mainWindow;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _mainWindow = new MainWindow();
            _model = new FindTheCellModel();
            _viewModel = new FindTheCellViewModel(_model);
            _mainWindow.DataContext = _viewModel;
            _mainWindow.Show();
        }
    }

}
