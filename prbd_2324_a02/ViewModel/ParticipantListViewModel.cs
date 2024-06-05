using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel
{
    public class ParticipantListViewModel : ViewModelCommon
    {
        public Tricount Tricount { get; set; }
        private bool _isNew;

        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        private ObservableCollectionFast<ParticipantViewModel> participants = new();
        public ObservableCollectionFast<ParticipantViewModel> Participants {
            get => participants;
            set => SetProperty(ref participants, value);
        }

        private ObservableCollectionFast<User> availableUsers = new();
        public ObservableCollectionFast<User> AvailableUsers {
            get => availableUsers;
            set => SetProperty(ref availableUsers, value);
        }

        private User selectedUser;
        public User SelectedUser {
            get => selectedUser;
            set => SetProperty(ref selectedUser, value);
        }

        public ICommand AddParticipantCommand { get; set; }
        public ICommand AddMyselfCommand { get; set; }
        public ICommand AddEverybodyCommand { get; set; }
        public ICommand RemoveParticipantCommand { get; set; }

        public ParticipantListViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
            LoadParticipants();
            LoadAvailableUsers();

            AddParticipantCommand = new RelayCommand(AddParticipant, CanAddParticipant);
            AddMyselfCommand = new RelayCommand(AddMyself, CanAddMyself);
            AddEverybodyCommand = new RelayCommand(AddEverybody, CanAddEverybody);
            RemoveParticipantCommand = new RelayCommand<ParticipantViewModel>(RemoveParticipant, CanRemoveParticipant);
        }

        private void LoadParticipants() {
            Participants.Clear();
            if (IsNew) {
                Participants.Add(new ParticipantViewModel(CurrentUser, true, Tricount, IsNew)); // CurrentUser est le créateur
            } else {
                foreach (var participant in Tricount.Participants) {
                    bool isCreator = participant.UserId == Tricount.CreatorUserId;
                    Participants.Add(new ParticipantViewModel(participant, isCreator, Tricount, IsNew));
                }
            }
        }

        private void LoadAvailableUsers() {
            AvailableUsers.Clear();
            var allUsers = Context.Users.ToList();
            var participantIds = Participants.Select(p => p.User.UserId).ToHashSet();

            var availableUsers = allUsers.Where(u => !participantIds.Contains(u.UserId)).OrderBy(u => u.FullName).ToList();

            foreach (var user in availableUsers) {
                AvailableUsers.Add(user);
            }
        }

        private void AddParticipant() {
            if (SelectedUser != null) {
                Participants.Add(new ParticipantViewModel(SelectedUser, false, Tricount, IsNew));
                AvailableUsers.Remove(SelectedUser);
                SelectedUser = null;
            }
        }

        private bool CanAddParticipant() {
            return SelectedUser != null;
        }

        private void AddMyself() {
            if (!Participants.Any(p => p.User == CurrentUser)) {
                Participants.Add(new ParticipantViewModel(CurrentUser, false, Tricount, IsNew));
                AvailableUsers.Remove(CurrentUser);
            }
        }

        private bool CanAddMyself() {
            return !Participants.Any(p => p.User == CurrentUser);
        }

        private void AddEverybody() {
            foreach (var user in AvailableUsers.ToList()) {
                Participants.Add(new ParticipantViewModel(user, false, Tricount, IsNew));
                AvailableUsers.Remove(user);
            }
        }

        private bool CanAddEverybody() {
            return AvailableUsers.Any();
        }
        /*

        private void RemoveParticipant(ParticipantViewModel participantVm) {
            if (participantVm != null && participantVm.User != CurrentUser && !IsUserInvolvedInExpenses(participantVm.User)) {
                Participants.Remove(participantVm);
                AvailableUsers.Add(participantVm.User);
            }
        }

        private bool CanRemoveParticipant(ParticipantViewModel participantVm) {
            return participantVm != null && participantVm.User != CurrentUser && (!IsUserInvolvedInExpenses(participantVm.User) );
        }*/


        private void RemoveParticipant(object parameter) {
            if (parameter is ParticipantViewModel participant) {
                Tricount.Participants.Remove(participant.User);
                Participants.Remove(participant);
                AvailableUsers.Add(participant.User);
            }
        }

        private bool CanRemoveParticipant(object parameter) {
            if (parameter is ParticipantViewModel participant) {
                return participant.CanRemoveParticipant;
            }
            return false;
        }


        private bool IsUserInvolvedInExpenses(User user) {
            return Tricount.Operations.Any(o => o.InitiatorId == user.UserId);
        }
    }
}


