using Azure;
using prbd_2324_a02.Model;
using PRBD_Framework;
using Operation = prbd_2324_a02.Model.Operation;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddOperationRepartitionViewModel : ViewModelCommon
    {
        private User _participant;

        public User Participant {
            get => _participant;
            set => SetProperty(ref _participant, value);
        }

        public DialogAddOperationRepartitionViewModel(User participant) {
            Participant = participant;
        }
    }
}