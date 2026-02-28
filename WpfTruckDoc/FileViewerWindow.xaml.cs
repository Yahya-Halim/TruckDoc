using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfTruckDoc
{
    public partial class FileViewerWindow : Window
    {
        private string? _filePath;
        private double _originalImageWidth;
        private double _originalImageHeight;

        public FileViewerWindow()
        {
            InitializeComponent();
        }

        public void LoadFile(string fileName, string filePath)
        {
            _filePath = filePath;
            FileNameTextBlock.Text = fileName;

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                ShowNoFile();
                return;
            }

            try
            {
                string extension = Path.GetExtension(filePath).ToLowerInvariant();

                switch (extension)
                {
                    case ".jpg":
                    case ".jpeg":
                    case ".png":
                    case ".bmp":
                    case ".gif":
                        LoadImage(filePath);
                        break;
                    case ".txt":
                    case ".log":
                    case ".csv":
                        LoadText(filePath);
                        break;
                    case ".pdf":
                        ShowPDFPlaceholder();
                        break;
                    default:
                        ShowUnsupportedFile();
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading file: {ex.Message}");
            }
        }

        private void LoadImage(string filePath)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();

                FileImage.Source = bitmap;
                
                // Store original dimensions
                _originalImageWidth = bitmap.PixelWidth;
                _originalImageHeight = bitmap.PixelHeight;
                
                // Show zoom controls for images
                ZoomControls.Visibility = Visibility.Visible;
                
                FileImage.Visibility = Visibility.Visible;
                ImageScrollViewer.Visibility = Visibility.Visible;
                TextScrollViewer.Visibility = Visibility.Collapsed;
                PDFViewer.Visibility = Visibility.Collapsed;
                NoFileViewer.Visibility = Visibility.Collapsed;
                
                // Reset zoom to 100%
                ZoomSlider.Value = 100;
                ApplyZoom();
            }
            catch (Exception ex)
            {
                ShowError($"Error loading image: {ex.Message}");
            }
        }

        private void LoadText(string filePath)
        {
            try
            {
                string content = File.ReadAllText(filePath);
                FileTextBlock.Text = content;
                
                // Hide zoom controls for text
                ZoomControls.Visibility = Visibility.Collapsed;
                
                FileImage.Visibility = Visibility.Collapsed;
                ImageScrollViewer.Visibility = Visibility.Collapsed;
                TextScrollViewer.Visibility = Visibility.Visible;
                PDFViewer.Visibility = Visibility.Collapsed;
                NoFileViewer.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ShowError($"Error loading text file: {ex.Message}");
            }
        }

        private void ShowPDFPlaceholder()
        {
            // Hide zoom controls for PDF
            ZoomControls.Visibility = Visibility.Collapsed;
            
            FileImage.Visibility = Visibility.Collapsed;
            ImageScrollViewer.Visibility = Visibility.Collapsed;
            TextScrollViewer.Visibility = Visibility.Collapsed;
            PDFViewer.Visibility = Visibility.Visible;
            NoFileViewer.Visibility = Visibility.Collapsed;
        }

        private void ShowNoFile()
        {
            // Hide zoom controls for no file
            ZoomControls.Visibility = Visibility.Collapsed;
            
            FileImage.Visibility = Visibility.Collapsed;
            ImageScrollViewer.Visibility = Visibility.Collapsed;
            TextScrollViewer.Visibility = Visibility.Collapsed;
            PDFViewer.Visibility = Visibility.Collapsed;
            NoFileViewer.Visibility = Visibility.Visible;
            OpenInDefaultAppButton.Visibility = Visibility.Collapsed;
        }

        private void ShowUnsupportedFile()
        {
            // Hide zoom controls for unsupported files
            ZoomControls.Visibility = Visibility.Collapsed;
            
            FileImage.Visibility = Visibility.Collapsed;
            ImageScrollViewer.Visibility = Visibility.Collapsed;
            TextScrollViewer.Visibility = Visibility.Collapsed;
            PDFViewer.Visibility = Visibility.Visible;
            NoFileViewer.Visibility = Visibility.Collapsed;
            
            var textBlock = PDFViewer.Children[0] as TextBlock;
            if (textBlock != null)
            {
                textBlock.Text = "This file type cannot be displayed directly. Click 'Open in Default App' to view.";
            }
        }

        private void ShowError(string message)
        {
            // Hide zoom controls for errors
            ZoomControls.Visibility = Visibility.Collapsed;
            
            FileImage.Visibility = Visibility.Collapsed;
            ImageScrollViewer.Visibility = Visibility.Collapsed;
            TextScrollViewer.Visibility = Visibility.Collapsed;
            PDFViewer.Visibility = Visibility.Visible;
            NoFileViewer.Visibility = Visibility.Collapsed;
            
            var textBlock = PDFViewer.Children[0] as TextBlock;
            if (textBlock != null)
            {
                textBlock.Text = message;
            }
        }

        private void OpenInDefaultAppButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_filePath) && File.Exists(_filePath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(_filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening file: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("File not found.", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ApplyZoom()
        {
            // Check if zoom controls and image are initialized
            if (FileImage == null || ZoomSlider == null || ZoomPercentageText == null)
                return;

            if (FileImage.Source != null)
            {
                double zoomLevel = ZoomSlider.Value / 100.0;
                double newWidth = _originalImageWidth * zoomLevel;
                double newHeight = _originalImageHeight * zoomLevel;
                
                FileImage.Width = newWidth;
                FileImage.Height = newHeight;
                
                ZoomPercentageText.Text = $"{ZoomSlider.Value:F0}%";
            }
        }

        private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ApplyZoom();
        }

        private void ZoomInButton_Click(object sender, RoutedEventArgs e)
        {
            if (ZoomSlider != null)
                ZoomSlider.Value = Math.Min(ZoomSlider.Value + 10, ZoomSlider.Maximum);
        }

        private void ZoomOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (ZoomSlider != null)
                ZoomSlider.Value = Math.Max(ZoomSlider.Value - 10, ZoomSlider.Minimum);
        }

        private void FitToWindowButton_Click(object sender, RoutedEventArgs e)
        {
            if (FileImage?.Source != null && ImageScrollViewer?.Visibility == Visibility.Visible && ZoomSlider != null)
            {
                double availableWidth = ImageScrollViewer.ActualWidth - 20; // Account for margins
                double availableHeight = ImageScrollViewer.ActualHeight - 20;
                
                if (availableWidth > 0 && availableHeight > 0)
                {
                    double widthScale = availableWidth / _originalImageWidth;
                    double heightScale = availableHeight / _originalImageHeight;
                    double fitScale = Math.Min(widthScale, heightScale);
                    
                    ZoomSlider.Value = Math.Max(Math.Min(fitScale * 100, ZoomSlider.Maximum), ZoomSlider.Minimum);
                }
            }
        }
    }
}
