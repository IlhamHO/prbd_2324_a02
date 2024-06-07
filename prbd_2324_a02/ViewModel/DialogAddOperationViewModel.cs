using Microsoft.EntityFrameworkCore;
using System.Windows.Input;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows;


namespace prbd_2324_a02.ViewModel
{
    public class DialogAddOperationViewModel : DialogViewModelBase<Tricount, PridContext>
    {
        public int OperationId { get; set; }
        public Operation Operation { get; set; }
        public string AddOrEdit { get; set; }
        public string labelButton { get; set; }
       
        public Tricount Tricount { get; set; }
        public User CurrentUser { get; }
        private string _titleOperation;
        public string TitleOperation {
            get => _titleOperation;
            set => SetProperty(ref _titleOperation, value, () => Validate());
        }

        private string _amountOperation;
        public string AmountOperation {
            get => _amountOperation;
            set => SetProperty(ref _amountOperation, value,() => {
                Validate();
                AmountByTotalWeight();
            });
        }

        private User _selectedUser;
        public User SelectedUser {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        private Template _selectedTemplate;
        public Template SelectedTemplate {
            get => _selectedTemplate;
            set => SetProperty(ref _selectedTemplate, value);
        }

        private DateTime _selectedDateTime;

        public DateTime SelectedDateTime {
            get => _selectedDateTime;
            set {
                SetProperty(ref _selectedDateTime, value);
                Validate();
            }
        }

        private ObservableCollectionFast<DialogRepartitionViewModel> _participants;

        public ObservableCollectionFast<DialogRepartitionViewModel> Participants {
            get => _participants;
            set => SetProperty(ref _participants, value);
        }

        public ObservableCollectionFast<Template> Templates { get; } = new();

        public string TitleDialog {
            get => AddOrEdit + " Opération by " + CurrentUser.FullName;
        }

        private int _totalWeight;
        public int TotalWeight {
            get => _totalWeight;
            set => SetProperty(ref _totalWeight, value, () => ValidateTotalWeight());
        }

        private List<User> sortedParticipants;

        public List<User> SortedParticipants {
            get => sortedParticipants;
            set => SetProperty(ref sortedParticipants, value);
        }
        public bool IsNew { get; set; }

        public string DeleteIsVisible => DeleteIsVisibleButton();

        private string TitleDefault = "--- Choice a templates ---";

        public ICommand AddOperationCommand { get; }
        public ICommand CancelAddOperationCommand { get; }
        public ICommand ApplyTemplateCommand { get; }
        public ICommand SaveTemplateCommand { get; }
        public ICommand DeleteOperationCommand { get; }

        //CONSTRUCTEUR
        public DialogAddOperationViewModel(Tricount tricount, User currentUser, int operationId, bool isNew) {
            IsNew = isNew;
            Tricount = tricount;
            Operation = new Operation();
            CurrentUser = currentUser;
            OperationId = operationId;
            SelectedUser = CurrentUser;
            if (operationId != 0) {
                Operation = Context.Operations.FirstOrDefault(o => o.OperationId == OperationId);
            }

            Console.Clear();
            Console.WriteLine("Tricount.Participants.Count" + tricount.TitleTricount );
            if (Tricount.Participants.Count == 0) {
                var subscriptions = Context.Subscriptions
                        .Where(s => s.TricountId == tricount.TricountId)
                        .ToList();
                Console.WriteLine("subscriptions.Count" + subscriptions.Count);
                foreach (var subscription in subscriptions) {
                    var user = Context.Users.Find(subscription.UserId);
                    if (user != null) {
                        Tricount.Participants.Add(user);
                    }
                }
            }
            Participants = new();
            
            Console.WriteLine("Tricount.Participants.Count" + Tricount.Participants.Count);
            sortedParticipants = Tricount.Participants.OrderBy(p => p.FullName).ToList();
            if (sortedParticipants != null) {
                Participants.RefreshFromModel(sortedParticipants.Select(p => {
                    var RepartitionVM = new DialogRepartitionViewModel(p , Operation, IsNew, 1);              //---------------------------------- creation des de VM de la répartition
                    RepartitionVM.NotifyParent += message => {
                        TotalWeight = CalculTotalWeight();
                        AmountByTotalWeight();
                    };
                    return RepartitionVM;
                }));
            }

            var sortedTemplates = Tricount.Templates.OrderBy(t => t.TitleTemplate).ToList();
            sortedTemplates.Insert(0, new Template { TitleTemplate = TitleDefault });
            Templates.RefreshFromModel(sortedTemplates);
            
            TotalWeight = CalculTotalWeight();

            if (OperationId == 0) { 
                AddOrEdit = "Add";
                SelectedDateTime = DateTime.Now;
                AmountOperation = "0,00";
                SelectedTemplate = Templates[0];
                labelButton = "Add";
            } else {
                AddOrEdit = "Edit";
                labelButton = "Save";
                SelectedDateTime = DateTime.Now;
                AmountOperation = Operation.Amount.ToString();
                TitleOperation = Operation.TitleOperation;
                SelectedDateTime = Operation.OperationDate;
            }
            AddOperationCommand = new RelayCommand(AddOperation, CanAddOperation);
            CancelAddOperationCommand = new RelayCommand(CancelAdd);
            ApplyTemplateCommand = new RelayCommand(ApplyTemplate, CanApplyTemplate);
            DeleteOperationCommand = new RelayCommand(DeleteOperation);
            
            SaveTemplateCommand = new RelayCommand(SaveTemplate, CanSaveTemplate);
            
            Register(App.Messages.MSG_TEMPLATE_CHANGED , () => RaisePropertyChanged());
        }
        
        public DialogAddOperationViewModel() {
            Participants = new ObservableCollectionFast<DialogRepartitionViewModel>();
        }
        
        //METHODE
        private void AddOperation() {
           
                double amount;
                double.TryParse(AmountOperation, out amount);
                Operation.TitleOperation = TitleOperation;
                Operation.Amount = amount;
                Operation.InitiatorId = SelectedUser.UserId;
                Operation.TricountId = Tricount.TricountId;
                Operation.OperationDate = SelectedDateTime;
                
                if (IsNew) {
                    Context.Add(Operation);
                    Context.SaveChanges();
                    int operationId = Operation.OperationId;
                    Console.WriteLine("operationId " + operationId + "---------------------------------------------");
                    Participants.ToList().ForEach(p => {
                        p.saveRepartition(operationId);
                    });
                } else {
                    Console.WriteLine("JE TESTE UN ENREGISTREMENT D'UN EXISTANT");
                    Context.SaveChanges();
                    int operationId = Operation.OperationId;
                    Console.WriteLine("operationId " + operationId + "---------------------------------------------");
                    Participants.ToList().ForEach(p => {
                        p.saveRepartition(operationId);
                    });
                }

                Context.SaveChanges();
                RaisePropertyChanged();
                DialogResult = Tricount;
                
                NotifyColleagues(App.Messages.MSG_TRICOUNT_CHANGED, Tricount);
            
        }

        private void DeleteOperation() {
            Console.WriteLine("Je supprime cette opération...");
            MessageBoxResult result = MessageBox.Show("Would you like really delete this opération ?", "Delete Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Console.WriteLine("Opération supprimée !");
                Context.Operations.Remove(Operation);
                Context.SaveChanges();
                NotifyColleagues(App.Messages.MSG_TRICOUNT_CHANGED, Tricount);
                DialogResult = Tricount;
            }
            else
            {
                Console.WriteLine("Suppression annulée.");
            }
        }

        private void CancelAdd() {
            Console.WriteLine("J'abandonne l'add d'opération...");
            DialogResult = null;
        }
        private int CalculTotalWeight() {
            if (Participants == null) {
                return 0;                                               // Ou une autre valeur par défaut selon votre logique
            }
            var totalWeight = Participants.Select(p => p.Weight).Sum();
            return totalWeight;
        }
        private void ApplyTemplate() {
            Template searchTemplate = Templates.FirstOrDefault(t => Equals(t.TitleTemplate, SelectedTemplate.TitleTemplate));
            if (searchTemplate != null) {
                foreach (var participant in Participants){
                    bool isFind = searchTemplate.Template_Items.Any(item => item.User.UserId == participant.Participant.UserId); // Vérifier si le participant a un item dans la liste des items
                    if (isFind) {
                        var item = searchTemplate.Template_Items.First(item => item.User.UserId == participant.Participant.UserId);
                        participant.Weight = item.Weight;           // Si le participant a un item correspondant, attribuer le poids correspondant
                    } else {
                        participant.Weight = 0;                     // Si le participant n'a pas d'item correspondant, attribuer un poids de 0
                    }
                }
            }
            SelectedTemplate = Templates[0];
        }

        private string DeleteIsVisibleButton() {
            return IsNew ? "Collapsed" : "Visible";
        }

        private bool CanApplyTemplate() {
            if (SelectedTemplate != null) {
                bool result = SelectedTemplate.TitleTemplate != TitleDefault;
                return result;
            }
            return true;
        }
        private void SaveTemplate() {
            Console.WriteLine("Je sauve le template");
            var participantsCopy = new ObservableCollectionFast<DialogRepartitionViewModel>(Participants.Select(p => new DialogRepartitionViewModel(p.Participant, p.Operation, p.IsNew, p.Weight, true)));
            if (App.ShowDialog<DialogAddTemplatesViewModel, Tricount, PridContext>(Tricount, CurrentUser,participantsCopy ,true)
                is Tricount tricount) {
                Templates.RefreshFromModel(tricount.Templates);
                Console.WriteLine(tricount.TitleTricount);
                Templates.Insert(0, new Template { TitleTemplate = TitleDefault });
                SelectedTemplate = Templates[0];
            } else {
                MessageBox.Show("You cancelled Add Template", "Dialog Result");
            }
        }
        private bool CanSaveTemplate() {
            bool result = Participants.All(p => p.Weight == 1);
            bool result2 = TotalWeight == 0;
            return (!(result || result2));
        }
        private void AmountByTotalWeight() {
            double amount;
            if (double.TryParse(AmountOperation, out amount)) {
                if(Participants != null)
                    Participants.ToList().ForEach(p => p.AmountByWeight = Math.Round(amount/TotalWeight,2));
            }
        }
        
        private bool ValidateTitleOperation() {
            if (string.IsNullOrEmpty(TitleOperation)) {
                AddError(nameof(TitleOperation), "required");
            }else if (TitleOperation.Length > 255) {
                AddError(nameof(TitleOperation), "Lenght must be < 255");
            }
            return !HasErrors;
        }
        private bool ValidateTotalWeight() {
            if (CalculTotalWeight() == 0)
                AddError(nameof(TotalWeight), "You must check at least one participant !");
            return !HasErrors;
        }
        private bool ValidateAmount() {
            double amount;
            
            if (double.TryParse(AmountOperation, out amount)) {
                if (amount <= 0) {
                    AddError(nameof(AmountOperation), "Minimum 1 cent");
                }
            } else {
                if (string.IsNullOrEmpty(AmountOperation)) {
                    AddError(nameof(AmountOperation), "Amount null");
                }
                AddError(nameof(AmountOperation), "Amount not valid");
            }
            return !HasErrors;
        }
        private bool ValidateDate() {
            if (SelectedDateTime > DateTime.Now || SelectedDateTime < Tricount.CreateAtTricount)
                AddError(nameof(SelectedDateTime), "Bad Date");
            return true;
        }

        public override bool Validate() {
            ClearErrors();
            ValidateTitleOperation();
            ValidateAmount();
            ValidateDate();
            ValidateTotalWeight();
            return !HasErrors;
        }
        private bool CanAddOperation() {
            return Validate();
        }
    }
}