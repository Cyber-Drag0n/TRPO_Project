using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class SupplierWindow : Window
    {
        public SupplierWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgSuppliers.ItemsSource = PCWorkshopDBEntities.GetContext().Suppliers.ToList();
        }

        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            var win = new SupplierEditWindow(null)
            {
                Owner = this
            };

            if (win.ShowDialog() == true)
                LoadData();
        }

        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Suppliers supplier)
            {
                var win = new SupplierEditWindow(supplier)
                {
                    Owner = this
                };

                if (win.ShowDialog() == true)
                    LoadData();
            }
        }

        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (dgSuppliers.SelectedItem is Suppliers supplier)
            {
                if (MessageBox.Show("Удалить поставщика?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().Suppliers.Remove(supplier);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadData();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
