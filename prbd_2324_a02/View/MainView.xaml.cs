using prbd_2324_a02.Model;
using PRBD_Framework;
using System.ComponentModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace prbd_2324_a02.View;

public partial class MainView : WindowBase
{
    //Constructeur
    public MainView() {
        InitializeComponent();

        Register<Tricount>(App.Messages.MSG_TITLETRICOUNT_CHANGED,
            tricount => DoRenameTab(string.IsNullOrEmpty(tricount.TitleTricount) ? "<New Tricount>" : tricount.TitleTricount));
        Register<Tricount>(App.Messages.MSG_NEWTRICOUNT, 
            tricount => DoDisplayTricount(tricount, true, false));
        Register<Tricount>(App.Messages.MSG_DISPLAY_TRICOUNT,
            tricount => DoDisplayTricount(tricount, false, false));
        Register<Tricount>(App.Messages.MSG_EDIT_TRICOUNT,
            tricount => DoDisplayTricount(tricount, false, true));
        Register<string>(App.Messages.MSG_CLOSE_TAB, CloseTab);
    }

    //Méthode

    private void CloseTab(string tag) {
        var tab = tabControl.FindByTag(tag);
        if (tab != null) {
            tabControl.Items.Remove(tab);
        }
    }

    private void DoDisplayTricount(Tricount tricount, bool isNew, bool isEdit) {
        if (tricount != null) {
            OpenTab(isNew ? "<New Tricount>" : tricount.TitleTricount, tricount.TitleTricount, () => new TricountDetailView(tricount, isNew, isEdit));
        }
    }
    
    private void DoRenameTab(string header) {
        if (tabControl.SelectedItem is TabItem tab) {
            MyTabControl.RenameTab(tab, header);
            tab.Tag = header;
        }
    }
    
    private void OpenTab(string header, string tag, Func<UserControlBase> createView) {
        var tab = tabControl.FindByTag(tag);
        if (tab == null)
            tabControl.Add(createView(), header, tag);
        else
            tabControl.SetFocus(tab);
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
        tabControl.Dispose();    //pour plus tard dans il y aura le uc du tabControl
    }
}