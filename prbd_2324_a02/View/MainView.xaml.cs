using PRBD_Framework;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace prbd_2324_a02.View;

public partial class MainView : WindowBase
{
    public MainView() {
        InitializeComponent();
        
    }

    private void MenuLogout_Click(object sender, System.Windows.RoutedEventArgs e) {
        NotifyColleagues(App.Messages.MSG_LOGOUT);
    }

    private void WindowBase_KeyDown(object sender, KeyEventArgs e) {
        if (e.Key == Key.Q && Keyboard.IsKeyDown(Key.LeftCtrl))
            Close();
    }

    // Nécessaire pour pouvoir Dispose tous les UC et leur VM
    protected override void OnClosing(CancelEventArgs e) {
        base.OnClosing(e);
        //tabControl.Dispose();    pour plus tard dans il y aura le uc du tabControl
    }
}