using Calendar.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Calendar.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DateModel> Dates { get; set; } = new();
        public ObservableCollection<Note> Notes { get; set; } = new();

        private DateTime _currentMonth = DateTime.Today;
        public string CurrentMonthText => _currentMonth.ToString("MMMM yyyy");

        public ICommand NextMonthCommand { get; }
        public ICommand PrevMonthCommand { get; }
        public ICommand AddNoteCommand { get; }

        public MainViewModel()
        {
            NextMonthCommand = new RelayCommand(_ => ChangeMonth(1));
            PrevMonthCommand = new RelayCommand(_ => ChangeMonth(-1));
            AddNoteCommand = new RelayCommand(AddNote);

            GenerateCalendar();
        }

        private void ChangeMonth(int delta)
        {
            _currentMonth = _currentMonth.AddMonths(delta);
            GenerateCalendar();
            OnPropertyChanged(nameof(CurrentMonthText));
        }

        private void GenerateCalendar()
        {
            Dates.Clear();

            var firstDay = new DateTime(_currentMonth.Year, _currentMonth.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(_currentMonth.Year, _currentMonth.Month);

            int offset = (int)firstDay.DayOfWeek;

            for (int i = 0; i < offset; i++)
                Dates.Add(new DateModel { Date = DateTime.MinValue, IsCurrentMonth = false });

            for (int day = 1; day <= daysInMonth; day++)
            {
                Dates.Add(new DateModel
                {
                    Date = new DateTime(_currentMonth.Year, _currentMonth.Month, day),
                    IsCurrentMonth = true
                });
            }
        }

        private void AddNote(object parameter)
        {
            if (parameter is DateModel dateModel && dateModel.IsCurrentMonth)
            {
                var window = new AddNoteWindow(dateModel.Date);
                if (window.ShowDialog() == true)
                {
                    Notes.Add(new Note
                    {
                        Date = dateModel.Date,
                        Text = window.NoteText
                    });
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}