using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;

namespace Organizer
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private DateTime _selectedDate;
        private string _newEventTitle;
        private string _newEventDescription;
        private EventItem _selectedEvent;

        public TimeSpan NewStartTime { get; set; } = new TimeSpan(12, 0, 0);
        public TimeSpan NewEndTime { get; set; } = new TimeSpan(13, 0, 0);

        private string _filePath = "events.txt";

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
                UpdateEventsForSelectedDate();
            }
        }

        public string NewEventTitle
        {
            get => _newEventTitle;
            set { _newEventTitle = value; OnPropertyChanged(nameof(NewEventTitle)); }
        }

        public string NewEventDescription
        {
            get => _newEventDescription;
            set { _newEventDescription = value; OnPropertyChanged(nameof(NewEventDescription)); }
        }

        public EventItem SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                _selectedEvent = value;
                OnPropertyChanged(nameof(SelectedEvent));

                if (_selectedEvent != null)
                {
                    NewEventTitle = _selectedEvent.Title;
                    NewEventDescription = _selectedEvent.Description;
                    NewStartTime = _selectedEvent.StartTime;
                    NewEndTime = _selectedEvent.EndTime;
                    OnPropertyChanged(nameof(NewStartTime));
                    OnPropertyChanged(nameof(NewEndTime));
                }
            }
        }

        public ObservableCollection<EventItem> AllEvents { get; set; } = new();
        public ObservableCollection<EventItem> EventsForSelectedDate { get; set; } = new();

        public ICommand AddEventCommand { get; }
        public ICommand RemoveEventCommand { get; }
        public ICommand EditEventCommand { get; }

        public MainViewModel()
        {
            LoadFromFile();
            SelectedDate = DateTime.Today;

            AddEventCommand = new RelayCommand(AddEvent);
            RemoveEventCommand = new RelayCommand(RemoveEvent);
            EditEventCommand = new RelayCommand(EditEvent);
        }

        private void AddEvent(object obj)
        {
            AllEvents.Add(new EventItem
            {
                Date = SelectedDate,
                Title = NewEventTitle,
                Description = NewEventDescription,
                StartTime = NewStartTime,
                EndTime = NewEndTime
            });

            UpdateEventsForSelectedDate();
            SaveToFile();
        }

        private void RemoveEvent(object obj)
        {
            if (SelectedEvent != null)
            {
                AllEvents.Remove(SelectedEvent);
                UpdateEventsForSelectedDate();
                SaveToFile();
            }
        }

        private void EditEvent(object obj)
        {
            if (SelectedEvent != null)
            {
                SelectedEvent.Title = NewEventTitle;
                SelectedEvent.Description = NewEventDescription;
                SelectedEvent.StartTime = NewStartTime;
                SelectedEvent.EndTime = NewEndTime;

                UpdateEventsForSelectedDate();
                SaveToFile();
            }
        }

        private void UpdateEventsForSelectedDate()
        {
            EventsForSelectedDate.Clear();

            foreach (var e in AllEvents.Where(x => x.Date.Date == SelectedDate.Date)
                                       .OrderBy(x => x.StartTime))
            {
                EventsForSelectedDate.Add(e);
            }
        }

        private void SaveToFile()
        {
            using StreamWriter sw = new StreamWriter(_filePath);

            foreach (var e in AllEvents)
            {
                sw.WriteLine($"{e.Date:yyyy-MM-dd}|{e.StartTime:hh\\:mm}|{e.EndTime:hh\\:mm}|{e.Title}|{e.Description}");
            }
        }

        private void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;

            var lines = File.ReadAllLines(_filePath);

            foreach (var line in lines)
            {
                var p = line.Split('|');
                if (p.Length != 5) continue;

                AllEvents.Add(new EventItem
                {
                    Date = DateTime.Parse(p[0]),
                    StartTime = TimeSpan.Parse(p[1]),
                    EndTime = TimeSpan.Parse(p[2]),
                    Title = p[3],
                    Description = p[4]
                });
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        public RelayCommand(Action<object> exec) => _execute = exec;

        public bool CanExecute(object parameter) => true;
        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged { add { } remove { } }
    }
}
