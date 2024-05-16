using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;
using Operation = prbd_2324_a02.Model.Operation;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class TricountCardViewModel : ViewModelCommon
    {
        public ICommand DisplayTricountDetails { get; set; }
        
        private readonly Tricount _tricount;
        public Tricount Tricount {
            get => _tricount;
            private init => SetProperty(ref _tricount, value);
        }
  
        public string TitleTricount => Tricount.TitleTricount;
        public string Description => string.IsNullOrEmpty(Tricount.Description) ? "No description" : Tricount.Description;
        public string CreatorFullName => Tricount.Creator.FullName;
        public string CreateAtTricount => Tricount.CreateAtTricount.ToString("on dd/MM/yyyy");
        public string NbrFriends => NbrFriendsView(Tricount);
        public string NbrOperations => NbrOperationsView(Tricount);
        public string LastDateTime => LastDateTimeView(Tricount.Operations);
        public string VisibilityLastDate => VisibilityLastDateView(Tricount.Operations);
        public string TotalExpenses => TotalExpensesView(Tricount.Operations);
        public string BalanceNbr => Balance(Tricount);
        public string ExpensesNbr => Expenses(Tricount);
        public string BackgroundColorCardView => BackgroundColorCard();
        //Constructeur
    public TricountCardViewModel(Tricount tricount) {
        Tricount = tricount;
        
        DisplayTricountDetails = new RelayCommand(() => {
            NotifyColleagues(App.Messages.MSG_DISPLAY_TRICOUNT, Tricount);
        });

    }
        //Méthode
    private string NbrFriendsView(Tricount tricount) {
        int nbr = tricount.Participants.Count;
        string friend = nbr - 1 < 1 ? "no" : (nbr - 1).ToString();
        friend = (nbr - 1) > 1 ? "With " + friend + " friends" : "With " + friend + " friend";
        return friend;
    }

    private string BackgroundColorCard() {
        var balance = CurrentUser.TricountBalance(Tricount);
        if (balance > 0)
            return "LightGreen";
        else if (balance < 0)
            return "LightYellow";
        else return "LightGray";
    }
    private string NbrOperationsView(Tricount tricount) {
        int nbr = tricount.Operations.Count;
        string operation = nbr < 1 ? "No" : nbr.ToString();
        operation = nbr > 1 ? operation + " operations" : operation + " operation";
        return operation;
    }

    private string LastDateTimeView(ICollection<Operation> collection) {
        if (collection == null || !collection.Any()) {
            return "No operation";
        } else {
            DateTime lastDateTime = collection.OrderByDescending(ope => ope.OperationDate).First().OperationDate;
            string lastOperation = "Last operation on " + lastDateTime.ToString("dd/MM/yyyy");
            return lastOperation;
        }
    }


    private string VisibilityLastDateView(ICollection<Operation> collection) {
        return collection.Count == 0 ? "Collapsed" : "Visible";
    }

    private string TotalExpensesView(ICollection<Operation> collection) {
        double total = collection.Sum(ope => ope.Amount);
        return total.ToString("0.00") + " €";
    }

    private string Balance(Tricount tricount) {
        var balance = CurrentUser.TricountBalance(tricount);
        return balance.HasValue ? balance.Value.ToString("0.00") + " €" : "";
    }

    private string Payement(Tricount tricount) {
        double payement = CurrentUser.TricountPayements(tricount);
        return payement.ToString("0.00") + " €";
    }

    private string Expenses(Tricount tricount) {
        double expense = CurrentUser.TricountExpenses(tricount);
        return expense.ToString("0.00") + " €";
    }
    
    }
}
