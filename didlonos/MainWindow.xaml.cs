using System;
using System.Collections.Generic;
using System.Windows;
using DBShopShoes.ApplicationData;

namespace DBShopShoes
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow()
        {
            InitializeComponent();
            LoadTovars();
        }

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadTovars();

            if (user == null)
            {
                txtStatus.Text = "Роль: Гость";
                AdminPanelContainer.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtStatus.Text = user.SurName + " " + user.Name + " [" + user.Role.Role1 + "]";

                if (user.RoleID == 1)
                {
                    AdminPanelContainer.Visibility = Visibility.Visible;
                }
                else
                {
                    AdminPanelContainer.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void LoadTovars()
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                List<Tovar> tovars = db.GetTovars();
                dgTovars.ItemsSource = tovars;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            ProductWindow addWindow = new ProductWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadTovars();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgTovars.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для редактирования!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Tovar selectedTovar = (Tovar)dgTovars.SelectedItem;
            ProductWindow editWindow = new ProductWindow(selectedTovar);
            if (editWindow.ShowDialog() == true)
            {
                LoadTovars();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgTovars.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Tovar selectedTovar = (Tovar)dgTovars.SelectedItem;

            MessageBoxResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар \"{selectedTovar.ProductName}\"?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    DatabaseHelper db = new DatabaseHelper();
                    db.DeleteTovar(selectedTovar.Article);
                    MessageBox.Show("Товар удалён!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadTovars();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}