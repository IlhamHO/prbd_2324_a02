using System.Windows.Input;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows;
using Avalonia.Markup.Xaml.Templates;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddTemplatesViewModel : DialogViewModelBase<Tricount, PridContext>
    {
        public bool IsNew { get; set; }
        public Tricount Tricount { get; set; }
        public User CurrentUser { get; set; }
        public Model.Template Template { get; set; }
        public ObservableCollectionFast<DialogRepartitionViewModel>Participants { get; set; }
        
        private string _titleTemplate;
        public string TitleTemplate {
            get => _titleTemplate;
            set => SetProperty(ref _titleTemplate, value, () => Validate());
        }

        private string _windowTitle;
        public string WindowTitle {
            get => _windowTitle;
            set => SetProperty(ref _windowTitle, value);
        }

        public ICommand CancelAddTemplateCommand { get; set; }
        public ICommand SaveTemplateCommand { get; set; }

        public DialogAddTemplatesViewModel(Tricount tricount, User currentUser, ObservableCollectionFast<DialogRepartitionViewModel> participants, bool isNew)
           {
            IsNew = isNew;
            Tricount = tricount;
            CurrentUser = currentUser;
            Participants = participants;
            Template = new Model.Template();
            TitleTemplate = "New Template";
            CollapseWeight(true);

            CancelAddTemplateCommand = new RelayCommand(CancelTemplateCommand);
            SaveTemplateCommand = new RelayCommand(SaveTemplate, CanSaveTemplate);
        }

        public DialogAddTemplatesViewModel(Tricount tricount, User currentUser,ObservableCollectionFast<DialogRepartitionViewModel>participants ,bool isNew, Model.Template template = null
            ) {
            IsNew = isNew;
            Tricount = tricount;
            CurrentUser = currentUser;
            Participants = participants;
           // Template = new Template();
           // TitleTemplate = "New Template";
            CollapseWeight(true);
           
            TitleTemplate = template.TitleTemplate;
            WindowTitle = isNew ? "Add Template" : "Edit Template";

            CancelAddTemplateCommand = new RelayCommand(CancelTemplateCommand);
            SaveTemplateCommand = new RelayCommand(SaveTemplate, CanSaveTemplate);

            if (!IsNew && template != null) {
                LoadTemplateData(template);
            } else if (IsNew) {
                LoadTemplateData(new Model.Template());
                TitleTemplate = "New Template";
            }
        }

        private void LoadTemplateData(Model.Template template) {
            TitleTemplate = template.TitleTemplate;

            // Effacer les participants actuels pour éviter les doublons
            Participants.Clear();

            var allParticipants = Context.Users.ToList(); // Récupérer tous les utilisateurs

            if (template.TemplateId != 0) // Template existant
            {
                var participantsQuery = from ti in Context.Template_Items
                                        where ti.TemplateId == template.TemplateId
                                        select new {
                                            UserId = ti.UserId,
                                            Weight = ti.Weight
                                        };

                var templateParticipants = participantsQuery.ToList();

                foreach (var user in allParticipants) {
                    var templateParticipant = templateParticipants.FirstOrDefault(tp => tp.UserId == user.UserId);
                    var weight = templateParticipant != null ? templateParticipant.Weight : 0;
                    var isChecked = templateParticipant != null; // Cocher uniquement les participants du template existant
                    Participants.Add(new DialogRepartitionViewModel(user, false, weight) { IsCheckedWeight = isChecked });
                }
            } else // Nouveau template
              {
                foreach (var user in allParticipants) {
                    Participants.Add(new DialogRepartitionViewModel(user, false, 1) { IsCheckedWeight = true });
                }
            }
        }




        public DialogAddTemplatesViewModel() {}

        private void CollapseWeight(bool value) {
            Participants.ToList().ForEach(item => item.WeightCollapse(value));
        }

        private void CancelTemplateCommand() {
            CollapseWeight(false);
            var window = Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.IsActive);
            if (window != null) {
                window.DialogResult = false;
                window.Close();
            }
        }

        private void SaveTemplate() {
            // Ensure Template is not null
            if (Template != null) {
                CollapseWeight(false);
                Template.TemplateTricountId = Tricount.TricountId;
                Template.TitleTemplate = TitleTemplate;

                if (IsNew) {
                    Context.Add(Template);
                    Context.SaveChanges();
                    int templateId = Template.TemplateId;
                    Console.WriteLine("L'id du nouveau template est : " + templateId);
                    // Ensure Participants is not null
                    if (Participants != null) {
                        Participants.ToList().ForEach(t => {
                            t.saveTemplateItem(templateId);
                        });
                    }
                } else {
                    Context.Update(Template);
                    if (Participants != null) {
                        Participants.ToList().ForEach(t => {
                            t.updateTemplateItem(Template.TemplateId);
                        });
                    }
                }
                Context.SaveChanges();
                RaisePropertyChanged();
                NotifyColleagues(App.Messages.MSG_TEMPLATE_CHANGED);
                DialogResult = Tricount;
            } else {
                // Handle null Template
                Console.WriteLine("Template is null.");
            }
        }

        private bool CanSaveTemplate() {
            return !HasErrors;
        }

        public override bool Validate() {
            ClearErrors();
            if(string.IsNullOrEmpty(TitleTemplate)) {
                AddError(nameof(TitleTemplate), "Required");
            }else if (TitleTemplate.Length < 3) {
                AddError(nameof(TitleTemplate), "Lenght must be >= 3");
            }else if (TitleTemplate.Equals("New Template")) {
                AddError(nameof(TitleTemplate), "Enter a new template name. ");
            }
            return !HasErrors;
        }
    }
}