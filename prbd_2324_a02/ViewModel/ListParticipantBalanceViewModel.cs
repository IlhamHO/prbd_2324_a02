using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ListParticipantBalanceViewModel : ViewModelCommon
    {
        //Propriétés
        private Tricount _tricount;


        public Tricount Tricount {
            get => _tricount;
            private set => SetProperty(ref _tricount, value);
        }

        private List<User> _sortedParticipants;

        public List<User> SortedParticipants {
            get => _sortedParticipants;
            set => SetProperty(ref _sortedParticipants, value);
        }

        private ICollection<ParticipantBalanceViewModel> _listParticipantVM;
        public ICollection<ParticipantBalanceViewModel> ListParticipantVM {
            get => _listParticipantVM;
            private set => SetProperty(ref _listParticipantVM, value); 
        }


        //Constructeur
        public ListParticipantBalanceViewModel(Tricount tricount) : base() {
            
            Tricount = tricount;
            OnRefreshData();
            
            Register<Tricount>(App.Messages.MSG_TRICOUNT_CHANGED, tricount => {
                Tricount = tricount;
                OnRefreshData();
            });
        }

        //Méthodes
        protected override void OnRefreshData() {
            double MaxBalance = 0.0;
            SortedParticipants = Tricount.Participants.OrderBy(p => p.FullName).ToList();
            ListParticipantVM = new ObservableCollection<ParticipantBalanceViewModel>();
            Console.Clear();
            foreach (var participant in SortedParticipants) {
                var ParticipantViewModel = new ParticipantBalanceViewModel(participant, Tricount);
                ListParticipantVM.Add((ParticipantBalanceViewModel)ParticipantViewModel);
                Console.WriteLine("ParticipantViewModel " + ParticipantViewModel.FullName);
                if (MaxBalance < Math.Abs((double)participant.TricountBalance(Tricount)))
                    MaxBalance = Math.Abs((double)participant.TricountBalance(Tricount));
            }
            ParticipantBalanceViewModel.MaxBalance = MaxBalance;
        }

    }   
}
