using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace PCWorkshopApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += (_, __) => LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            var context = PCWorkshopDBEntities.GetContext();

            tbClientsCount.Text = context.Clients.Count().ToString();
            tbServicesCount.Text = context.WorkshopServices.Count().ToString();
            tbSparePartsCount.Text = context.SpareParts.Count().ToString();
            tbActiveOrdersCount.Text = context.Orders.Count(o => o.id_status != 4 && o.id_status != 5).ToString();
        }

        private void Header_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void WindowMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void WindowClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OpenClients_Click(object sender, RoutedEventArgs e)
        {
            new ClientWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenEmployees_Click(object sender, RoutedEventArgs e)
        {
            new EmployeeWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            new OrderWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenServices_Click(object sender, RoutedEventArgs e)
        {
            new WorkshopServicesWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenSpareParts_Click(object sender, RoutedEventArgs e)
        {
            new SparePartsWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenSuppliers_Click(object sender, RoutedEventArgs e)
        {
            new SupplierWindow().ShowDialog();
            LoadDashboardStats();
        }

        private void OpenExpenses_Click(object sender, RoutedEventArgs e)
        {
            new ExpensesWindow().ShowDialog();
            LoadDashboardStats();
        }
    }
}
