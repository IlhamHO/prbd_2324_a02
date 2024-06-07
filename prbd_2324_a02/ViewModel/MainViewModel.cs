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
            Console.Clear();
            Console.WriteLine(">- Console.Clear");
            Console.WriteLine(">--------------------------------------------------------------");
            Console.WriteLine(">------------- ResetDataCommand MainViewModel------------------");
            Console.WriteLine(">--------------------------------------------------------------");
            Console.WriteLine(">-");
            Console.WriteLine("");
            Console.WriteLine("Cold starting database... ");
            Console.WriteLine("");

            Console.WriteLine("Context.Database.EnsureDeleted");
            Console.WriteLine("");
            _ = Context.Database.EnsureDeleted();
            

            Console.WriteLine("");
            Console.WriteLine("Context.Database.EnsureCreated");
            Console.WriteLine("");
            _ = Context.Database.EnsureCreated();

            Console.WriteLine("");
            Console.WriteLine("ClearContext");
            Console.WriteLine("");
            
            App.ClearContext();

            Console.WriteLine("");
            Console.WriteLine("Context.Users.Find(CurrentUser.UserId)");
            Console.WriteLine("");
            Context.Users.Find(CurrentUser.UserId);

            Console.WriteLine("");
            Console.WriteLine("NotifyColleagues(ApplicationBaseMessages.MSG_REFRESH_DATA)");
            Console.WriteLine("");

            NotifyColleagues(ApplicationBaseMessages.MSG_REFRESH_DATA);
            
            Console.WriteLine("");
            Console.WriteLine("done" + CurrentUser.FullName);
            Console.WriteLine("");
            Console.WriteLine("<-");
            Console.WriteLine("<--------------------------------------------------------------");
            Console.WriteLine("<------------- ResetDataCommand MainViewModel---------------------");
            Console.WriteLine("<--------------------------------------------------------------");
            Console.WriteLine("<-");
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