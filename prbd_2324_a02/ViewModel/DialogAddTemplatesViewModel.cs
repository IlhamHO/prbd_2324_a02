using System.Windows.Input;
using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows;

namespace prbd_2324_a02.ViewModel
{
    public class DialogAddTemplatesViewModel : DialogViewModelBase<Tricount, PridContext>
    {
        public bool IsNew { get; set; }
        public Tricount Tricount { get; set; }
        public User CurrentUser { get; set; }
        public Template Template { get; set; }
        public ObservableCollectionFast<DialogRepartitionViewModel>Participants { get; set; }
        private string _titleTemplate;

        public string TitleTemplate {
            get => _titleTemplate;
            set => SetProperty(ref _titleTemplate, value, () => Validate());
        }
        public ICommand CancelAddTemplateCommand { get; set; }
        public ICommand SaveTemplateCommand { get; set; }

        public DialogAddTemplatesViewModel(Tricount tricount, User currentUser,ObservableCollectionFast<DialogRepartitionViewModel>participants ,bool isNew) {
            IsNew = isNew;
            Tricount = tricount;
            CurrentUser = currentUser;
            Participants = participants;
            Template = new Template();
            TitleTemplate = "New Template";
            CollapseWeight(true);

            CancelAddTemplateCommand = new RelayCommand(CancelTemplateCommand);
            SaveTemplateCommand = new RelayCommand(SaveTemplate, CanSaveTemplate);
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
            CollapseWeight(false);
            Template.TemplateTricountId = Tricount.TricountId;
            Template.TitleTemplate = TitleTemplate;

            if (IsNew) {
                Context.Add(Template);
                Context.SaveChanges();
                int templateId = Template.TemplateId;
                Console.WriteLine("L'id du nouveau template est : " + templateId);
                Participants.ToList().ForEach(t => {
                    t.saveTemplateItem(templateId);
                });
            }
            Context.SaveChanges();
            RaisePropertyChanged();
            NotifyColleagues(App.Messages.MSG_TEMPLATE_CHANGED);
            DialogResult = Tricount;
            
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