using PublicTransport.Models;
using PublicTransportExtended.Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace PublicTransport.ViewModel
{
    public class LogViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<LogEntry> _logs;
        private LogEntry _selectedLog;
        private string _filterLevel;
        private string _filterCategory;
        private DateTime? _filterFromDate;
        private DateTime? _filterToDate;

        public LogViewModel()
        {
            _logs = new ObservableCollection<LogEntry>();
        }

        public ObservableCollection<LogEntry> Logs
        {
            get { return _logs; }
            set { _logs = value; OnPropertyChanged(nameof(Logs)); }
        }

        public LogEntry SelectedLog
        {
            get { return _selectedLog; }
            set { _selectedLog = value; OnPropertyChanged(nameof(SelectedLog)); }
        }

        public string FilterLevel
        {
            get { return _filterLevel; }
            set { _filterLevel = value; OnPropertyChanged(nameof(FilterLevel)); }
        }

        public string FilterCategory
        {
            get { return _filterCategory; }
            set { _filterCategory = value; OnPropertyChanged(nameof(FilterCategory)); }
        }

        public DateTime? FilterFromDate
        {
            get { return _filterFromDate; }
            set { _filterFromDate = value; OnPropertyChanged(nameof(FilterFromDate)); }
        }

        public DateTime? FilterToDate
        {
            get { return _filterToDate; }
            set { _filterToDate = value; OnPropertyChanged(nameof(FilterToDate)); }
        }

        // Празни методи, за да не гърми, докато Вадим не си оправи кръговата зависимост
        public void RefreshLogs() { }
        public void DeleteSelectedLog() { }
        public void DeleteAllLogs() { }
        public void PrintLogsSummary() { }
        public List<string> GetAvailableLevels() { return new List<string>(); }
        public List<string> GetAvailableCategories() { return new List<string>(); }

        private ICommand _refreshLogsCommand;
        private ICommand _deleteSelectedLogCommand;
        private ICommand _deleteAllLogsCommand;
        private ICommand _clearFiltersCommand;
        private ICommand _showStatisticsCommand;

        public ICommand RefreshLogsCommand => _refreshLogsCommand ??= new RelayCommand(_ => RefreshLogs());
        public ICommand DeleteSelectedLogCommand => _deleteSelectedLogCommand ??= new RelayCommand(_ => DeleteSelectedLog(), _ => SelectedLog != null);
        public ICommand DeleteAllLogsCommand => _deleteAllLogsCommand ??= new RelayCommand(_ => DeleteAllLogs());
        public ICommand ClearFiltersCommand => _clearFiltersCommand ??= new RelayCommand(_ => { });
        public ICommand ShowStatisticsCommand => _showStatisticsCommand ??= new RelayCommand(_ => { });

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}