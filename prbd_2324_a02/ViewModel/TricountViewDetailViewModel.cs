using prbd_2324_a02;
using prbd_2324_a02.Model;

namespace prbd_2324_a02.ViewModel
{
    public class TricountViewDetailViewModel : ViewModelCommon
    {
        //Attribut
        private Tricount _tricount;
        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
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
        
        //Constructeur
        public TricountViewDetailViewModel(Tricount tricount) {
            Tricount = tricount;
            
            RaisePropertyChanged();
        }
    }
}