using System;
using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class ExpensesEditWindow : Window
    {
        private readonly Expenses _entity;

        public ExpensesEditWindow(Expenses expense)
        {
            InitializeComponent();

            cbEmployee.ItemsSource = PCWorkshopDBEntities.GetContext().Employees.ToList();

            if (expense == null)
            {
                _entity = new Expenses();
                PCWorkshopDBEntities.GetContext().Expenses.Add(_entity);
            }
            else
            {
                _entity = expense;
            }

            tbPurpose.Text = _entity.purpose;
            tbAmount.Text = _entity.amount.ToString("F2");
            cbEmployee.SelectedValue = _entity.id_employee;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbPurpose.Text, "Назначение расхода", out string purpose))
                return;

            if (!ValidationHelper.TryGetPositiveDecimal(tbAmount.Text, "Сумма", out decimal amount))
                return;

            if (!ValidationHelper.RequireSelection<Employees>(cbEmployee, "Сотрудник", out Employees employee))
                return;

            _entity.purpose = purpose;
            _entity.amount = amount;
            _entity.id_employee = employee.id_employee;
            _entity.expense_date = DateTime.Now;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
