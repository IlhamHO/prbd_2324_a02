
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Input;

namespace prbd_2324_a02.View
{
    public partial class ParticipantBalanceView : UserControlBase
    {
        public ParticipantBalanceView()
        {
            InitializeComponent();
            
        }

        private void ParticipantView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e) {
            Console.WriteLine("cool");
        }
    }
}
