using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prbd_2324_a02.Model
{
    public class Subscription : EntityBase<PridContext>
    {
        // Clé étrangère pour l'utilisateur
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        // Clé étrangère pour le tricount
        [ForeignKey(nameof(Tricount))]
        public int TricountId { get; set; }
        public virtual Tricount Tricount { get; set; }
        
    }

}
