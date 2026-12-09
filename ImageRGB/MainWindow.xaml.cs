using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Telerik.Charting;
using Telerik.Windows.Controls;
using ImageRGB.shoHisto;
using Telerik.Windows.Controls.ChartView;
using System.Diagnostics.Metrics;

namespace ImageRGB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<imageItem> _imageList = new ObservableCollection<imageItem>();

        public MainWindow()
        {
            InitializeComponent();
            listBoxImage.ItemsSource = _imageList;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnSize_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnLoadImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() == true)
            {
                foreach (var filename in dialog.FileNames)
                {
                    AddImageToList(filename);
                }
            }
        }

        public void AddImageToList(string imagePath)
        {
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                var imageItem = new imageItem
                {
                    FilePath = imagePath,
                    FileName = Path.GetFileName(imagePath),
                    ImageSource = bitmap
                };
                _imageList.Add(imageItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxImage.SelectedItem is imageItem selectedImage)
            {
                _imageList.Remove(selectedImage);
            }
        }
        
        private void btnHistogram_Click(object sender,RoutedEventArgs e)
        {
            if (listBoxImage.SelectedIndex == -1)
            {
                MessageBox.Show($"Error occured you must choose at least one picture", MessageBoxButton.OK);
            }
            else
            {
                GenerateHistogram();
            }
        }

        public void GenerateHistogram()
        {

        }

    }
}