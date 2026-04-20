using System.Windows;

namespace PCWorkshopApp
{
    public partial class WorkshopServiceEditWindow : Window
    {
        private readonly WorkshopServices _entity;

        public WorkshopServiceEditWindow(WorkshopServices service)
        {
            InitializeComponent();

            if (service == null)
            {
                _entity = new WorkshopServices();
                PCWorkshopDBEntities.GetContext().WorkshopServices.Add(_entity);
            }
            else
            {
                _entity = service;
            }

            tbName.Text = _entity.name;
            tbDescription.Text = _entity.description;
            tbPrice.Text = _entity.price.ToString("F2");
            tbTime.Text = _entity.estimated_time;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbName.Text, "Название услуги", out string name))
                return;

            if (!ValidationHelper.RequireText(tbDescription.Text, "Описание", out string description))
                return;

            if (!ValidationHelper.TryGetPositiveDecimal(tbPrice.Text, "Цена", out decimal price))
                return;

            if (!ValidationHelper.RequireText(tbTime.Text, "Срок выполнения", out string time))
                return;

            _entity.name = name;
            _entity.description = description;
            _entity.price = price;
            _entity.estimated_time = time;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
