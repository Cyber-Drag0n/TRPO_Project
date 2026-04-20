using System.Linq;
using System.Windows;

namespace PCWorkshopApp
{
    public partial class SparePartEditWindow : Window
    {
        private readonly SpareParts _entity;

        public SparePartEditWindow(SpareParts part)
        {
            InitializeComponent();

            cbSupplier.ItemsSource = PCWorkshopDBEntities.GetContext().Suppliers.ToList();

            if (part == null)
            {
                _entity = new SpareParts();
                PCWorkshopDBEntities.GetContext().SpareParts.Add(_entity);
            }
            else
            {
                _entity = part;
            }

            tbName.Text = _entity.name;
            tbPrice.Text = _entity.price.ToString("F2");
            tbStock.Text = _entity.stock_quantity.ToString();
            cbSupplier.SelectedValue = _entity.id_supplier;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidationHelper.RequireText(tbName.Text, "Название запчасти", out string name))
                return;

            if (!ValidationHelper.TryGetPositiveDecimal(tbPrice.Text, "Цена", out decimal price))
                return;

            if (!ValidationHelper.TryGetNonNegativeInt(tbStock.Text, "Количество", out int stock))
                return;

            if (!ValidationHelper.RequireSelection<Suppliers>(cbSupplier, "Поставщик", out Suppliers supplier))
                return;

            _entity.name = name;
            _entity.price = price;
            _entity.stock_quantity = stock;
            _entity.id_supplier = supplier.id_supplier;

            PCWorkshopDBEntities.GetContext().SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
