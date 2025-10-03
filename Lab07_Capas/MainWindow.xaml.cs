using Business;
using Entity;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab07_Capas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Read_Click (object sender, RoutedEventArgs e)
        {
            var business = new BProduct();
            var products = business.Read();

            ItemsDataGrid.ItemsSource = products;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                MessageBox.Show("Price inválido."); return;
            }

            if (!int.TryParse(txtStock.Text, out var stock))
            {
                MessageBox.Show("Stock inválido."); return;
            }

            var product = new Product
            {
                Name = txtName.Text.Trim(),
                Price = price,
                Stock = stock
            };

            try
            {
                var business = new BProduct();
                business.Create(product);
                MessageBox.Show("Product Created.");
                Read_Click(null, null);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Product selected)
            {
                try
                {
                    var business = new BProduct();
                    selected.Name = txtName.Text;
                    selected.Price = decimal.Parse(txtPrice.Text);
                    selected.Stock = int.Parse(txtStock.Text);

                    business.Update(selected);
                    Read_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto de la lista.");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ItemsDataGrid.SelectedItem is Product selected)
            {
                try
                {
                    var business = new BProduct();
                    business.Delete(selected);
                    Read_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un producto de la lista.");
            }
        }

        private void ReadCustomer_Click(object sender, RoutedEventArgs e)
        {
            var business = new BCustomer();
            var customers = business.Read();
            CustomersDataGrid.ItemsSource = customers;
        }

        private void CreateCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustName.Text))
            {
                MessageBox.Show("Name es requerido."); return;
            }

            var customer = new Customer
            {
                Name = txtCustName.Text.Trim(),
                Address = txtCustAddress.Text.Trim(),
                Phone = txtCustPhone.Text.Trim()
            };

            try
            {
                var business = new BCustomer();
                business.Create(customer);
                MessageBox.Show("Customer Created.");
                ReadCustomer_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void UpdateCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer selected)
            {
                try
                {
                    var business = new BCustomer();
                    selected.Name = txtCustName.Text;
                    selected.Address = txtCustAddress.Text;
                    selected.Phone = txtCustPhone.Text;
                    
                    business.Update(selected);
                    MessageBox.Show("Customer Updated.");
                    ReadCustomer_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un customer de la lista.");
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (CustomersDataGrid.SelectedItem is Customer selected)
            {
                try
                {
                    var business = new BCustomer();
                    business.Delete(selected);
                    MessageBox.Show("Customer Deleted.");
                    ReadCustomer_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un customer de la lista.");
            }
        }
    }
}