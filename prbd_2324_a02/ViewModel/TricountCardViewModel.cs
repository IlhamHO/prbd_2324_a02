using Azure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prbd_2324_a02.Model;
using PRBD_Framework;
using Operation = prbd_2324_a02.Model.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class TricountCardViewModel : ViewModelCommon
    {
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

        //Constructeur
    public TricountCardViewModel(Tricount tricount) {
        Tricount = tricount;
    }
        //Méthode
    private string NbrFriendsView(Tricount tricount) {
        int nbr = tricount.Participants.Count;
        string friend = nbr - 1 < 1 ? "no" : (nbr - 1).ToString();
        friend = (nbr - 1) > 1 ? "With " + friend + " friends" : "With " + friend + " friend";
        return friend;
    }
    private string NbrOperationsView(Tricount tricount) {
        int nbr = tricount.Operations.Count;
        string operation = nbr < 1 ? "No" : nbr.ToString();
        operation = nbr > 1 ? operation + " operations" : operation + " operation";
        return operation;
    }

    private string LastDateTimeView(ICollection<Operation> collection) {
        if (collection == null || !collection.Any()) {
            throw new ArgumentException("La collection est vide ou null");
        }
        DateTime lastDateTime = collection.OrderByDescending(ope => ope.OperationDate).First().OperationDate;
        string lastOperation = "Last operation on " + lastDateTime.ToString("dd/MM/yyyy");
        return lastOperation;
    }

    private string VisibilityLastDateView(ICollection<Operation> collection) {
        return collection.Count == 0 ? "Collapsed" : "Visible";
    }

    private string TotalExpensesView(ICollection<Operation> collection) {
        double total = collection.Sum(ope => ope.Amount);
        return total.ToString("0.00") + "€";
    }
    
    }
}
