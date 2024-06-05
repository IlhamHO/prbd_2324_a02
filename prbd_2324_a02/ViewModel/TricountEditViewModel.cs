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

        public ObservableCollectionFast<Template> Templates { get; set; } = new();
   
        public string ListTemplateIsVisible => IsVisibleListViewTemplate();
        public ICommand AddTemplateCommand { get; set; }

        private Template _newTemplate;
        public Template NewTemplate {
            get => _newTemplate;
            set => SetProperty(ref _newTemplate, value);
        }
    
        public ParticipantListViewModel ParticipantListVm { get; }

        public TricountEditViewModel(Tricount tricount, bool isNew) {
            Tricount = tricount;
            IsNew = isNew;
            ParticipantListVm = new ParticipantListViewModel(tricount, isNew);
           
            LoadTemplates();
            NewTemplate = new Template();
            AddTemplateCommand = new RelayCommand(AddTemplate, CanAddTemplate);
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