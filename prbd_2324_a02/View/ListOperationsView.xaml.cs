using prbd_2324_a02.ViewModel;
using PRBD_Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prbd_2324_a02.View
{
    /// <summary>
    /// Logique d'interaction pour ListOperationsView.xaml
    /// </summary>
    public partial class ListOperationsView : UserControlBase
    {
        public ListOperationsView()
        {
            InitializeComponent();
        }

        private void EditOperation_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
            (DataContext as ListOperationsViewModel).DisplayTricountDetails.Execute(null);
        }
    }
}
