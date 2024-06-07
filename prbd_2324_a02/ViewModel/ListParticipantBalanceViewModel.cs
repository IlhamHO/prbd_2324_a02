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

        //Méthodes.
        protected override void OnRefreshData() {
            
            SortedParticipants = Tricount.Participants.OrderBy(p => p.FullName).ToList();

            ListParticipantVM = new ObservableCollection<ParticipantBalanceViewModel>(
                SortedParticipants.Select(participant => new ParticipantBalanceViewModel(participant, Tricount))
            );
            
            var maxBalance = SortedParticipants
                .Select(p => Math.Abs(p.TricountBalance(Tricount) ?? 0))
                .DefaultIfEmpty(0)
                .Max();

            ParticipantBalanceViewModel.MaxBalance = maxBalance;

        }
    }
   
}
