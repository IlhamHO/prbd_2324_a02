using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System.Windows.Controls;
using System.Windows.Input;

namespace prbd_2324_a02.View
{
    /// <summary>
    /// Interaction logic for ListOperationsView.xaml
    /// </summary>
    public partial class ListOperationsView : UserControlBase
    {
        public ListOperationsView() {
            InitializeComponent();
        }

        private void EditOperation_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
            
                //(DataContext as ListOperationsViewModel).AddOperation.Execute(null);
           
        }
    }
}
