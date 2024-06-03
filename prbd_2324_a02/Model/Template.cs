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
    public class Template : EntityBase<PridContext>
    {
        public int TemplateId { get; set; }
        public string TitleTemplate { get; set; }

        [Required, ForeignKey(nameof(TemplateTricount))]
        public int TemplateTricountId { get; set; }
        public virtual Tricount TemplateTricount { get; set; }
        public virtual ICollection<Template_Item> Template_Items { get; set; } = new List<Template_Item>();

        public override string ToString() {
            return "Template Id : " + TemplateId + " Template Title : " + TitleTemplate;
        }

        public void RemoveTemplateItems() {
            var itemsToRemove = Template_Items.ToList();
            foreach (var item in itemsToRemove) {
                Context.Remove(item);
            }
            Template_Items.Clear();
        }
    }
}
