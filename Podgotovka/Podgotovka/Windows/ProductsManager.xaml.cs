using Podgotovka.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Podgotovka.Windows
{
    public partial class ProductsManager : Window
    {
        private List<Товар> _allProducts;
        private List<Товар> _filteredProducts;

        public ProductsManager()
        {
            InitializeComponent();

            if (User.LastUser != null)
                txtCurrentUser.Text = User.LastUser.ФИО;

            LoadProducts();
            LoadSuppliers();

            txtSearchText.TextChanged += txtSearchText_TextChanged;
            cmbSuppliers.SelectionChanged += cmbSuppliers_SelectionChanged;
        }

        private void LoadProducts()
        {
            _allProducts = DB.Context.Товар.ToList();
            _filteredProducts = new List<Товар>(_allProducts);
            icProducts.ItemsSource = _filteredProducts;
        }

        private void LoadSuppliers()
        {
            var suppliers = _allProducts
                .Where(p => !string.IsNullOrEmpty(p.Поставщик))
                .Select(p => p.Поставщик)
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            suppliers.Insert(0, "Все поставщики");
            cmbSuppliers.ItemsSource = suppliers;
            cmbSuppliers.SelectedIndex = 0;
        }

        private void txtSearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string searchText = txtSearchText.Text?.ToLower().Trim() ?? "";
            string selectedSupplier = cmbSuppliers.SelectedItem?.ToString();

            var query = _allProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var terms = searchText.Split(' ');
                terms = terms.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
                query = query.Where(p => terms.All(t =>
                    $"{p.Артикул} {p.НаименованиеТовара} {p.ЕдиницаИзмерения} {p.Поставщик} {p.Производитель} {p.КатегорияТовара} {p.ОписаниеТовара}"
                        .ToLower()
                        .Contains(t)
                ));
            }

            if (!string.IsNullOrEmpty(selectedSupplier) && selectedSupplier != "Все поставщики")
            {
                query = query.Where(p => p.Поставщик == selectedSupplier);
            }

            _filteredProducts = query.ToList();
            ApplyCurrentSort();
        }

        private void ApplyCurrentSort()
        {
            var selectedRadio = FindSelectedSortRadio();

            if (selectedRadio != null)
            {
                switch (selectedRadio.Content.ToString())
                {
                    case "А-Я":
                        _filteredProducts = _filteredProducts
                            .OrderBy(p => p.КоличествоНаСкладе)
                            .ToList();
                        break;
                    case "Я-А":
                        _filteredProducts = _filteredProducts
                            .OrderByDescending(p => p.КоличествоНаСкладе)
                            .ToList();
                        break;
                }
            }

            icProducts.ItemsSource = null;
            icProducts.ItemsSource = _filteredProducts;
        }

        private RadioButton FindSelectedSortRadio()
        {
            foreach (var child in ((StackPanel)cmbSuppliers.Parent).Children)
            {
                if (child is RadioButton rb && rb.IsChecked == true)
                {
                    return rb;
                }
            }
            return null;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            ApplyCurrentSort();
        }

        private void btnBackUser_Click(object sender, RoutedEventArgs e)
        {
            MenuEmp menu = new MenuEmp();
            menu.Show();
            this.Close();
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            ProductAddEdit addEditWindow = new ProductAddEdit();
            addEditWindow.ShowDialog();
            LoadProducts();
            LoadSuppliers();
        }

        private void btnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Товар selectedProduct = button.Tag as Товар;

            if (selectedProduct != null)
            {
                ProductAddEdit addEditWindow = new ProductAddEdit();
                addEditWindow.ShowDialog();
                LoadProducts();
                LoadSuppliers();
            }
        }
    }
}