using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ListTricountViewModel : ViewModelCommon
    {
        //Propriétés
        private ObservableCollection<TricountCardViewModel> _tricounts;

        public ObservableCollection<TricountCardViewModel> Tricounts {
            get => _tricounts;
            set=> SetProperty(ref _tricounts, value);
        }

        private string _filter = "";
        public string Filter {
            get => _filter;
            set => SetProperty(ref _filter, value, ApplyFilterAction);
        }

        public ICommand ClearFilter { get; set; }

        public ICommand NewTricount { get; set; }

        public ICommand DisplayTricountDetails { get; set; }

        //Constructeur

        public ListTricountViewModel() : base() {
            ApplyFilterAction();

            ClearFilter = new RelayCommand(() => Filter = "");
            NewTricount = new RelayCommand(() => {
                NotifyColleagues(App.Messages.MSG_NEWTRICOUNT, new Tricount());
                Console.WriteLine("New tricount"); 
            });
            DisplayTricountDetails = new RelayCommand<TricountCardViewModel>(vm => {
                if (vm?.Tricount != null) {
                    NotifyColleagues(App.Messages.MSG_DISPLAY_TRICOUNT, vm.Tricount);
                }
            });
            Register<Tricount>(App.Messages.MSG_TRICOUNT_CHANGED, tricount => {
                ApplyFilterAction();
            });

        }

        //Méthodes
        private void ApplyFilterAction() {
            // SANS PRISE EN COMPTE DE LA CASSE
            Console.WriteLine("ListTricountViewModel  MSG_TRICOUNT_CHANGED ApplyFilterAction " + CurrentUser.Role);
            var tricounts = CurrentUser.Role == Role.Administrator ? Context.Tricounts.ToList() : CurrentUser.OtherTricounts.ToList();
            Console.WriteLine("tricounts count = " + tricounts.Count);
            var query = from tricount in tricounts
                where tricount.TitleTricount.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                      tricount.Description.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                      tricount.Operations.Any(o => o.TitleOperation.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                      tricount.Participants.Any(p => p.FullName.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0)                
                orderby tricount.Operations.Any() ? tricount.Operations.Max(o => o.OperationDate) : tricount.CreateAtTricount descending        
                select tricount;
            Tricounts = new ObservableCollection<TricountCardViewModel>(query.Select(t => new TricountCardViewModel(t)));
            
            // AVEC LA CASSE
            // var query = from tricount in CurrentUser.OtherTricounts where
            //             tricount.TitleTricount.Contains(Filter) ||
            //             tricount.Description.Contains(Filter) ||
            //             tricount.Operations.Any(o => o.TitleOperation.Contains(Filter)) ||
            //             tricount.Participants.Any(p => p.FullName.Contains(Filter))                        
            //     orderby tricount.Operations.Any() ? tricount.Operations.Max(o => o.OperationDate) : tricount.CreateAtTricount descending        
            //     select tricount;
            // Tricounts = new ObservableCollection<TricountCardViewModel>(query.Select(t => new TricountCardViewModel(t)));
        }

        protected override void OnRefreshData() {
            //plus tard
        }
    }

    

    
}
