using Calendar.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace Calendar.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<DateModel> Dates { get; set; } = new();
        public ObservableCollection<Note> Notes { get; set; } = new();

        private DateTime _currentMonth = DateTime.Today;
        public string CurrentMonthText => _currentMonth.ToString("MMMM yyyy");

        private DateModel _selectedDate;

        private string _currentNoteText;
        public string CurrentNoteText
        {
            get => _currentNoteText;
            set
            {
                _currentNoteText = value;
                OnPropertyChanged(nameof(CurrentNoteText));
            }
        }

        public string SelectedDateText => _selectedDate != null
            ? $"{_selectedDate.Date:dd.MM.yyyy}"
            : "Выберите день в календаре";

        public ICommand NextMonthCommand { get; }
        public ICommand PrevMonthCommand { get; }

        public ICommand SelectDayCommand { get; }
        public ICommand SaveNoteCommand { get; }

        public MainViewModel()
        {
            NextMonthCommand = new RelayCommand(_ => ChangeMonth(1));
            PrevMonthCommand = new RelayCommand(_ => ChangeMonth(-1));

            SelectDayCommand = new RelayCommand(SelectDay);
            SaveNoteCommand = new RelayCommand(SaveNote);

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
            if (offset == 0) offset = 7;
            offset -= 1;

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

        private void SelectDay(object parameter)
        {
            if (parameter is DateModel dateModel && dateModel.IsCurrentMonth)
            {
                _selectedDate = dateModel;
                OnPropertyChanged(nameof(SelectedDateText));

                var existingNote = Notes.FirstOrDefault(n => n.Date.Date == dateModel.Date.Date);

                CurrentNoteText = existingNote != null ? existingNote.Text : string.Empty;
            }
        }

        private void SaveNote(object parameter)
        {
            if (_selectedDate == null) return;

            var existingNote = Notes.FirstOrDefault(n => n.Date.Date == _selectedDate.Date.Date);

            if (existingNote != null)
            {
                existingNote.Text = CurrentNoteText;
            }
            else if (!string.IsNullOrWhiteSpace(CurrentNoteText))
            {
                Notes.Add(new Note
                {
                    Date = _selectedDate.Date,
                    Text = CurrentNoteText
                });
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}