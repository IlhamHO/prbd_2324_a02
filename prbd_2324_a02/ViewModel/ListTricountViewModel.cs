using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Windows.Input;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace prbd_2324_a02.ViewModel
{
    public class ListTricountViewModel : ViewModelCommon
    {
        //Propriétés
        private ObservableCollection<TricountCardViewModel> _tricounts;

        public ObservableCollection<TricountCardViewModel> Tricounts {
            get => _tricounts;
            set {
                SetProperty(ref _tricounts, value);
            }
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
                Console.WriteLine(">- ");
                Console.WriteLine(">---------------------------------------------------------------------------");
                Console.WriteLine(">--------------------- Messages.MSG_TRICOUNT_CHANGED ListTricountViewModel-------------- Tricounts-" + (Tricounts != null ? Tricounts.Count : "null"));
                Console.WriteLine(">---------------------------------------------------------------------------");
                Console.WriteLine(">-");
                ApplyFilterAction();
                Console.WriteLine("<-");
                Console.WriteLine("<---------------------------------------------------------------------------");
                Console.WriteLine("<--------------------- Messages.MSG_TRICOUNT_CHANGED ListTricountViewModel-------------- Tricounts= " + (Tricounts != null ? Tricounts.Count : "null"));
                Console.WriteLine("<---------------------------------------------------------------------------");
                Console.WriteLine("<-");
            });

            Register(ApplicationBaseMessages.MSG_REFRESH_DATA, () =>{
                Console.WriteLine(">-");
                Console.WriteLine(">--------------------------------------------------------------");
                Console.WriteLine(">------------- MSG_REFRESH_DATA ListTricountViewModel ------------ Tricounts =" + (Tricounts != null ? Tricounts.Count : "null"));
                Console.WriteLine(">--------------------------------------------------------------");
                Console.WriteLine(">-");

                var tricounts = CurrentUser.Role == Role.Administrator ? Context.Tricounts.ToList() : CurrentUser.OtherTricounts.ToList();

                Console.WriteLine("<-");
                Console.WriteLine("<--------------------------------------------------------------");
                Console.WriteLine("<------------- MSG_REFRESH_DATA ListTricountViewModel ------------ Tricounts =" + (Tricounts != null ? Tricounts.Count : "null"));
                Console.WriteLine("<--------------------------------------------------------------");
                Console.WriteLine("<-");
            });
        }
       
        //Méthodes
        private void ApplyFilterAction() {
            // SANS PRISE EN COMPTE DE LA CASSE
            Console.WriteLine(">- ");
            Console.WriteLine(">---------------------------------------------------------------------------");
            Console.WriteLine(">--------------------- ApplyFilterAction ListTricountViewModel-------------- Tricounts-" + (Tricounts!=null? Tricounts.Count:"null"));
            Console.WriteLine(">---------------------------------------------------------------------------");
            Console.WriteLine(">-");
            var tricounts = CurrentUser.Role == Role.Administrator ? Context.Tricounts.ToList() : CurrentUser.OtherTricounts.ToList();
            var query = from tricount in tricounts
                where tricount.TitleTricount.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                      tricount.Description.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                      tricount.Operations.Any(o => o.TitleOperation.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0) ||
                      tricount.Participants.Any(p => p.FullName.IndexOf(Filter, StringComparison.OrdinalIgnoreCase) >= 0)                
                orderby tricount.Operations.Any() ? tricount.Operations.Max(o => o.OperationDate) : tricount.CreateAtTricount descending        
                select tricount;
            Tricounts = new ObservableCollection<TricountCardViewModel>(query.Select(t => new TricountCardViewModel(t)));
            Console.WriteLine("<-");
            Console.WriteLine("<---------------------------------------------------------------------------");
            Console.WriteLine("<--------------------- ApplyFilterAction ListTricountViewModel-------------- Tricounts= " + (Tricounts != null ? Tricounts.Count : "null"));
            Console.WriteLine("<---------------------------------------------------------------------------");
            Console.WriteLine("<-");
        }

        protected override void OnRefreshData() {
            Console.WriteLine(">-");
            Console.WriteLine(">--------------------------------------------------------------");
            Console.WriteLine(">------------- OnRefreshData ListTricountViewModel ------------ Tricounts =" + (Tricounts != null ? Tricounts.Count : "null"));
            Console.WriteLine(">--------------------------------------------------------------");
            Console.WriteLine(">-");
            //plus tard
            base.OnRefreshData();
           // Filter = "";
            ApplyFilterAction();
            Console.WriteLine("<-");
            Console.WriteLine("<--------------------------------------------------------------");
            Console.WriteLine("<------------- OnRefreshData ListTricountViewModel ------------ Tricounts =" +( Tricounts != null ? Tricounts.Count : "null"));
            Console.WriteLine("<--------------------------------------------------------------");
            Console.WriteLine("<-");
        }

        
    }

    

    
}
