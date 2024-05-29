using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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

        public string InitiatorFullName {
            get {
                var initiator = Context.Users.FirstOrDefault(u => u.UserId == InitiatorId);
                return initiator != null ? initiator.FullName : "Initiateur non défini";
                // using (var context = new PridContext()) {
                //     var initiator = context.Users.FirstOrDefault(u => u.UserId == InitiatorId);
                //     return initiator != null ? initiator.FullName : "Initiateur non défini";
                // }
            }
        }

        public override string ToString() {
            return "Title : " + TitleOperation + " / Amount : " + Amount + " / InitiatorId " + InitiatorId + " / TricountId : " + TricountId + " / operationDate : " + OperationDate;
        }
      
    }
}
