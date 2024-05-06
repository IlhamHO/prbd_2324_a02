using Azure;
using Microsoft.EntityFrameworkCore;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;
using Operation = prbd_2324_a02.Model.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddOperationRepartitionViewModel : ViewModelCommon
    {
        //Propriétés
        public Repartition Repartition { get; set; }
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
        public bool IsNew { get; set; }
        public Operation Operation { get; set; }
        public ICommand CheckedWeightCommand { get; }
        public ICommand UpDownCommand { get; }
        public event Action<string> NotifyParent;
        
        //Constructeur
        public DialogAddOperationRepartitionViewModel(User participant, Operation operation, bool isNew) {
            Repartition = new Repartition();
            IsNew = isNew;
            Participant = participant;
            Operation = operation;
            if(Participant != null && Operation.OperationId != 0 && Operation != null){
                Console.WriteLine("Operation dans repartition : " + Operation.OperationId);
                Console.WriteLine("Participant dans repartition : " + Participant.UserId);
                var repartition = Repartition.GetByKey(Operation.OperationId, Participant.UserId);
                if(repartition != null) {
                    Weight = repartition.Weight;
                    Console.WriteLine("le poids s'il existe est : " + Weight) ;
                } else {
                    Weight = 1;
                }
            } else {
                Weight = 1;
            }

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
            Repartition existingRepartition = Context.Repartitions.FirstOrDefault(r => r.UserId == Participant.UserId && r.OperationId == operationId);

            if (existingRepartition != null) {
                Context.Entry(existingRepartition).State = EntityState.Deleted;
            }

            Repartition newRepartition = new Repartition {
                OperationId = operationId,
                UserId = Participant.UserId,
                Weight = Weight
            };

            Context.Add(newRepartition);
            Context.SaveChanges();
            RaisePropertyChanged();
        }
    }
}