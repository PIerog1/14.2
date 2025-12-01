using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp5
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            BindingContext = new User();
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }
    }
    public class User : INotifyPropertyChanged
    {
        private string IFirstName = "piernik";
        private string ILastName = "pierniczek";
        private string IEmail = "ciapaci@gmail.com";
        private int IAge = 28;

        public string FirstName
        {
            get => IFirstName;
            set
            {
                IFirstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }
        public string LastName
        {
            get => ILastName;
            set
            {
                ILastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }
        public string Email
        {
            get => IEmail;
            set
            {
                IEmail = value;
                OnPropertyChanged(nameof(Email));
            }
        }
        public int Age
        {
            get => IAge;
            set
            {
                IAge = value;
                OnPropertyChanged(nameof(Age));
            }
        }
        public User()
        {
            ChangeDataCommand = new RelayCommand(ChangeData);
        }
        public ICommand ChangeDataCommand { get; }
        private void ChangeData()
        {
            FirstName = "Jan";
            LastName = "Kowalski";
            Email = "losowyV2@gmail.com";
            Age = 25;
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public event EventHandler? CanExecuteChanged;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute();

        public void Execute(object? parameter) => _execute();

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

}