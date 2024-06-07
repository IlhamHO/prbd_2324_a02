
using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Input;

namespace prbd_2324_a02.View
{
    public partial class TricountCardView : UserControlBase
    {
        public TricountCardView()
        {
            InitializeComponent();
            
        }

        private void TricountCardView_OnMouseDoubleClick(object sender, MouseButtonEventArgs e) {
            (DataContext as TricountCardViewModel).DisplayTricountDetails.Execute(null);
        }
    }
}
