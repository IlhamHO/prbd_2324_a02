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
            get => Tricount.TitleTricount;
            set => SetProperty(Tricount.TitleTricount, value, Tricount, (t,v) => {
                t.TitleTricount = v;
                NotifyColleagues(App.Messages.MSG_TITLETRICOUNT_CHANGED, Tricount.TitleTricount);
            });
        }

        public TricountDetailViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
        }

    }
}
