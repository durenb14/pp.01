using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WorkplaceAdmin
{
    public class Workplace : INotifyPropertyChanged
    {
        private int _id;
        private string _roomNumber;
        private string _department;
        private string _assignedEmployee;
        private string _equipment;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }
        public string RoomNumber
        {
            get => _roomNumber;
            set { _roomNumber = value; OnPropertyChanged(); }
        }
        public string Department
        {
            get => _department;
            set { _department = value; OnPropertyChanged(); }
        }
        public string AssignedEmployee
        {
            get => _assignedEmployee;
            set { _assignedEmployee = value; OnPropertyChanged(); }
        }
        public string Equipment
        {
            get => _equipment;
            set { _equipment = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
