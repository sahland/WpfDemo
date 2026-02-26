using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfDemo.Models {
    public class TaskItem : INotifyPropertyChanged {
        private string _description;
        private bool _isCompleted;

        public string Description {
            get => _description;
            set {
                _description = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted {
            get => _isCompleted;
            set {
                _isCompleted = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
