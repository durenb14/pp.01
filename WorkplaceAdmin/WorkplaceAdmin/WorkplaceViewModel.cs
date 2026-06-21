using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace WorkplaceAdmin
{
    public class WorkplaceViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Workplace> Workplaces { get; set; }
        private Workplace _selectedWorkplace;
        public Workplace SelectedWorkplace
        {
            get => _selectedWorkplace;
            set
            {
                _selectedWorkplace = value;
                OnPropertyChanged();
                if (_selectedWorkplace != null)
                {
                    InputRoom = _selectedWorkplace.RoomNumber;
                    InputDepartment = _selectedWorkplace.Department;
                    InputEmployee = _selectedWorkplace.AssignedEmployee;
                    InputEquipment = _selectedWorkplace.Equipment;
                }
            }
        }
        private string _inputRoom;
        public string InputRoom { get => _inputRoom; set { _inputRoom = value; OnPropertyChanged(); } }
        private string _inputDepartment;
        public string InputDepartment { get => _inputDepartment; set { _inputDepartment = value; OnPropertyChanged(); } }
        private string _inputEmployee;
        public string InputEmployee { get => _inputEmployee; set { _inputEmployee = value; OnPropertyChanged(); } }
        private string _inputEquipment;
        public string InputEquipment { get => _inputEquipment; set { _inputEquipment = value; OnPropertyChanged(); } }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public WorkplaceViewModel()
        {
            Workplaces = new ObservableCollection<Workplace>
            {
                new Workplace { Id = 1, RoomNumber = "404-А", Department = "IT-отдел", AssignedEmployee = "Иванов И.И.", Equipment = "PC, 2 Монитора" },
                new Workplace { Id = 2, RoomNumber = "202", Department = "Бухгалтерия", AssignedEmployee = "Петрова А.С.", Equipment = "Ноутбук, Принтер" }
            };

            AddCommand = new RelayCommand(obj => AddWorkplace());
            UpdateCommand = new RelayCommand(obj => UpdateWorkplace(), obj => SelectedWorkplace != null);
            DeleteCommand = new RelayCommand(obj => DeleteWorkplace(), obj => SelectedWorkplace != null);
        }
        private void AddWorkplace()
        {
            int newId = Workplaces.Count > 0 ? Workplaces[Workplaces.Count - 1].Id + 1 : 1;
            Workplaces.Add(new Workplace
            {
                Id = newId,
                RoomNumber = InputRoom,
                Department = InputDepartment,
                AssignedEmployee = InputEmployee,
                Equipment = InputEquipment
            });
            ClearInputs();
        }
        private void UpdateWorkplace()
        {
            if (SelectedWorkplace != null)
            {
                SelectedWorkplace.RoomNumber = InputRoom;
                SelectedWorkplace.Department = InputDepartment;
                SelectedWorkplace.AssignedEmployee = InputEmployee;
                SelectedWorkplace.Equipment = InputEquipment;
            }
        }
        private void DeleteWorkplace()
        {
            if (SelectedWorkplace != null)
            {
                Workplaces.Remove(SelectedWorkplace);
                ClearInputs();
            }
        }
        private void ClearInputs()
        {
            InputRoom = string.Empty;
            InputDepartment = string.Empty;
            InputEmployee = string.Empty;
            InputEquipment = string.Empty;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}