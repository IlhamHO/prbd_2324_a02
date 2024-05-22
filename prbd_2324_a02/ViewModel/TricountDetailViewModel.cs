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
namespace prbd_2324_a02.ViewModel
{
    public class TricountDetailViewModel : ViewModelCommon
    {
        //Attribut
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

        public string CreateAtTricount => Tricount.CreateAtTricount.ToString("on dd/MM/yyyy");

        private string _contentButton1;
        
        public string ContentButton1 {
            get => _contentButton1;
            set => SetProperty(ref _contentButton1, value);
        }
        
        private string _contentButton2;
        
        public string ContentButton2 {
            get => _contentButton2;
            set => SetProperty(ref _contentButton2, value);
        }
        
        //private string _colorBGLeft;

        /*public string ColorBGLeft {
            get => _colorBGLeft;
            set => SetProperty(ref _colorBGLeft, value);
        }*/
       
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
        
        public ICommand DetailViewButton1 { get; set; }
        
        public ICommand DetailViewButton2 { get; set; }
        
        public ICommand AddOperation { get; set; }
        
        public ICommand EditOperationCommand { get; set; }
        //Constructeur

        public ListParticipantBalanceViewModel ListParticipantBalanceViewModel { get; private set; }

        public ListOperationsViewModel ListOperationsViewModel { get; private set; }
        public ViewTricountOperationBalanceViewModel ViewTricountOperationBalanceViewModel { get; private set; }

        public TricountDetailViewModel(Tricount tricount, bool isNew, bool isEdit) {
            Tricount = tricount;
            // ListParticipantBalanceViewModel = new ListParticipantBalanceViewModel(tricount);
            // ListOperationsViewModel = new ListOperationsViewModel(tricount);
            ViewTricountOperationBalanceViewModel = new ViewTricountOperationBalanceViewModel(Tricount);

            IsNew = isNew;
            IsEdit = isEdit;
            ContentButton1 = ContentTextButton1();
            ContentButton2 = ContentTextButton2();
            //ColorBGLeft = ColorBackGroundLeft();
            ColorBGRight = ColorBackGroundRight();
            Console.WriteLine("J'initialise avec IsNew = " + IsNew + " et avec IsEdit = " + IsEdit);
           
            // Récupérer la liste des opérations associée au tricount
            using (var context = new PridContext()) {
                
                DetailViewButton1 = new RelayCommand(() => {
                    if (_contentButton1 == "Save") {
                        Console.WriteLine("Je sauve les données en base de donnée.");
                        IsNew = false;
                        IsEdit = false;
                    } else if (ContentButton1 == "Edit") {
                        IsEdit = true;
                        IsNew = false;
                    }
                    ContentButton1 = ContentTextButton1();
                    //ColorBGLeft = ColorBackGroundLeft();
                    ColorBGRight = ColorBackGroundRight();
                });
                DetailViewButton2 = new RelayCommand(() => {
                    if (_contentButton2 == "Delete") {
                        Console.WriteLine("Je supprime le tricount de la db et je ferme la tabcontrol");
                    } else if (ContentButton1 == "Cancel") {
                        Console.WriteLine("Je ferme la tabcontrol");
                    }
                });
                /*
                AddOperation = new RelayCommand(() => {
                    if (App.ShowDialog<DialogAddOperationViewModel, Tricount, PridContext>(Tricount, CurrentUser, 0, true) is Tricount tricount) {
                        Console.WriteLine(tricount.TitleTricount);
                        RefreshOperation();

                    }
                    // else {
                    //     MessageBox.Show("You cancelled Add Opération", "Dialog Result");
                    // }
                });
                */
                RaisePropertyChanged();
            }
        }
        /*
        private void RefreshOperation() {
            // to review !!!!
            ListOperationsViewModel.RefreshOperation();
            //Operations = Tricount.Operations.OrderBy(o => o.OperationDate).ThenByDescending(o => o.OperationId).ToList();
        }
        */
        private string ColorBackGroundLeft() {
            return (IsNew || IsEdit) ? "Aqua" : "Salmon";
        }
        
        private string ColorBackGroundRight() {
            string result;
            if (IsNew)
                result = "Crimson";
            else if (IsEdit)
                result = "Silver";
            else {
                result = "Beige";
            }
            return result;
        }
        
        private string ContentTextButton1() {
            return (IsEdit || IsNew) ? "Save" : "Edit";
        }
        
        private string ContentTextButton2() {
            return (IsEdit && IsNew) ? "Delete" : "Cancel";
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


        //Constru

        private string Balance(Tricount tricount) {
            var balance = CurrentUser.TricountBalance(tricount);
            return balance.HasValue ? balance.Value.ToString("0.00") + " €" : "";
        }


    }
}

