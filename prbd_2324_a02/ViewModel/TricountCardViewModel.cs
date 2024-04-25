using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using prbd_2324_a02.Model;
using PRBD_Framework;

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
        public string Description => Tricount.Description;
        public string CreatorFullName => Tricount.Creator.FullName;
        public string CreateAtTricount => Tricount.CreateAtTricount.ToString("on dd/MM/yyyy");
        

        public TricountCardViewModel(Tricount tricount) {
            Tricount = tricount;

            Console.WriteLine(tricount.Creator.FullName);
        }
    }
}
