using Newtonsoft.Json;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ListTricountViewModel : ViewModelCommon
    {
        //Propriétés
        private ObservableCollection<Tricount> _tricounts;
        public ObservableCollection<Tricount> Tricounts {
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
            DisplayTricountDetails = new RelayCommand(() => {
                Console.WriteLine("Je double click sur un tricount");
                
            });

        }

        //Méthodes
        private void ApplyFilterAction() {
            Console.WriteLine("Je tape dans la zone Filter. " + Filter);
            var query = from tricount in CurrentUser.OtherTricounts where
                        tricount.TitleTricount.Contains(Filter) ||
                        tricount.Description.Contains(Filter) ||
                        tricount.Operations.Any(o => o.TitleOperation.Contains(Filter)) ||
                        tricount.Participants.Any(p => p.FullName.Contains(Filter))                        
                        select tricount;
            Tricounts = new ObservableCollection<Tricount>(query);
            Console.WriteLine($"{query.Count()} Tricounts trouvé");
        }

        protected override void OnRefreshData() {
            //plus tard
        }
    }

    

    
}
