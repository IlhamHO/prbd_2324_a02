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
using System.Windows.Shapes;

namespace prbd_2324_a02.View
{
    /// <summary>
    /// Logique d'interaction pour SignupView.xaml
    /// </summary>
    public partial class SignupView : WindowBase
    {
        public SignupView() {
            InitializeComponent();
        }
       

        private void btnCancel_Click(object sender, System.Windows.RoutedEventArgs e) {
            Close();
        }
     

    }
}
