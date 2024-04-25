using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;
using prbd_2324_a02.Model;

namespace prbd_2324_a02.ViewModel
{
    public class TricountDetailViewModel : ViewModelCommon
    {
        private Tricount _tricount;
        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
        }
        private bool _isNew;
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        public string TitleTricount {
            get => string.IsNullOrEmpty(Tricount.TitleTricount) ? "<New Tricount>" : Tricount.TitleTricount;
        }

        public string Description {
            get => string.IsNullOrEmpty(Tricount.Description) ? "no description" : Tricount.Description;
        }

        public string CreatorFullName {
            get => Tricount.Creator != null ? Tricount.Creator.FullName : CurrentUser.FullName;
        }

        public string CreateAtTricount {
            get => Tricount.CreateAtTricount != null
                ? Tricount.CreateAtTricount.ToString("dd/MM/yyyy")
                : new DateTime().ToString("dd/MM/yyyy"); 
        }

        public TricountDetailViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
            
            RaisePropertyChanged();
        }
        public TricountDetailViewModel(){}

    }
}
