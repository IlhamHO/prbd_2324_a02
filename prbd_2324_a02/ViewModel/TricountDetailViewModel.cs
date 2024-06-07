using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;
using prbd_2324_a02.Model;
using prbd_2324_a02.View;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
namespace prbd_2324_a02.ViewModel
{
    public class TricountDetailViewModel : ViewModelCommon {
        //Attribut
        private bool _editMode;
        public bool EditMode {
            get => _editMode;
            set => SetProperty(ref _editMode, value);
        }
        public TricountEditViewModel TricountEditVm { get; }

        private Tricount _tricount;

        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
        }

        public string TotalExpenses => TotalExpensesView(Tricount.Operations);

        public string ExpensesNbr => Expenses(Tricount);
                
        private string TotalExpensesView(ICollection<Operation> collection) {
            double total = collection.Sum(ope => ope.Amount);
            return total.ToString("0.00") + " €";
        }
       
        private string Payement(Tricount tricount) {
            double payement = CurrentUser.TricountPayements(tricount);
            return payement.ToString("0.00") + " €";
        }
        
        private string Expenses(Tricount tricount) {
            double expense = CurrentUser.TricountExpenses(tricount);
            return expense.ToString("0.00") + " €";
        }
        
        private bool _isNew;
        
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }
        
        private bool _isEdit;
        public bool IsEdit {
            get => _isEdit;
            set => SetProperty(ref _isEdit, value);
        }
        public string TitleTricount {
            get => string.IsNullOrEmpty(Tricount.TitleTricount) ? "<New Tricount>" : Tricount.TitleTricount;
        }
        
        public string Description {
            get => string.IsNullOrEmpty(Tricount.Description) ? "no description" : Tricount.Description;
        }
        
        public string CreatorFullName {
            get => Tricount.Creator != null ? Tricount.Creator.FullName : CurrentUser.FullName;
        }
        
        public string CreateAtTricount => Tricount.CreateAtTricount.ToString("dd/MM/yyyy");

        private string _colorBGRight;
        
        public string ColorBGRight {
            get => _colorBGRight;
            set => SetProperty(ref _colorBGRight, value);
        }
        
        private Tricount _balanceDecimal;
        public Tricount BalanceDecimal {
            get => _balanceDecimal;
            set => SetProperty(ref _balanceDecimal, value);
        }

        private string _visibilityTricountEditView;

        public event Action RequestClose;

        public string VisibilityTricountEditView {
            get => _visibilityTricountEditView; 
            set => SetProperty(ref _visibilityTricountEditView, value);
        }
        
        private string _visibilityTricountOperationBalanceView;
        
        public string VisibilityTricountOperationBalanceView {
            get => _visibilityTricountOperationBalanceView;
            set => SetProperty(ref _visibilityTricountOperationBalanceView, value);
        }
        
        public ICommand AddOperation { get; set; }
        public ICommand EditTricountCommand { get; set; }
        public ICommand CancelTricountCommand { get; set; }
        public ICommand SaveTricountCommand { get; set; }
        public ICommand DeleteTricountCommand { get; set; }
        //Constructeur
        
        public ViewTricountOperationBalanceViewModel ViewTricountOperationBalanceViewModel { get; private set; }

        public TricountDetailViewModel(Tricount tricount, bool isNew, bool isEdit) {
            Tricount = tricount;
            ViewTricountOperationBalanceViewModel = new ViewTricountOperationBalanceViewModel(Tricount);
            TricountEditVm = new TricountEditViewModel(tricount, isNew);
       
            IsNew = isNew;
            IsEdit = isEdit;
            VisibilityTricountOperationBalanceView = "Visible";
            VisibilityTricountEditView = "Collapsed";

            EditTricountCommand = new RelayCommand(() => {
                EditTricountExecute();
            });
            CancelTricountCommand = new RelayCommand((() => {
                CancelTricountExecute();
            }));
            SaveTricountCommand = new RelayCommand(SaveTricountExecute, CanSaveTricountExecute);
            DeleteTricountCommand = new RelayCommand(() => {
                DeleteTricountExecute();
            });

            Register(ApplicationBaseMessages.MSG_REFRESH_DATA, () => {
                RequestClose?.Invoke();
            });
        }
        /*
        private void RefreshOperation() {
            // to review !!!!
            ListOperationsViewModel.RefreshOperation();
            //Operations = Tricount.Operations.OrderBy(o => o.OperationDate).ThenByDescending(o => o.OperationId).ToList();
        }
        */
        
        public string EditTricountExecute() {
            Console.WriteLine("Edit");
            VisibilityTricountOperationBalanceView = "Collapsed";
            VisibilityTricountEditView = "Visible";
            return "";
        }
        
        private void CancelTricountExecute() {
           //Tricount tempTricount = ViewTricountOperationBalanceViewModel.getCurrentTricount();
            Console.WriteLine("Cancel " );
            RequestClose?.Invoke();
            //NotifyColleagues(App.Messages.MSG_CLOSE_TAB, tempTricount.TitleTricount);
        }
       
        private string DeleteTricountExecute() {
            Console.Clear();
            Console.WriteLine("Delete " + Tricount.TricountId);
            MessageBoxResult result = MessageBox.Show("You are about to delete this tricount. \n Do you confirm ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Tricount tempTricount = Tricount; // ViewTricountOperationBalanceViewModel.getCurrentTricount();
                String title = tempTricount.TitleTricount;
                //tempTricount.RemoveTemplates();
                Context.Tricounts.Remove(tempTricount);
                Context.SaveChanges();
                Console.WriteLine("Tricount supprimée !");
                NotifyColleagues(App.Messages.MSG_CLOSE_TAB, title);
                NotifyColleagues(App.Messages.MSG_TRICOUNT_CHANGED, Tricount);
            }
            else
            {
                Console.WriteLine("Suppression annulée.");
            }
            return "";
        }
        /*
        private string SaveTricountExecute() {
            Console.WriteLine("Save");
            VisibilityTricountOperationBalanceView = "Visible";
            VisibilityTricountEditView = "Collapsed";
            return "";
        }*/
        private bool CanSaveTricountExecute() {
            if (!TricountEditVm.isFormChanged)
                return false;
            return !TricountEditVm.HasErrors;
        }

        private void SaveTricountExecute() {
            Tricount tempTricount;
            Console.WriteLine("Save");

            // Vérifiez si le Tricount existe déjà pour l'utilisateur actuel
            tempTricount = Context.Tricounts.FirstOrDefault(t => t.TricountId == Tricount.TricountId);

            try {
                if (tempTricount != null) {
                    // Mettre à jour les propriétés du Tricount existant
                    Console.WriteLine("Tricount existant");
                    tempTricount.TitleTricount = TricountEditVm.TitleTricount;
                    tempTricount.Description = TricountEditVm.Description;
                    tempTricount.CreateAtTricount = TricountEditVm.SelectedDateTime;
                    Context.Entry(tempTricount).State = EntityState.Modified;
                    Context.SaveChanges();
                    foreach (var Participant in TricountEditVm.ParticipantListVm.Participants) {
                        Subscription subscription = Context.Subscriptions.FirstOrDefault(s => s.TricountId == Tricount.TricountId && s.UserId == Participant.User.UserId);
                        if (subscription == null) {
                            subscription = new Subscription();
                            subscription.TricountId = tempTricount.TricountId;
                            subscription.UserId = Participant.User.UserId;
                            Context.Add(subscription);
                            Context.SaveChanges();
                        }
                    }
                    var currentParticipantIds = TricountEditVm.ParticipantListVm.Participants.Select(p => p.User.UserId).ToList();
                    var subscriptionsToRemove = Context.Subscriptions
                        .Where(s => s.TricountId == tempTricount.TricountId && !currentParticipantIds.Contains(s.UserId))
                        .ToList();
                    foreach (var subscription in subscriptionsToRemove) {
                        Context.Remove(subscription);
                    }

                    Context.SaveChanges();
                } else {
                    // Créer un nouveau Tricount
                    Console.WriteLine("Tricount nouveau");
                    tempTricount = new Tricount {
                        TitleTricount = TricountEditVm.TitleTricount,
                        Description = TricountEditVm.Description,
                        CreateAtTricount = TricountEditVm.SelectedDateTime,
                        CreatorUserId = CurrentUser.UserId
                    };
                    Context.Add(tempTricount);
                    Context.Entry(tempTricount).State = EntityState.Added;
                    Context.SaveChanges();
                    foreach (var Participant in TricountEditVm.ParticipantListVm.Participants) {
                        Subscription subscription = new Subscription();
                        subscription.TricountId = tempTricount.TricountId;
                        subscription.UserId = Participant.User.UserId;
                        Context.Add(subscription);
                        Context.SaveChanges();
                    }
                }

                Tricount = tempTricount;
                Console.WriteLine("Tricount sauvegardé avec succès! " + tempTricount.TricountId);

                // Mettre à jour les propriétés de l'interface utilisateur
                RaisePropertyChanged(nameof(Tricount));
                RaisePropertyChanged(nameof(TitleTricount));
                RaisePropertyChanged(nameof(Description));
                RaisePropertyChanged(nameof(CreatorFullName));
                RaisePropertyChanged(nameof(CreateAtTricount));
                //RaisePropertyChanged();
                VisibilityTricountOperationBalanceView = "Visible";
                VisibilityTricountEditView = "Collapsed";
                NotifyColleagues(App.Messages.MSG_TITLETRICOUNT_CHANGED, Tricount);
                NotifyColleagues(App.Messages.MSG_TRICOUNT_CHANGED, Tricount);
            } catch (DbUpdateException ex) {
                Console.WriteLine("Erreur lors de la sauvegarde du Tricount: " + ex.Message);
            }
        }

        private decimal _maxAbsoluteBalance;
        
        public decimal MaxAbsoluteBalance {
            get => _maxAbsoluteBalance;
            set => SetProperty(ref _maxAbsoluteBalance, value);
        }
        
        private User _user;

        private List<User> _users;
        
        public List<User> Users {
            get => _users;
            set => SetProperty(ref _users, value.OrderByDescending(u=>u.FullName).ToList());
        }
        
        public User User {
            get => _user;
            private init => SetProperty(ref _user, value);
        }
        
        public string ParticipantBalance => Balance(Tricount);
        
        public string FullName => User.FullName;

        private string Balance(Tricount tricount) {
            var balance = CurrentUser.TricountBalance(tricount);
            return balance.HasValue ? balance.Value.ToString("0.00") + " €" : "";
        }

        public override void Dispose() {
            ViewTricountOperationBalanceViewModel.Dispose();
            TricountEditVm.Dispose();
            base.Dispose();
        }

        

    }
}

