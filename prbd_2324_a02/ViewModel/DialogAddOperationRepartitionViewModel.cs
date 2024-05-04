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

        private double _amountByWeight;
        public double AmountByWeight {
            get => _amountByWeight;
            set => SetProperty(ref _amountByWeight, value*Weight);
        }

        private string _amountParticipantVisibility;
        public string AmountParticipantVisibility {
            get => _amountParticipantVisibility;
            set => SetProperty(ref _amountParticipantVisibility, value);
        }
        public ICommand CheckedWeightCommand { get; }
        public ICommand UpDownCommand { get; }
        public event Action<string> NotifyParent;
        
        //Constructeur
        public DialogAddOperationRepartitionViewModel(User participant) {
            Participant = participant;
            Weight = 1;
            IsCheckedWeight = true;
            AmountByWeight = 0.00;
            AmountParticipantVisibility = "Visible";
            CheckedWeightCommand = new RelayCommand(CheckedWeightExecute);
            UpDownCommand = new RelayCommand(() => {
                NotifyParent?.Invoke("Je suis un test de " + Participant.FullName);
                UpDown();
            });
        }
        
        //Méthode
        private void CheckedWeightExecute() {
            AmountParticipantVisibility = (Weight == 0) ? "Hidden" : "Visible";
            Weight = (IsCheckedWeight) ? 1 : 0;
        }
        private void UpDown() {
            AmountParticipantVisibility = (Weight == 0) ? "Hidden" : "Visible";
            IsCheckedWeight = (Weight != 0);
        }

        public void saveRepartition(int operationId) {
            using (var context = new PridContext()) {
                Repartition repartition = new Repartition(operationId, Participant.UserId, Weight);
                context.Add(repartition);
                context.SaveChanges();
                RaisePropertyChanged();
            }
        }
    }
}