using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prbd_2324_a02.Model
{
    public class Repartition : EntityBase<PridContext>
    {
        public int Weight { get; set; }

        [Required, ForeignKey(nameof(User))]
        public int UserId {  get; set; }
        public virtual User User { get; set; }

        [Required, ForeignKey(nameof(Operation))]
        public int OperationId {  get; set; }
        public virtual Operation Operation { get; set; }
        
        public Repartition(){}

        public Repartition(int operationId, int userId, int weight) {
            UserId = userId;
            OperationId = operationId;
            Weight = weight;
        }

        public static Repartition GetByKey(int operationId, int userId) {
            // Code pour récupérer la répartition correspondante à partir de l'operationId et de l'userId
            // Vous pouvez utiliser Entity Framework pour interroger votre base de données
            using (var context = new PridContext()) {
                return context.Repartitions
                    .SingleOrDefault(r => r.OperationId == operationId && r.UserId == userId);
            }
        }
    }
}
