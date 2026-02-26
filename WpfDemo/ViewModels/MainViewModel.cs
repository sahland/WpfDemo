using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfDemo.Helpers;
using WpfDemo.Models;

namespace WpfDemo.ViewModels {
    public class MainViewModel : INotifyPropertyChanged {
        private string _newTaskDescription;
        private TaskItem _selectedTask;

        public ObservableCollection<TaskItem> Tasks { get; }

        public string NewTaskDescription {
            get => _newTaskDescription;
            set {
                _newTaskDescription = value;
                OnPropertyChanged();
                (AddTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TaskItem SelectedTask {
            get => _selectedTask;
            set {
                _selectedTask = value;
                OnPropertyChanged();
                (RemoveTaskCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (MarkCompletedCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand RemoveTaskCommand { get; }
        public ICommand MarkCompletedCommand { get; }

        public int IncompleteCount => Tasks.Count(t => !t.IsCompleted);

        public MainViewModel() {
            Tasks = new ObservableCollection<TaskItem>();
            Tasks.CollectionChanged += Tasks_CollectionChanged;

            AddTaskCommand = new RelayCommand(AddTask, CanAddTask);
            RemoveTaskCommand = new RelayCommand(RemoveTask, CanRemoveTask);
            MarkCompletedCommand = new RelayCommand(MarkCompleted, CanMarkCompleted);

            AddInitialTasks();
        }

        private void AddInitialTasks() {
            var task1 = new TaskItem { Description = "Task_1", IsCompleted = false };
            var task2 = new TaskItem { Description = "Task_2", IsCompleted = true };
            var task3 = new TaskItem { Description = "Task_3", IsCompleted = false };

            task1.PropertyChanged += Task_PropertyChanged;
            task2.PropertyChanged += Task_PropertyChanged;
            task3.PropertyChanged += Task_PropertyChanged;

            Tasks.Add(task1);
            Tasks.Add(task2);
            Tasks.Add(task3);
        }

        private void Tasks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            if(e.NewItems != null)
                foreach(TaskItem task in e.NewItems)
                    task.PropertyChanged += Task_PropertyChanged;

            if(e.OldItems != null)
                foreach(TaskItem task in e.OldItems)
                    task.PropertyChanged -= Task_PropertyChanged;

            OnPropertyChanged(nameof(IncompleteCount));
        }

        private void Task_PropertyChanged(object sender, PropertyChangedEventArgs e) {
            if(e.PropertyName == nameof(TaskItem.IsCompleted))
                OnPropertyChanged(nameof(IncompleteCount));
        }

        private void AddTask(object parameter) {
            if(!string.IsNullOrWhiteSpace(NewTaskDescription)) {
                var newTask = new TaskItem { Description = NewTaskDescription, IsCompleted = false };
                newTask.PropertyChanged += Task_PropertyChanged;
                Tasks.Add(newTask);
                NewTaskDescription = string.Empty;
            }
        }

        private bool CanAddTask(object parameter) => !string.IsNullOrWhiteSpace(NewTaskDescription);

        private void RemoveTask(object parameter) {
            if(SelectedTask != null) {
                SelectedTask.PropertyChanged -= Task_PropertyChanged;
                Tasks.Remove(SelectedTask);
            }
        }

        private bool CanRemoveTask(object parameter) => SelectedTask != null;

        private void MarkCompleted(object parameter) {
            if(SelectedTask != null)
                SelectedTask.IsCompleted = !SelectedTask.IsCompleted;
        }

        private bool CanMarkCompleted(object parameter) => SelectedTask != null;

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
