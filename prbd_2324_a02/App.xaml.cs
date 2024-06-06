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
        MSG_SIGNUP,
        MSG_TRICOUNT_CHANGED,
        MSG_TEMPLATE_CHANGED,
        MSG_CLOSE_TAB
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

        //afficher le nombre d'opération auquel participe chaque user dans un tricount donnée:
        int tricountId = 4; // ID du tricount spécifique

        var result = from operation in Context.Operations
                     join repartition in Context.Repartitions on operation.OperationId equals repartition.OperationId
                     where operation.TricountId == tricountId // Filtrer par l'identifiant du tricount
                     group operation by repartition.UserId into g
                     select new {
                         UserId = g.Key,
                         OperationsCount = g.Count()
                     };

        // Maintenant, vous pouvez utiliser le résultat comme vous le souhaitez
        foreach (var item in result) {
            Console.WriteLine($"User {item.UserId} is involved in {item.OperationsCount} operations in tricount {tricountId}.");
        }


      
        int participantId = 2; // ID du participant spécifique

        var expensesPerParticipant = from operation in Context.Operations
                     join repartition in Context.Repartitions on operation.OperationId equals repartition.OperationId
                     where operation.TricountId == tricountId && repartition.UserId == participantId // Filtrer par l'identifiant du tricount et du participant
                     group operation by repartition.UserId into g
                     select new {
                         UserId = g.Key,
                         OperationsCount = g.Count(),
                     };

        // Maintenant, vous pouvez utiliser le résultat comme vous le souhaitez
        foreach (var item in expensesPerParticipant) {
            Console.WriteLine($"User {item.UserId} is involved in {item.OperationsCount} operations in tricount {tricountId}.");
        }

        //Participants dans une template d'un tricount donnée:
        int givenTricountId = 4; // Id du Tricount donné
        int givenTemplateId = 1; // Id du Template donné

        var query = from ti in Context.Template_Items
                    join t in Context.Templates on ti.TemplateId equals t.TemplateId
                    join u in Context.Users on ti.UserId equals u.UserId
                    where t.TemplateTricountId == givenTricountId && t.TemplateId == givenTemplateId
                    select new {
                        UserId = u.UserId,
                        UserEmail = u.Email,
                        UserFullName = u.FullName,
                        TemplateId = t.TemplateId,
                        TemplateTitle = t.TitleTemplate,
                        TricountId = t.TemplateTricountId,
                        Weight = ti.Weight
                    };

        foreach (var u in query) {
            Console.WriteLine(u.UserFullName);
        }


    }
}