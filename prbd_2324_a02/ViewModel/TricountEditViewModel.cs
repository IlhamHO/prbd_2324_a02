using prbd_2324_a02.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PRBD_Framework;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace prbd_2324_a02.ViewModel
{
    public class TricountEditViewModel : ViewModelCommon
    {
        // Attribut
      //  public event Action<bool> EditModeChanged;
      //  public event Action ValueChanged;

        public ObservableCollectionFast<User> Participants { get; set; } = new();

        public ObservableCollectionFast<User> AvailableUsers { get; set; } = new();

        public ObservableCollectionFast<Template> Templates { get; set; } = new();
   
        private User _selectedUser;
        public User SelectedUser {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }
        public string ListTemplateIsVisible => IsVisibleListViewTemplate();

        public ICommand AddParticipantCommand { get; set; }
        public ICommand AddMyselfCommand { get; set; }
        public ICommand AddEverybodyCommand { get; set; }
        public ICommand RemoveParticipantCommand { get; set; }
        public ICommand AddTemplateCommand { get; set; }
        private Template _newTemplate;
        public Template NewTemplate {
            get => _newTemplate;
            set => SetProperty(ref _newTemplate, value);
        }
        public Tricount Tricount { get; set; }
        private bool _isNew;
        public bool IsNew {
            get => _isNew;
            set => SetProperty(ref _isNew, value);
        }

        private string _titleTricount;
        public string TitleTricount {
            get => string.IsNullOrEmpty(Tricount.TitleTricount) ? "" : Tricount.TitleTricount;
            set => SetProperty(ref _titleTricount, value, () => {
                Tricount.TitleTricount = value;
                Validate();
            });
        }

        private string _description;
        public string Description {
            get => string.IsNullOrEmpty(Tricount.Description) ? "" : Tricount.Description;
            set => SetProperty(ref _description, value, () => Tricount.Description = value);
        }

        private DateTime _selectedDateTime;
        public DateTime SelectedDateTime {
            get => _selectedDateTime = Tricount.CreateAtTricount;
            set {
                SetProperty(ref _selectedDateTime, value);
                Validate();
            }
        }

        private ObservableCollection<string> _displayParticipants;
        public ObservableCollection<string> DisplayParticipants {
            get => _displayParticipants;
            set => SetProperty(ref _displayParticipants, value);
        }



        public TricountEditViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
            
            // OnRefreshData();
            LoadParticipants();
            LoadAvailableUsers();
            LoadTemplates();
            NewTemplate = new Template();
        
            AddParticipantCommand = new RelayCommand(AddParticipant, CanAddParticipant);
            AddMyselfCommand = new RelayCommand(AddMyself, CanAddMyself);
            AddEverybodyCommand = new RelayCommand(AddEverybody, CanAddEverybody);
            RemoveParticipantCommand = new RelayCommand<User>(RemoveParticipant, CanRemoveParticipant);
            AddTemplateCommand = new RelayCommand(AddTemplate, CanAddTemplate);
        }
        private bool _isCreator;
        public bool IsCreator {
            get => _isCreator;
            set => SetProperty(ref _isCreator, value);
        }

        protected override void OnRefreshData() {

            if (IsNew) {
                // Afficher le créateur du Tricount s'il s'agit d'un nouveau Tricount
                Participants.Clear();
                User currentUser = CurrentUser;
                Participants.Add(currentUser);
            } else {
                // Afficher la liste des participants si c'est un Tricount à éditer
                Participants.Clear();
                foreach (var participant in Tricount.Participants) {
                    Participants.Add(participant);
                }
            }

        }

        private bool IsTitleDuplicate(string title) {
            if (!string.IsNullOrWhiteSpace(title)) {
                Console.WriteLine("Je vérifie l'unicité du titre");
                var creatorId = CurrentUser.UserId;
                var ToLowerTitle = title.ToLower();
                Console.WriteLine("Le contenu du champ : " + ToLowerTitle + " et l'id utilisateur : " + creatorId) ;
                var result = App.Context.Tricounts.Any(t => t.TitleTricount.ToLower() == ToLowerTitle && t.CreatorUserId == creatorId && IsNew == true);
                Console.WriteLine("Le résultat est : " + result);
                return result;
            }
            return false;
        }

        
        private bool ValidateTitleTricount() {
            if (string.IsNullOrEmpty(TitleTricount)) {
                AddError(nameof(TitleTricount), "required");
            } 
            else if (IsTitleDuplicate(TitleTricount)) {
                AddError(nameof(TitleTricount), "Title must be unique");
            } else if(TitleTricount.Length < 3) {
                AddError(nameof(TitleTricount), "Lenght must be >= 3");
                
            }
            return !HasErrors;
        }

        private bool ValidateDate() {
            if (SelectedDateTime > DateTime.Now || SelectedDateTime < Tricount.CreateAtTricount) {
                AddError(nameof(SelectedDateTime), "Bad Date");
            }
            return !HasErrors;
        }

        public override bool Validate() {
            ClearErrors();
            ValidateTitleTricount();
            ValidateDate();
            RaisePropertyChanged(nameof(HasErrors));
            return !HasErrors;
        }

        private void LoadTemplates() {
            if (IsNew) {
                Templates.Clear();

            } else {
                Templates.Clear();
                foreach (var template in Tricount.Templates) {
                    Templates.Add(template);
                }
            }
        }

        private void LoadParticipants() {
            if (IsNew) {
                // Afficher le créateur du Tricount s'il s'agit d'un nouveau Tricount
                Participants.Clear();
                User currentUser = CurrentUser;
                IsCreator = true; // Définir le créateur comme true
                Participants.Add(currentUser);
            } else {
                // Afficher la liste des participants si c'est un Tricount à éditer
                Participants.Clear();
                foreach (var participant in Tricount.Participants) {
                    // Définir IsCreator en fonction de si le participant est le créateur ou non
                    if(participant.UserId == Tricount.CreatorUserId) {
                        IsCreator = true; // Définir le créateur comme true
                    }
                    Participants.Add(participant);

                }
            }
        
            
            /*
            Participants.Clear();
            foreach (var participant in Tricount.Participants) {
                Participants.Add(participant);
            }
            if (!Participants.Contains(CurrentUser)) {
                Participants.Add(CurrentUser);
            }
            */
        }
    
        private void LoadAvailableUsers() {
            AvailableUsers.Clear();
            var allUsers = Context.Users.ToList();
            var participantsIds = Participants.Select(p => p.UserId).ToHashSet();

            // Exclure les utilisateurs qui sont déjà des participants
            var availableUsers = allUsers.Where(u => !participantsIds.Contains(u.UserId)).OrderBy(u => u.FullName).ToList();

            foreach (var user in availableUsers) {
                AvailableUsers.Add(user);
            }
        }


        private void AddParticipant() {
            if (SelectedUser != null) {
                Participants.Add(SelectedUser);
                AvailableUsers.Remove(SelectedUser);
                SelectedUser = null;
            }
        }

        private bool CanAddParticipant() {
            return SelectedUser != null;
        }

        private void AddMyself() {
            if (!Participants.Contains(CurrentUser)) {
                Participants.Add(CurrentUser);
                AvailableUsers.Remove(CurrentUser);
            }
        }

        private bool CanAddMyself() {
            return !Participants.Contains(CurrentUser);
        }

        private void AddEverybody() {
            foreach (var user in AvailableUsers.ToList()) {
                Participants.Add(user);
                AvailableUsers.Remove(user);
            }
        }

        private bool CanAddEverybody() {
            return AvailableUsers.Any();
        }

        private void RemoveParticipant(User user) {
            if (user != null && user != CurrentUser && !IsUserInvolvedInExpenses(user)) {
                Participants.Remove(user);
                AvailableUsers.Add(user);
            }
        }

        private bool CanRemoveParticipant(User user) {
            return user != null && user != CurrentUser && !IsUserInvolvedInExpenses(user);
        }

        private bool IsUserInvolvedInExpenses(User user) {
            return Tricount.Operations.Any(o => o.InitiatorId == user.UserId);
        }

        private void AddTemplate() {
            if (NewTemplate != null && !string.IsNullOrWhiteSpace(NewTemplate.TitleTemplate)) {
                Templates.Add(NewTemplate);
                Tricount.Templates.Add(NewTemplate);
                NewTemplate = new Template();  // Reset the new template
            }
        }

        private bool CanAddTemplate() {
            return IsNew ? false : true; 
        }

        private string IsVisibleListViewTemplate() {
            return IsNew ? "Collapsed" : "Visible";
        }


    }

}