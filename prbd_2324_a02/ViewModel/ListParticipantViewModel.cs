using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ListParticipantViewModel : ViewModelCommon
    {
        //Propriétés
        private readonly Tricount _tricount;


        public Tricount Tricount {
            get => _tricount;
            private init => SetProperty(ref _tricount, value);
        }

        private List<User> _sortedParticipants;

        public List<User> SortedParticipants {
            get => _sortedParticipants;
            set => SetProperty(ref _sortedParticipants, value);
        }

        public ICollection<ParticipantViewModel> listParticipantVM { get; private set; }


        //Constructeur
        public ListParticipantViewModel(Tricount tricount) : base() {
            double MaxBalance=0.0;
            Tricount = tricount;
            SortedParticipants = Tricount.Participants.OrderBy(p => p.FullName).ToList();
            listParticipantVM = new ObservableCollection<ParticipantViewModel>();
            Console.Clear();
            foreach (var participant in SortedParticipants) {
                var ParticipantViewModel = new ParticipantViewModel(participant, tricount);
                listParticipantVM.Add((ParticipantViewModel)ParticipantViewModel);
                Console.WriteLine("ParticipantViewModel " + ParticipantViewModel.FullName );
                if (MaxBalance < Math.Abs((double)participant.TricountBalance(tricount)))
                    MaxBalance = Math.Abs((double)participant.TricountBalance(tricount));
            }
            ParticipantViewModel.MaxBalance = MaxBalance;
        }

        //Méthodes
        

    }   
}
