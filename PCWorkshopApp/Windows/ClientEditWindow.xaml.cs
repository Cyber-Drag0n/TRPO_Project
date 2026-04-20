using System.Windows;

namespace PCWorkshopApp
{
    public partial class ClientEditWindow : Window
    {
        private readonly Clients _entity;

        public ClientEditWindow(Clients client)
        {
            InitializeComponent();

            if (client == null)
            {
                _entity = new Clients();
                PCWorkshopDBEntities.GetContext().Clients.Add(_entity);
            }
            else
            {
                _entity = client;
            }

            tbName.Text = _entity.full_name_or_company;
            tbPhone.Text = ValidationHelper.TryFormatRussianPhone(_entity.phone, out string phone)
                ? phone
                : _entity.phone;
            tbEmail.Text = _entity.email;
            tbAddress.Text = _entity.address;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbName.Text, "Имя / название", out string name))
                return;

            if (!ValidationHelper.RequireText(tbPhone.Text, "Телефон", out string phoneRaw) ||
                !ValidationHelper.TryFormatRussianPhone(phoneRaw, out string phone))
            {
                MessageBox.Show("Телефон должен содержать 10 или 11 цифр и будет приведён к виду +7 (123) 456-78-90.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string email = (tbEmail.Text ?? string.Empty).Trim();
            if (email.Length > 0 && !ValidationHelper.IsValidEmail(email))
            {
                MessageBox.Show("Введите корректный e-mail или оставьте поле пустым.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!ValidationHelper.RequireText(tbAddress.Text, "Адрес", out string address))
                return;

            _entity.full_name_or_company = name;
            _entity.phone = phone;
            _entity.email = email;
            _entity.address = address;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }


        private void tbPhone_LostFocus(object sender, RoutedEventArgs e)
        {
            if (ValidationHelper.TryFormatRussianPhone(tbPhone.Text, out string formatted))
                tbPhone.Text = formatted;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
