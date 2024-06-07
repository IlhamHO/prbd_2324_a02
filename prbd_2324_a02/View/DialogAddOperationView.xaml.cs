using System.Windows.Controls;
using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Input;

namespace prbd_2324_a02.View
{
    public partial class DialogAddOperationView
    {
        public DialogAddOperationView(Tricount tricount, User currentUser, int operationId, bool isNew) {
            InitializeComponent();
            DataContext = new DialogAddOperationViewModel(tricount, currentUser, operationId, isNew);
        }
    }
}