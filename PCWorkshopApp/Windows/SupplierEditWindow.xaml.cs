using System.Windows;

namespace PCWorkshopApp
{
    public partial class SupplierEditWindow : Window
    {
        private readonly Suppliers _entity;

        public SupplierEditWindow(Suppliers supplier)
        {
            InitializeComponent();

            if (supplier == null)
            {
                _entity = new Suppliers();
                PCWorkshopDBEntities.GetContext().Suppliers.Add(_entity);
            }
            else
            {
                _entity = supplier;
            }

            tbCompany.Text = _entity.company_name;
            tbContact.Text = ValidationHelper.NormalizeContact(_entity.contact_info);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbCompany.Text, "Название компании", out string company))
                return;

            if (!ValidationHelper.RequireText(tbContact.Text, "Контактная информация", out string contactRaw))
                return;

            _entity.company_name = company;
            _entity.contact_info = ValidationHelper.NormalizeContact(contactRaw);

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
