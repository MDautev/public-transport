using PublicTransport.Models;
using PublicTransportExtended.Loggers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace PublicTransportExtended.ViewModel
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
            RefreshLogs();
        }

        public ObservableCollection<LogEntry> Logs
        {
            get { return _logs; }
            set
            {
                _logs = value;
                OnPropertyChanged(nameof(Logs));
            }
        }

        public LogEntry SelectedLog
        {
            get { return _selectedLog; }
            set
            {
                _selectedLog = value;
                OnPropertyChanged(nameof(SelectedLog));
            }
        }

        public string FilterLevel
        {
            get { return _filterLevel; }
            set
            {
                _filterLevel = value;
                OnPropertyChanged(nameof(FilterLevel));
                RefreshLogs();
            }
        }

        public string FilterCategory
        {
            get { return _filterCategory; }
            set
            {
                _filterCategory = value;
                OnPropertyChanged(nameof(FilterCategory));
                RefreshLogs();
            }
        }

        public DateTime? FilterFromDate
        {
            get { return _filterFromDate; }
            set
            {
                _filterFromDate = value;
                OnPropertyChanged(nameof(FilterFromDate));
                RefreshLogs();
            }
        }

        public DateTime? FilterToDate
        {
            get { return _filterToDate; }
            set
            {
                _filterToDate = value;
                OnPropertyChanged(nameof(FilterToDate));
                RefreshLogs();
            }
        }

        public void RefreshLogs()
        {
            var allLogs = DatabaseLogger.GetAllLogs();

            // Прилагане на филтри
            var filtered = allLogs.AsEnumerable();

            if (!string.IsNullOrEmpty(FilterLevel))
            {
                filtered = filtered.Where(l => l.GetLevel() == FilterLevel);
            }

            if (!string.IsNullOrEmpty(FilterCategory))
            {
                filtered = filtered.Where(l => l.GetCategory().Contains(FilterCategory, StringComparison.OrdinalIgnoreCase));
            }

            if (FilterFromDate.HasValue)
            {
                filtered = filtered.Where(l => l.GetTimestamp() >= FilterFromDate.Value);
            }

            if (FilterToDate.HasValue)
            {
                filtered = filtered.Where(l => l.GetTimestamp() <= FilterToDate.Value);
            }

            Logs.Clear();
            foreach (var log in filtered.OrderByDescending(l => l.GetTimestamp()))
            {
                Logs.Add(log);
            }
        }

        public void DeleteSelectedLog()
        {
            if (SelectedLog != null)
            {
                DatabaseLogger.DeleteLog(SelectedLog.GetId());
                RefreshLogs();
            }
        }

        public void DeleteAllLogs()
        {
            DatabaseLogger.DeleteLogsByCriterion(l => true);
            RefreshLogs();
        }

        public void PrintLogsSummary()
        {
            DatabaseLogger.PrintLogsSummary();
        }

        public List<string> GetAvailableLevels()
        {
            return DatabaseLogger.GetAllLogs()
                .Select(l => l.GetLevel())
                .Distinct()
                .ToList();
        }

        public List<string> GetAvailableCategories()
        {
            return DatabaseLogger.GetAllLogs()
                .Select(l => l.GetCategory())
                .Distinct()
                .ToList();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ICommand _refreshLogsCommand;
        private ICommand _deleteSelectedLogCommand;
        private ICommand _deleteAllLogsCommand;
        private ICommand _clearFiltersCommand;
        private ICommand _showStatisticsCommand;

        public ICommand RefreshLogsCommand => _refreshLogsCommand ??= new RelayCommand(_ => RefreshLogs());
        public ICommand DeleteSelectedLogCommand => _deleteSelectedLogCommand ??= new RelayCommand(_ => DeleteSelectedLog(), _ => SelectedLog != null);
        public ICommand DeleteAllLogsCommand => _deleteAllLogsCommand ??= new RelayCommand(_ => DeleteAllLogs());
        public ICommand ClearFiltersCommand => _clearFiltersCommand ??= new RelayCommand(_ => ClearFilters());
        public ICommand ShowStatisticsCommand => _showStatisticsCommand ??= new RelayCommand(_ => ShowStatistics());

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
}
