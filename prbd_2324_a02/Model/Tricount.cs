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
    public class Tricount : EntityBase<PridContext>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // auto-increment
        public int TricountId { get; set; }

        [Required]
        public string TitleTricount { get; set; }
        public string Description {  get; set; }
        public DateTime CreateAtTricount { get; set; } = DateTime.Now;

        [Required, ForeignKey(nameof(Creator))]
        public int CreatorUserId {  get; set; }
        [Required]
        public virtual User Creator { get; set; }
        public decimal Balance { get; set; }
        public virtual ICollection<Operation> Operations { get; set; } = new HashSet<Operation>();
        public virtual ICollection<User>Participants { get; set; } = new HashSet<User>();
        public virtual ICollection<Template> Templates { get; set; } = new HashSet<Template>();
        //public virtual Template Template { get; set; }

        public Tricount(string titleTricount, 
                        string description, 
                        User creator, 
                        DateTime? dateTime = null) {
            TitleTricount = titleTricount;
            Description = description;
            Creator = creator;
            CreateAtTricount = dateTime ?? DateTime.Now;
        }
        public Tricount() {  }

        public void RemoveTemplates() {
            var itemsToRemove = Templates.ToList();
            foreach (var item in itemsToRemove) {
                item.RemoveTemplateItems();
                Context.Remove(item);
            }
            Templates.Clear();
        }


    }
}
