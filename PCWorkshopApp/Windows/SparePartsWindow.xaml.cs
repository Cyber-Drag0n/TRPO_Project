using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class SparePartsWindow : Window
    {
        public SparePartsWindow()
        {
            InitializeComponent();
            LoadSpareParts();
        }

        private void LoadSpareParts()
        {
            dgSpareParts.ItemsSource = PCWorkshopDBEntities.GetContext()
                .SpareParts
                .OrderBy(p => p.id_spare)
                .ToList();
        }

        private void AddSpare_Click(object sender, RoutedEventArgs e)
        {
            var win = new SparePartEditWindow(null);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadSpareParts();
        }

        private void EditSpare_Click(object sender, RoutedEventArgs e)
        {
            if (dgSpareParts.SelectedItem is SpareParts part)
            {
                var win = new SparePartEditWindow(part);
                win.Owner = this;
                if (win.ShowDialog() == true)
                    LoadSpareParts();
            }
        }

        private void DeleteSpare_Click(object sender, RoutedEventArgs e)
        {
            if (dgSpareParts.SelectedItem is SpareParts part)
            {
                if (MessageBox.Show("Удалить запчасть?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().SpareParts.Remove(part);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadSpareParts();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
