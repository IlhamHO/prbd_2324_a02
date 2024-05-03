using prbd_2324_a02.Model;
using prbd_2324_a02.ViewModel;
using System.Windows;
using System.Globalization;
using PRBD_Framework;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace prbd_2324_a02;

public partial class App : ApplicationBase<User,PridContext> {

    public enum Messages
    {
        MSG_LOGIN,
        MSG_REFRESH_MESSAGES,
        MSG_LOGOUT,
        MSG_NEWTRICOUNT,
        MSG_TITLETRICOUNT_CHANGED,
        MSG_DISPLAY_TRICOUNT,
        MSG_EDIT_TRICOUNT,
<<<<<<< HEAD
        MSG_SIGNUP,
        MSG_USER_ADDED,
=======
        MSG_SIGNUP

>>>>>>> 4797deb3be0dd9df1973efd35b09de1c43c9ee75
    }
        public static PridContext Context { get; private set; } = new PridContext();

    public App() {
        var ci = new CultureInfo("fr-BE") {
            DateTimeFormat = {
                ShortDatePattern = "dd/MM/yyyy",
                DateSeparator = "/"
            }
        };
        CultureInfo.DefaultThreadCurrentCulture = ci;
        CultureInfo.DefaultThreadCurrentUICulture = ci;
        CultureInfo.CurrentCulture = ci;
        CultureInfo.CurrentUICulture = ci;
    }

    protected override void OnStartup(StartupEventArgs e) {

        Register<User>(this, Messages.MSG_LOGIN, user => {
            Login(user);
            NavigateTo<MainViewModel, User, PridContext>();
        });

        Register(this, Messages.MSG_LOGOUT, () => {
            Logout();
            NavigateTo<LoginViewModel, User, PridContext>();
        });

        Register<User>(this, Messages.MSG_SIGNUP, user => {
            Signup();
            NavigateTo<LoginViewModel, User, PridContext>();
        });

        PrepareDatabase();
        TestQueries();

    }

    private void Signup() {
        throw new NotImplementedException();
    }

    private static void PrepareDatabase() {
        // Clear database and seed data
        Context.Database.EnsureDeleted();
        Context.Database.EnsureCreated();

        // Cold start
        Console.Write("Cold starting database... ");
        Context.Users.Find(1);
        Console.WriteLine("done");
    }

    protected override void OnRefreshData() {
        if (CurrentUser?.UserId != null)
            CurrentUser = User.GetByUser(CurrentUser.UserId);
    }

    private static void TestQueries() {
        // Un endroit pour tester vos requêtes LINQ
        Console.WriteLine("Test de la Répartition :");
        foreach (var repartition in Context.Repartitions) {
            Console.WriteLine("Repartition id : ");
        }


        // Afficher les dates/heures de création des tricounts auxquels au moins deux personnes sont inscrites, triées par ordre chronologique
        var query1 = from t in Context.Tricounts
                     where Context.Subscriptions.Count(s => s.TricountId == t.TricountId) >= 2
                     orderby t.CreateAtTricount
                     select t.CreateAtTricount;

        foreach (var creationDate in query1)
        {
            Console.WriteLine(creationDate);
        }

        //lister les noms des participants qui ne sont pas admin qui ont initié des opérations dans des tricounts auquels ils ne sont pas createur
        var query2 = (from op in Context.Operations
                     join user in Context.Users on op.InitiatorId equals user.UserId
                     join tricount in Context.Tricounts on op.TricountId equals tricount.TricountId
                     where user.Role != Role.Administrator && user.UserId != tricount.CreatorUserId
                     select user.FullName).Distinct(); 

        foreach (var participantName in query2) {
            Console.WriteLine(participantName);
        }


        //afficher le titre des opérations auquel participent plus de 2 personnes
        var query3 = from op in Context.Operations
                     join rep in Context.Repartitions on op.OperationId equals rep.OperationId
                     group op by op.TitleOperation into grouped
                     where grouped.SelectMany(g => g.Repartitions.Select(r => r.UserId)).Distinct().Count() > 2
                     select grouped.Key;
       
        foreach (var operationTitle in query3) {
            Console.WriteLine(operationTitle);
        }


    }
}