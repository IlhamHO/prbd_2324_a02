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
    public class Template_Item : EntityBase<PridContext>
    {
        [Required]
        public int Weight { get; set; }

        [Required, ForeignKey(nameof(User))]
        public int UserId {  get; set; }
        public virtual User User { get; set; }
        
        [Required, ForeignKey(nameof(Template))]
        public int TemplateId { get; set; }
        public virtual Template Template { get; set; }
    }
}
