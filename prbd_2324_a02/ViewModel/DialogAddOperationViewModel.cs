using Azure;
using System.Collections.ObjectModel;
using System.Windows.Input;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Text.RegularExpressions;
using Operation = Azure.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddOperationViewModel : DialogViewModelBase<Tricount, PridContext>
    {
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
            set => SetProperty(ref _amountOperation, value,() => Validate());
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

        private ObservableCollectionFast<DialogAddOperationRepartitionViewModel> _participants;
        public ObservableCollectionFast<DialogAddOperationRepartitionViewModel> Participants {
            get => _participants;
            set => SetProperty(ref _participants, value);
        }
        public ObservableCollectionFast<Template> Templates { get; } = new();
        public string TitleDialog {
            get => "Add Opération by " + CurrentUser.FullName;
        }

        
        public DialogAddOperationRepartitionViewModel DialogAddOperationRepartitionVM { get; }
        
        public ICommand AddOperationCommand { get; }
        public ICommand CancelAddOperationCommand { get; }
        public ICommand TestCommand { get; }
        public ICommand ApplyTemplateCommand { get; }

        //CONSTRUCTEUR
        public DialogAddOperationViewModel(Tricount tricount, User currentUser) {
            Tricount = tricount;
            CurrentUser = currentUser;
            AmountOperation = "0,00 ";
            SelectedDateTime = Tricount.CreateAtTricount;
            Participants = new();
            
            var sortedParticipants = Tricount.Participants.OrderBy(p => p.FullName).ToList();
            if (sortedParticipants != null) {
                Participants.RefreshFromModel(sortedParticipants.Select(p => new DialogAddOperationRepartitionViewModel(p)));
            }

            // DialogAddOperationRepartitionVM = new DialogAddOperationRepartitionViewModel();
            
            var sortedTemplates = Tricount.Templates.OrderBy(t => t.TitleTemplate).ToList();
            sortedTemplates.Insert(0,new Template {TitleTemplate = "--- Choice a templates ---"});
            Templates.RefreshFromModel(sortedTemplates);

            // foreach (var VARIABLE in Participants) {
            //     var repartitionViewModel = new DialogAddOperationRepartitionViewModel(VARIABLE);
            // }
            
            
            SelectedTemplate = Templates[0];
            SelectedUser = CurrentUser;
            AddOperationCommand = new RelayCommand(AddOperation, CanAddOperation);
            CancelAddOperationCommand = new RelayCommand(CancelAdd);
            TestCommand = new RelayCommand(Test);
            ApplyTemplateCommand = new RelayCommand(ApplyTemplate);
        }

        public DialogAddOperationViewModel() {
            Participants = new ObservableCollectionFast<DialogAddOperationRepartitionViewModel>();
        }

        
        private void AddOperation() {
            Console.WriteLine("l'user current : " + CurrentUser.FullName);
            Console.WriteLine("je sauve l'opération...");
            DialogResult = Tricount;
        }
        private void CancelAdd() {
            Console.WriteLine("J'abandonne l'add d'opération...");
            DialogResult = null;
        }

        private void Test() {
            foreach (var VARIABLE in Participants) {
                Console.WriteLine(VARIABLE.Participant.FullName);
            }
        }

        private void ApplyTemplate() {
            Console.WriteLine("J'applique le template choisi...");
        }
        private bool ValidateTitleOperation() {
            //ClearErrors();
            if (string.IsNullOrEmpty(TitleOperation)) {
                AddError(nameof(TitleOperation), "required");
            }else if (TitleOperation.Length > 255) {
                AddError(nameof(TitleOperation), "Lenght must be < 255");
            }
            return !HasErrors;
        }

        private bool ValidateAmount() {
            //ClearErrors();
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
            //ClearErrors();
            if(!(SelectedDateTime >= new DateTime()) ||!(SelectedDateTime <= Tricount.CreateAtTricount))
                AddError(nameof(SelectedDateTime), "Bad Date");
            return !HasErrors;
        }

        public override bool Validate() {
            ClearErrors();
            ValidateTitleOperation();
            ValidateAmount();
            ValidateDate();
            
            return !HasErrors;
        }
        private bool CanAddOperation() {
            return Validate();
        }

        private bool isValid() {
            return !HasErrors;
        }
        
    }
}