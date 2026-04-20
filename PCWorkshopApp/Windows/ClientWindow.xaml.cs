using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class ClientWindow : Window
    {
        public ClientWindow()
        {
            InitializeComponent();
            LoadClients();
        }

        private void LoadClients()
        {
            dgClients.ItemsSource = PCWorkshopDBEntities.GetContext()
                .Clients
                .OrderBy(c => c.id_client)
                .ToList();
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var win = new ClientEditWindow(null)
            {
                Owner = this
            };

            if (win.ShowDialog() == true)
                LoadClients();
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is Clients client)
            {
                var win = new ClientEditWindow(client)
                {
                    Owner = this
                };

                if (win.ShowDialog() == true)
                    LoadClients();
            }
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem is Clients client)
            {
                if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().Clients.Remove(client);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadClients();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
