using Avalonia.Markup.Xaml.Templates;
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Controls;

namespace prbd_2324_a02.View
{
    public partial class DialogAddTemplatesView
    {
        public DialogAddTemplatesView(Tricount tricount, User currentUser, ObservableCollectionFast<DialogRepartitionViewModel> participants, bool isNew, Model.Template template) {
            InitializeComponent();
            DataContext = new DialogAddTemplatesViewModel(tricount, currentUser, participants, isNew, template);
            titleTemplate.Focus();
        }

        // Constructeur sans le paramètre template, qui appelle le constructeur avec template avec la valeur par défaut null pour le paramètre template
        public DialogAddTemplatesView(Tricount tricount, User currentUser, ObservableCollectionFast<DialogRepartitionViewModel> participants, bool isNew)
        {
            InitializeComponent();
            DataContext = new DialogAddTemplatesViewModel(tricount, currentUser, participants, isNew);
            titleTemplate.Focus();

        }
    }
}