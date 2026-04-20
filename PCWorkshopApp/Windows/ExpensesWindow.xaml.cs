using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class ExpensesWindow : Window
    {
        public ExpensesWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgExpenses.ItemsSource = PCWorkshopDBEntities.GetContext()
                .Expenses
                .ToList();
        }

        private void AddExpense_Click(object sender, RoutedEventArgs e)
        {
            var win = new ExpensesEditWindow(null);
            win.Owner = this;
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void EditExpense_Click(object sender, RoutedEventArgs e)
        {
            if (dgExpenses.SelectedItem is Expenses expense)
            {
                var win = new ExpensesEditWindow(expense);
                win.Owner = this;
                if (win.ShowDialog() == true)
                    LoadData();
            }
        }

        private void DeleteExpense_Click(object sender, RoutedEventArgs e)
        {
            if (dgExpenses.SelectedItem is Expenses expense)
            {
                if (MessageBox.Show("Удалить расход?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    PCWorkshopDBEntities.GetContext().Expenses.Remove(expense);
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
