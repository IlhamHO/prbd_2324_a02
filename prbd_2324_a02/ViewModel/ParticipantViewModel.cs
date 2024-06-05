using prbd_2324_a02.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace prbd_2324_a02.ViewModel
{
    public class ParticipantViewModel : ViewModelCommon
    {
        public User User { get; set; }
        public bool IsCreator { get; set; }
        public int Expenses { get; set; }
        public Tricount Tricount { get; set; }
        public bool IsNew { get; set; }

        public string DisplayFullName => IsCreator ? $"{User.FullName} (creator)" : IsNew ? User.FullName : Expenses > 0 ? $"{User.FullName} {DisplayExpenses}" : User.FullName;

        public string DisplayExpenses => IsCreator ? "" : Expenses > 0 ? $"({Expenses} expenses)" : "";

        public bool CanRemoveParticipant => (!IsCreator && IsNew) ||(!IsNew && Expenses == 0);

        public ParticipantViewModel(User participant, bool isCreator, Tricount tricount, bool isNew) {
            User = participant;
            IsCreator = isCreator;
            Tricount = tricount;
            IsNew = isNew;
            CalculateExpenses();
        }

        private void CalculateExpenses() {
            var expensesPerParticipant = from operation in Context.Operations
                                         join repartition in Context.Repartitions on operation.OperationId equals repartition.OperationId
                                         where operation.TricountId == Tricount.TricountId && repartition.UserId == User.UserId
                                         group operation by repartition.UserId into g
                                         select new {
                                             UserId = g.Key,
                                             OperationsCount = g.Count(),
                                         };

            var expensesData = expensesPerParticipant.FirstOrDefault();
            Expenses = expensesData != null ? expensesData.OperationsCount : 0;
        }
    }
}

