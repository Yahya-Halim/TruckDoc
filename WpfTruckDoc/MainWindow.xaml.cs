using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfTruckDoc
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double _originalRowHeight = 40;
        private double _originalFontSize = 12;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ApplyListZoom()
        {
            // Check if zoom controls are initialized
            if (ListZoomSlider == null || ListZoomPercentageText == null || ExpensesDataGrid == null)
                return;

            double zoomLevel = ListZoomSlider.Value / 100.0;
            
            // Apply zoom to DataGrid row height
            ExpensesDataGrid.RowHeight = _originalRowHeight * zoomLevel;
            
            // Apply zoom to all text elements in DataGrid
            ApplyZoomToDataGridText(zoomLevel);
            
            // Update zoom percentage display
            ListZoomPercentageText.Text = $"{ListZoomSlider.Value:F0}%";
        }

        private void ApplyZoomToDataGridText(double zoomLevel)
        {
            if (ExpensesDataGrid == null)
                return;

            // Apply zoom to DataGrid font size
            ExpensesDataGrid.FontSize = _originalFontSize * zoomLevel;
            
            // Apply zoom to column headers
            foreach (var column in ExpensesDataGrid.Columns)
            {
                if (column is DataGridTextColumn textColumn)
                {
                    var style = new Style(typeof(TextBlock));
                    style.Setters.Add(new Setter(TextBlock.FontSizeProperty, _originalFontSize * zoomLevel));
                    textColumn.ElementStyle = style;
                }
            }
        }

        private void ListZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ApplyListZoom();
        }

        private void ListZoomInButton_Click(object sender, RoutedEventArgs e)
        {
            if (ListZoomSlider != null)
                ListZoomSlider.Value = Math.Min(ListZoomSlider.Value + 10, ListZoomSlider.Maximum);
        }

        private void ListZoomOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (ListZoomSlider != null)
                ListZoomSlider.Value = Math.Max(ListZoomSlider.Value - 10, ListZoomSlider.Minimum);
        }

        private void ResetZoomButton_Click(object sender, RoutedEventArgs e)
        {
            if (ListZoomSlider != null)
                ListZoomSlider.Value = 100;
        }

        // Helper method to find child controls
        public static T? FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
        {
            if (parent == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T && (string.IsNullOrEmpty(childName) || (child as FrameworkElement)?.Name == childName))
                {
                    return (T)child;
                }

                var childOfChild = FindChild<T>(child, childName);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }
    }
}
