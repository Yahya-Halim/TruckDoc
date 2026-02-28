using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DataDomain
{
    public class Expense : INotifyPropertyChanged
    {
        private int _expenseId;
        private string _driverName = string.Empty;
        private string _category = string.Empty;
        private string _fileName = string.Empty;
        private string _filePath = string.Empty;
        private DateTime _dateAdded;
        private string _company = string.Empty;
        private bool _isActive;

        public int ExpenseId
        {
            get => _expenseId;
            set { _expenseId = value; OnPropertyChanged(); }
        }

        public string DriverName
        {
            get => _driverName;
            set { _driverName = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(); }
        }

        public string FileName
        {
            get => _fileName;
            set { _fileName = value; OnPropertyChanged(); }
        }

        public string FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(); }
        }

        public DateTime DateAdded
        {
            get => _dateAdded;
            set { _dateAdded = value; OnPropertyChanged(); }
        }

        public string Company
        {
            get => _company;
            set { _company = value; OnPropertyChanged(); }
        }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
