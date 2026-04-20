using System.Linq;
using System.Windows;
using PCWorkshopApp;

namespace PCWorkshopApp 
{
    public partial class OrderWindow : Window
    {
        public OrderWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            dgOrders.ItemsSource = PCWorkshopDBEntities.GetContext().Orders
                .OrderBy(o => o.id_order)
                .ToList();
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var win = new OrderEditWindow(null);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadOrders();
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders order)
            {
                var win = new OrderEditWindow(order);
                win.Owner = this;
                if (win.ShowDialog() == true)
                    LoadOrders();
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is Orders order)
            {
                if (MessageBox.Show("Удалить заказ?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().Orders.Remove(order);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadOrders();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
