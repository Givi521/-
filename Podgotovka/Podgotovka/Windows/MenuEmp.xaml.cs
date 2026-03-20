using System;
using System.Windows;

namespace Podgotovka.Windows
{
    public partial class MenuEmp : Window
    {
        public MenuEmp()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            ProductsManager products = new ProductsManager();
            products.ShowDialog();
            this.Close();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}