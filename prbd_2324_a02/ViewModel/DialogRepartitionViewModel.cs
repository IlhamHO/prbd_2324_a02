using Azure;
using Microsoft.EntityFrameworkCore;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;
using Operation = prbd_2324_a02.Model.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class DialogRepartitionViewModel : ViewModelCommon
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

        private string _widthWeight;
        public string WidthWeight {
            get => _widthWeight;
            set => SetProperty(ref _widthWeight, value);
        }
        public bool IsNew { get; set; }
        public bool IsNewTemplate { get; set; }
        public Operation Operation { get; set; }
        public ICommand CheckedWeightCommand { get; }
        public ICommand UpDownCommand { get; }
        public event Action<string> NotifyParent;

        //Constructeur
        public DialogRepartitionViewModel(User participant, bool isNew, int weight){
            IsNew = isNew;
            Participant = participant;
            Weight = weight;
        }
        public DialogRepartitionViewModel(User participant, Operation operation, bool isNew, int weight) {
            Repartition = new Repartition();
            IsNew = isNew;
            Participant = participant;
            Operation = operation;
            WidthWeight = "80";
            if(Participant != null && Operation.OperationId != 0 && Operation != null){
                var repartition = Repartition.GetByKey(Operation.OperationId, Participant.UserId);
                if(repartition != null) {
                    Weight = repartition.Weight;
                    Console.WriteLine("le poids s'il existe est : " + Weight) ;
                } else {
                    Weight = weight;
                }
            } else {
                Weight = weight;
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

        public DialogRepartitionViewModel(User participant, Operation operation, bool isNew, int weight, bool isNewTemplate) : this(participant, operation, isNew, weight) {
            Operation = operation;
            IsNewTemplate = isNewTemplate;
        }
        
        //Méthode
        private void CheckedWeightExecute() {
            AmountParticipantVisibility = (Weight == 0 || IsNewTemplate) ? "Hidden" : "Visible";
            Weight = (IsCheckedWeight) ? 1 : 0;
        }
        private void UpDown() {
            AmountParticipantVisibility = (Weight == 0 || IsNewTemplate) ? "Hidden" : "Visible";
            IsCheckedWeight = (Weight != 0);
        }

        public void WeightCollapse(bool value) {
            AmountParticipantVisibility = (value || IsNewTemplate) ? "Collapsed" : "Visible";
            WidthWeight = (value) ? "Auto" : "80";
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

        public void saveTemplateItem(int templateId) {
            Template_Item existingTemplateItem = Context.Template_Items.FirstOrDefault(t => t.UserId == Participant.UserId && t.TemplateId == templateId);

            if (existingTemplateItem != null) {
                Context.Entry(existingTemplateItem).State = EntityState.Deleted;
            }

            Template_Item newTemplateItem = new Template_Item() {
                TemplateId = templateId,
                UserId = Participant.UserId,
                Weight = Weight
            };

            Context.Add(newTemplateItem);
            Context.SaveChanges();
            RaisePropertyChanged();
            NotifyColleagues(App.Messages.MSG_TEMPLATE_CHANGED);
        }

        public void updateTemplateItem(int templateId) {
            // Rechercher l'élément de template existant
            var existingTemplateItem = Context.Template_Items.FirstOrDefault(t => t.UserId == Participant.UserId && t.TemplateId == templateId);

            if (existingTemplateItem != null) {
                // Mettre à jour les propriétés nécessaires
                existingTemplateItem.Weight = Weight;
                Context.Update(existingTemplateItem);
            } else {
                // Si l'élément de template n'existe pas, le créer
                Template_Item newTemplateItem = new Template_Item() {
                    TemplateId = templateId,
                    UserId = Participant.UserId,
                    Weight = Weight
                };
                Context.Add(newTemplateItem);
            }
        }
    }
}