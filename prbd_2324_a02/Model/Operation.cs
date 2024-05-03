using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;

namespace prbd_2324_a02.Model
{
    public class Operation : EntityBase<PridContext>
    {
        [Key]
        public int OperationId { get; set; }

        [Required]
        public string TitleOperation { get; set; }
        [Required]
        public double Amount { get; set; }
        [Required]
        public DateTime OperationDate {  get; set; }
        [Required]
        public DateTime OperationCreatedAt {  get; set; }

        [Required, ForeignKey(nameof(Initiator))]
        public int InitiatorId { get; set; }
        public  virtual User Initiator { get; set; }


        [Required, ForeignKey(nameof(Tricount))]
        public int TricountId {  get; set; }
        [Required]
        public virtual Tricount Tricount { get; set; }
        public virtual ICollection<Repartition> Repartitions { get; set; }  = new HashSet<Repartition>();   

        

        public Operation(string titleOperation,
                        double amount,
                        int initiatorId,
                        int tricountId,
                        DateTime? operationDate = null,
                        DateTime? operationCreateAt = null
                        ) {
            TitleOperation = titleOperation;
            Amount = amount;
            InitiatorId = initiatorId;
            TricountId = tricountId;
            OperationDate = operationDate ?? DateTime.Now;
            OperationCreatedAt = operationCreateAt ?? DateTime.Now;
        }
        public Operation() { }

        public override string ToString() {
            return "Title : " + TitleOperation + " / Amount : " + Amount + " / InitiatorId " + InitiatorId + " / TricountId : " + TricountId + " / operationDate : " + OperationDate;
        }
        //calcul Balance
        /*
        public double ParticipantExpenses(User user) {
            double myExpenses = 0.0;
            ICollection<Operation> operationList = Tricount.Operations;
            ICollection<User> participants = Tricount.Participants;

            foreach (Operation operation in operationList) {
                int sumRepatitionWeight = 0;
                foreach (User participant in participants) {
                    Repartition repartition = Repartition.GetByKey(operation.OperationId, participant.UserId);
                    if (repartition == null)
                        continue;
                    sumRepatitionWeight += repartition.Weight;
                }

                Repartition userRepartition = Repartition.GetByKey(operation.OperationId, user.UserId);
                if (userRepartition == null)
                    continue;

                double userWeight = userRepartition.Weight;
                double userExpenseRatio = userWeight / sumRepatitionWeight;
                myExpenses += operation.Amount * userExpenseRatio;
            }

            return myExpenses;
        }*/
    }
}
