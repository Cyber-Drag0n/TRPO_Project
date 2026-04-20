using System;
using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class OrderEditWindow : Window
    {
        private readonly Orders _entity;

        public OrderEditWindow(Orders order)
        {
            InitializeComponent();

            cbClient.ItemsSource = PCWorkshopDBEntities.GetContext().Clients.ToList();
            cbEmployee.ItemsSource = PCWorkshopDBEntities.GetContext().Employees.ToList();
            cbStatus.ItemsSource = PCWorkshopDBEntities.GetContext().OrderStatuses.ToList();

            if (order == null)
            {
                _entity = new Orders { creation_date = DateTime.Now };
                PCWorkshopDBEntities.GetContext().Orders.Add(_entity);
            }
            else
            {
                _entity = order;
            }

            cbClient.SelectedItem = _entity.Clients;
            cbEmployee.SelectedItem = _entity.Employees;
            cbStatus.SelectedItem = _entity.OrderStatuses;
            tbTotalCost.Text = _entity.total_cost.ToString("F2");
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireSelection<Clients>(cbClient, "Клиент", out Clients client))
                return;

            if (!ValidationHelper.RequireSelection<Employees>(cbEmployee, "Сотрудник", out Employees employee))
                return;

            if (!ValidationHelper.RequireSelection<OrderStatuses>(cbStatus, "Статус заказа", out OrderStatuses status))
                return;

            if (!ValidationHelper.TryGetPositiveDecimal(tbTotalCost.Text, "Общая стоимость", out decimal totalCost))
                return;

            _entity.id_client = client.id_client;
            _entity.id_employee = employee.id_employee;
            _entity.id_status = status.id_status;
            _entity.total_cost = totalCost;

            if (_entity.creation_date == null)
                _entity.creation_date = DateTime.Now;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
