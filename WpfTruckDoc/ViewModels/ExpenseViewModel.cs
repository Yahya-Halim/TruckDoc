using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DataDomain;
using LogicLayer;
using LogicLayerInterface;
using Microsoft.Win32;

namespace WpfTruckDoc.ViewModels
{
    public class ExpenseViewModel : INotifyPropertyChanged
    {
        private readonly IExpenseManager _expenseManager;

        public ExpenseViewModel()
        {
            _expenseManager = new ExpenseManager();
            Categories = new ObservableCollection<string> { "Fuel", "BOL", "RC", "Receipt", "Invoice" };
            FilterCategories = new ObservableCollection<string> { "All", "Fuel", "BOL", "RC", "Receipt", "Invoice" };
            FilterStatuses = new ObservableCollection<string> { "Active", "Deactivated", "All" };
            Expenses = new ObservableCollection<Expense>();
            AllExpenses = new ObservableCollection<Expense>();
            CurrentExpense = new Expense { DateAdded = DateTime.Now };
            LoadExpenses();
        }

        private ObservableCollection<Expense> _expenses = null!;
        public ObservableCollection<Expense> Expenses
        {
            get => _expenses;
            set { _expenses = value; OnPropertyChanged(); }
        }

        private Expense _currentExpense = null!;
        public Expense CurrentExpense
        {
            get => _currentExpense;
            set { _currentExpense = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Categories { get; }
        public ObservableCollection<string> FilterCategories { get; }
        public ObservableCollection<string> FilterStatuses { get; }

        private ObservableCollection<Expense> _allExpenses = null!;
        public ObservableCollection<Expense> AllExpenses
        {
            get => _allExpenses;
            set { _allExpenses = value; OnPropertyChanged(); }
        }

        private string? _filterDriverName;
        public string? FilterDriverName
        {
            get => _filterDriverName;
            set { _filterDriverName = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _filterCompany;
        public string? FilterCompany
        {
            get => _filterCompany;
            set { _filterCompany = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string _filterCategory = "All";
        public string FilterCategory
        {
            get => _filterCategory;
            set { _filterCategory = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string _filterStatus = "Active";
        public string FilterStatus
        {
            get => _filterStatus;
            set { _filterStatus = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private string? _selectedFile;
        public string? SelectedFile
        {
            get => _selectedFile;
            set { _selectedFile = value; OnPropertyChanged(); }
        }

        public ICommand SelectFileCommand => new RelayCommand(_ => SelectFile());
        public ICommand SaveExpenseCommand => new RelayCommand(_ => SaveExpense());
        public ICommand NewExpenseCommand => new RelayCommand(_ => NewExpense());
        public ICommand DeactivateExpenseCommand => new RelayCommand(p => DeactivateExpense(p));
        public ICommand DeleteExpenseCommand => new RelayCommand(p => DeleteExpense(p));
        public ICommand ClearFiltersCommand => new RelayCommand(_ => ClearFilters());
        public ICommand ViewFileCommand => new RelayCommand(p => ViewFile(p));
        public ICommand OpenFileLocationCommand => new RelayCommand(p => OpenFileLocation(p));
        public ICommand EditExpenseCommand => new RelayCommand(p => EditExpense(p));

        private void LoadExpenses()
        {
            var list = _expenseManager.GetAllExpenses();
            AllExpenses = new ObservableCollection<Expense>(list);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = AllExpenses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(FilterDriverName))
            {
                filtered = filtered.Where(e => e.DriverName.Contains(FilterDriverName, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(FilterCompany))
            {
                filtered = filtered.Where(e => e.Company.Contains(FilterCompany, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(FilterCategory) && FilterCategory != "All")
            {
                filtered = filtered.Where(e => e.Category.Equals(FilterCategory, StringComparison.OrdinalIgnoreCase));
            }

            // Apply status filter
            if (FilterStatus == "Active")
            {
                filtered = filtered.Where(e => e.IsActive);
            }
            else if (FilterStatus == "Deactivated")
            {
                filtered = filtered.Where(e => !e.IsActive);
            }
            // If "All", no status filter is applied

            Expenses = new ObservableCollection<Expense>(filtered);
        }

        private void ClearFilters()
        {
            FilterDriverName = null;
            FilterCompany = null;
            FilterCategory = "All";
            FilterStatus = "Active";
        }

        private void SelectFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Allowed Files (*.jpg;*.png;*.pdf)|*.jpg;*.png;*.pdf|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                SelectedFile = openFileDialog.FileName;
                
                // Ensure CurrentExpense is not null before setting properties
                if (CurrentExpense != null)
                {
                    CurrentExpense.FileName = Path.GetFileName(SelectedFile);
                    CurrentExpense.FilePath = SelectedFile;
                }
                else
                {
                    // Create a new expense if CurrentExpense is null
                    CurrentExpense = new Expense 
                    { 
                        DateAdded = DateTime.Now,
                        FileName = Path.GetFileName(SelectedFile),
                        FilePath = SelectedFile
                    };
                }
            }
        }

        private void SaveExpense()
        {
            try
            {
                // Ensure CurrentExpense is not null
                if (CurrentExpense == null)
                {
                    System.Windows.MessageBox.Show("No expense selected. Please create or select an expense first.", 
                        "No Expense Selected", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                // Validate each field individually and provide specific error messages
                if (string.IsNullOrWhiteSpace(CurrentExpense.DriverName))
                {
                    System.Windows.MessageBox.Show("Please fill out the Driver Name field.", 
                        "Required Field Missing", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(CurrentExpense.Company))
                {
                    System.Windows.MessageBox.Show("Please fill out the Company field.", 
                        "Required Field Missing", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(CurrentExpense.Category))
                {
                    System.Windows.MessageBox.Show("Please select a Category from the dropdown.", 
                        "Required Field Missing", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }

                // Move file if it's a new or changed file
                if (!string.IsNullOrEmpty(SelectedFile) && File.Exists(SelectedFile))
                {
                    try
                    {
                        string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        string newFileName = Guid.NewGuid().ToString() + Path.GetExtension(SelectedFile);
                        string destPath = Path.Combine(uploadsFolder, newFileName);
                        File.Copy(SelectedFile, destPath, true);

                        CurrentExpense.FileName = Path.GetFileName(SelectedFile);
                        CurrentExpense.FilePath = newFileName; // Store only the relative name or relative path
                    }
                    catch (Exception ex)
                    {
                        // Handle file copy error
                        System.Windows.MessageBox.Show("Error uploading file: " + ex.Message, 
                            "File Upload Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                        return;
                    }
                }

                bool success;
                try
                {
                    if (CurrentExpense.ExpenseId == 0)
                    {
                        success = _expenseManager.AddExpense(CurrentExpense);
                    }
                    else
                    {
                        success = _expenseManager.EditExpense(CurrentExpense);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Database error: " + ex.Message, 
                        "Database Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    return;
                }

                if (success)
                {
                    LoadExpenses();
                    NewExpense();
                    System.Windows.MessageBox.Show("Expense saved successfully!", 
                        "Success", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
                else
                {
                    System.Windows.MessageBox.Show("Failed to save expense. Please check your database connection and try again.", 
                        "Save Failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Unexpected error: " + ex.Message, 
                    "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void NewExpense()
        {
            CurrentExpense = new Expense { DateAdded = DateTime.Now };
            SelectedFile = null;
        }

        private void DeactivateExpense(object? parameter)
        {
            if (parameter is int id)
            {
                if (_expenseManager.DeleteExpense(id))
                {
                    LoadExpenses();
                }
            }
        }

        private void DeleteExpense(object? parameter)
        {
            if (parameter is int id)
            {
                var result = System.Windows.MessageBox.Show(
                    "Are you sure you want to permanently delete this expense? This action cannot be undone.",
                    "Confirm Delete",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    // For now, we'll use the same delete method, but this could be enhanced 
                    // to actually delete from database instead of just deactivating
                    if (_expenseManager.DeleteExpense(id))
                    {
                        LoadExpenses();
                        System.Windows.MessageBox.Show("Expense deleted successfully.", 
                            "Delete Complete", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("Failed to delete expense.", 
                            "Delete Failed", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ViewFile(object? parameter)
        {
            if (parameter is Expense expense && !string.IsNullOrEmpty(expense.FilePath))
            {
                try
                {
                    string fullPath = GetFullFilePath(expense.FilePath);
                    if (File.Exists(fullPath))
                    {
                        var viewerWindow = new FileViewerWindow();
                        viewerWindow.LoadFile(expense.FileName, fullPath);
                        viewerWindow.ShowDialog();
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("File not found: " + expense.FileName, 
                            "File Not Found", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Error opening file: " + ex.Message, 
                        "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show("No file attached to this expense.", 
                    "No File", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void OpenFileLocation(object? parameter)
        {
            if (parameter is Expense expense && !string.IsNullOrEmpty(expense.FilePath))
            {
                try
                {
                    string fullPath = GetFullFilePath(expense.FilePath);
                    if (File.Exists(fullPath))
                    {
                        Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{fullPath}\"") { UseShellExecute = true });
                    }
                    else
                    {
                        System.Windows.MessageBox.Show("File not found: " + expense.FileName, 
                            "File Not Found", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Error opening file location: " + ex.Message, 
                        "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                }
            }
            else
            {
                System.Windows.MessageBox.Show("No file attached to this expense.", 
                    "No File", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
        }

        private void EditExpense(object? parameter)
        {
            if (parameter is Expense expense)
            {
                CurrentExpense = expense;
            }
        }

        private string GetFullFilePath(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return string.Empty;

            // If it's already a full path, return as is
            if (Path.IsPathRooted(filePath))
                return filePath;

            // If it's a relative path, combine with uploads folder
            string uploadsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads");
            return Path.Combine(uploadsFolder, filePath);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object? parameter) => _execute(parameter);
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
