using PRBD_Framework;
using prbd_2324_a02;
using prbd_2324_a02.Model;

namespace prbd_2324_a02.ViewModel
{
    public class ViewTricountOperationBalanceViewModel : ViewModelCommon
    {
        public ListParticipantBalanceViewModel ListParticipantBalanceViewModel { get; private set; }
        public ListOperationsViewModel ListOperationsViewModel { get; private set; }
        public Tricount _tricount;

        public Tricount Tricount {
            get => _tricount;
            set => SetProperty(ref _tricount, value);
        }

        public ViewTricountOperationBalanceViewModel(Tricount tricount) {
            Tricount = tricount;
            ListParticipantBalanceViewModel = new ListParticipantBalanceViewModel(tricount);
            ListOperationsViewModel = new ListOperationsViewModel(tricount);
            Register<Tricount>(App.Messages.MSG_NEWTRICOUNT, tricount => {
                Tricount = tricount;
            });
        }

        public Tricount getCurrentTricount() {
            return Tricount;
        }
    }
}