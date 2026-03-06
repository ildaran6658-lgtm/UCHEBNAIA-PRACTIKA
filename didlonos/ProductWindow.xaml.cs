using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using DBShopShoes.ApplicationData;

namespace DBShopShoes
{
    public partial class ProductWindow : Window
    {
        private Tovar _currentTovar;
        private bool _isEditMode;
        private byte[] _photoBytes;

        public ProductWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            _currentTovar = new Tovar();
        }

        public ProductWindow(Tovar tovar)
        {
            InitializeComponent();
            _isEditMode = true;
            _currentTovar = tovar;
            LoadTovarData();
        }

        private void LoadTovarData()
        {
            txtArticle.Text = _currentTovar.Article;
            txtArticle.IsEnabled = false; // Артикул нельзя менять при редактировании

            txtProductName.Text = _currentTovar.ProductName;
            txtMeasurementUnit.Text = _currentTovar.MeasurementUnit;
            txtPrice.Text = _currentTovar.Price.ToString();
            txtSupplier.Text = _currentTovar.Supplier;
            txtManufacturer.Text = _currentTovar.Manufacturer;
            txtProductCategory.Text = _currentTovar.ProductCategory;
            txtCurrentDiscount.Text = _currentTovar.CurrentDiscount.ToString();
            txtQuantity.Text = _currentTovar.Quantity.ToString();
            txtProductDescription.Text = _currentTovar.ProductDescription;

            if (_currentTovar.Photo != null && _currentTovar.Photo.Length > 0)
            {
                _photoBytes = _currentTovar.Photo;
                imgPhoto.Source = ByteToImage(_photoBytes);
            }
        }

        private System.Windows.Media.Imaging.BitmapImage ByteToImage(byte[] imageData)
        {
            using (var stream = new MemoryStream(imageData))
            {
                var image = new System.Windows.Media.Imaging.BitmapImage();
                image.BeginInit();
                image.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }

        private void btnLoadPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                _photoBytes = File.ReadAllBytes(openFileDialog.FileName);
                imgPhoto.Source = ByteToImage(_photoBytes);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArticle.Text))
                {
                    MessageBox.Show("Введите артикул!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("Введите название товара!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _currentTovar.Article = txtArticle.Text;
                _currentTovar.ProductName = txtProductName.Text;
                _currentTovar.MeasurementUnit = txtMeasurementUnit.Text;
                _currentTovar.Price = string.IsNullOrWhiteSpace(txtPrice.Text) ? 0 : Convert.ToInt32(txtPrice.Text);
                _currentTovar.Supplier = txtSupplier.Text;
                _currentTovar.Manufacturer = txtManufacturer.Text;
                _currentTovar.ProductCategory = txtProductCategory.Text;
                _currentTovar.CurrentDiscount = string.IsNullOrWhiteSpace(txtCurrentDiscount.Text) ? 0 : Convert.ToInt32(txtCurrentDiscount.Text);
                _currentTovar.Quantity = string.IsNullOrWhiteSpace(txtQuantity.Text) ? 0 : Convert.ToInt32(txtQuantity.Text);
                _currentTovar.ProductDescription = txtProductDescription.Text;
                _currentTovar.Photo = _photoBytes;

                DatabaseHelper db = new DatabaseHelper();

                if (_isEditMode)
                {
                    db.UpdateTovar(_currentTovar);
                    MessageBox.Show("Товар обновлён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    db.AddTovar(_currentTovar);
                    MessageBox.Show("Товар добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}