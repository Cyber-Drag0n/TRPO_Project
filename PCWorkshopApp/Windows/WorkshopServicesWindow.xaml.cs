using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class WorkshopServicesWindow : Window
    {
        public WorkshopServicesWindow()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            dgServices.ItemsSource = PCWorkshopDBEntities.GetContext()
                .WorkshopServices
                .OrderBy(s => s.id_service)
                .ToList();
        }

        private void AddService_Click(object sender, RoutedEventArgs e)
        {
            var win = new WorkshopServiceEditWindow(null);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadServices();
        }

        private void EditService_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is WorkshopServices service)
            {
                var win = new WorkshopServiceEditWindow(service);
                win.Owner = this;
                if (win.ShowDialog() == true)
                    LoadServices();
            }
        }

        private void DeleteService_Click(object sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is WorkshopServices service)
            {
                if (MessageBox.Show("Удалить услугу?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().WorkshopServices.Remove(service);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadServices();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
