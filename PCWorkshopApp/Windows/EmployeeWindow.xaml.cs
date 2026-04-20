using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class EmployeeWindow : Window
    {
        public EmployeeWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            dgEmployees.ItemsSource = PCWorkshopDBEntities.GetContext()
                .Employees
                .OrderBy(e => e.id_employee)
                .ToList();
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var win = new EmployeeEditWindow(null)
            {
                Owner = this
            };

            if (win.ShowDialog() == true)
                LoadEmployees();
        }

        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employees emp)
            {
                var win = new EmployeeEditWindow(emp)
                {
                    Owner = this
                };

                if (win.ShowDialog() == true)
                    LoadEmployees();
            }
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (dgEmployees.SelectedItem is Employees emp)
            {
                if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().Employees.Remove(emp);
                    PCWorkshopDBEntities.GetContext().SaveChanges();
                    LoadEmployees();
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
