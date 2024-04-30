using prbd_2324_a02.Model;
using System;
using PRBD_Framework;

namespace prbd_2324_a02.View
{
    /// <summary>
    /// Logique d'interaction pour LoginView.xaml
    /// </summary>
    public partial class LoginView : WindowBase
    {
        public LoginView() {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, System.Windows.RoutedEventArgs e) {
            Close();
        }

    }
}
