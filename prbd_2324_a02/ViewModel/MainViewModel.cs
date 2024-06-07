using prbd_2324_a02.Model;
using PRBD_Framework;
using System.Windows.Input;

namespace prbd_2324_a02.ViewModel;

public class MainViewModel : ViewModelCommon
{
    public ICommand ReloadDataCommand { get; set; }
    public ICommand ResetDataCommand { get; set; }

    public MainViewModel() : base() {
        ReloadDataCommand = new RelayCommand(() => {
            // refuser un reload s'il y a des changements en cours
            if (Context.ChangeTracker.HasChanges()) return;
            // permet de renouveller le contexte EF
            App.ClearContext();
            // notifie tout le monde qu'il faut rafraîchir les données
            NotifyColleagues(ApplicationBaseMessages.MSG_REFRESH_DATA);
        });
        ResetDataCommand = new RelayCommand(() => {
            _ = Context.Database.EnsureDeleted();
            _ = Context.Database.EnsureCreated();
            App.ClearContext();            
            Context.Users.Find(CurrentUser.UserId);
            NotifyColleagues(ApplicationBaseMessages.MSG_REFRESH_DATA);
        });
    }
    public static string Title {
        get => $"Hey {CurrentUser?.FullName}";
    }
 
    protected override void OnRefreshData() {
        // pour plus tard
        Console.WriteLine(">-");
        Console.WriteLine(">--------------------------------------------------------------");
        Console.WriteLine(">------------- OnRefreshData MainViewModel---------------------");
        Console.WriteLine(">--------------------------------------------------------------");
        Console.WriteLine(">-");
        base.OnRefreshData();
        Console.WriteLine("<-");
        Console.WriteLine("<--------------------------------------------------------------");
        Console.WriteLine("<------------- OnRefreshData MainViewModel---------------------");
        Console.WriteLine("<--------------------------------------------------------------");
        Console.WriteLine("<-");
    }
}