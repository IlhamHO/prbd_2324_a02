using Azure;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;
using Operation = prbd_2324_a02.Model.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddOperationRepartitionViewModel : ViewModelCommon
    {
        //Propriétés
        private User _participant;
        public User Participant {
            get => _participant;
            set => SetProperty(ref _participant, value);
        }
        private bool _isCheckedWeight;
        public bool IsCheckedWeight {
            get => _isCheckedWeight;
            set => SetProperty(ref _isCheckedWeight, value);
        }

        private int _weight;

        public int Weight {
            get => _weight;
            set => SetProperty(ref _weight, value);
        }
        
        public ICommand CheckedWeightCommand { get; }
        public ICommand UpDownCommand { get; }
        
        //Constructeur
        public DialogAddOperationRepartitionViewModel(User participant) {
            Participant = participant;
            Weight = 0;
            CheckedWeightCommand = new RelayCommand(CheckedWeightExecute);
            UpDownCommand = new RelayCommand<int>(UpDownExecute);

        }
        
        //Méthode
        private void CheckedWeightExecute() {
            Console.WriteLine("IsCheckedWeight : " + IsCheckedWeight);
        }

        private void UpDownExecute(int newValue) {
            Console.WriteLine("Weight = " + Weight + " / Value : " + newValue);
        }
    }
}