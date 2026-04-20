using System.Windows;

namespace PCWorkshopApp
{
    public partial class EmployeeEditWindow : Window
    {
        private readonly Employees _entity;

        public EmployeeEditWindow(Employees employee)
        {
            InitializeComponent();

            if (employee == null)
            {
                _entity = new Employees();
                PCWorkshopDBEntities.GetContext().Employees.Add(_entity);
            }
            else
            {
                _entity = employee;
            }

            tbName.Text = _entity.full_name;
            tbPosition.Text = _entity.position;
            tbExperience.Text = _entity.experience.ToString();
            tbContact.Text = ValidationHelper.NormalizeContact(_entity.contact_info);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbName.Text, "ФИО сотрудника", out string name))
                return;

            if (!ValidationHelper.RequireText(tbPosition.Text, "Должность", out string position))
                return;

            if (!ValidationHelper.TryGetNonNegativeInt(tbExperience.Text, "Стаж", out int experience))
                return;

            if (!ValidationHelper.RequireText(tbContact.Text, "Контактная информация", out string contactRaw))
                return;

            string contact = ValidationHelper.NormalizeContact(contactRaw);

            _entity.full_name = name;
            _entity.position = position;
            _entity.experience = experience;
            _entity.contact_info = contact;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
