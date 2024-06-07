using Newtonsoft.Json.Linq;
using PRBD_Framework;
using System.DirectoryServices.ActiveDirectory;
using System.Security.Cryptography.Xml;

namespace prbd_2324_a02.Model;

public enum Role {
    Member = 1,
    Administrator = 2
}
public class User : EntityBase<PridContext>
{
    public int UserId { get; set; }
    public string Email {  get; set; }
    public string HashedPassword {  get; set; }
    public string FullName { get; set; }
    public Role Role { get; set; } = Role.Member;
    public string Iban {  get; set; }

    public virtual ICollection<Tricount> MyTricounts { get; set; } = new HashSet<Tricount>();
    public virtual ICollection<Tricount> OtherTricounts { get; set; } = new HashSet<Tricount>();
    public virtual ICollection<Operation> Operations { get; set; } = new HashSet<Operation>();  
    public virtual ICollection<Repartition> Repartitions { get; set; } = new HashSet<Repartition>();
    public virtual ICollection<Template_Item> Template_Items { get; set; }  = new HashSet<Template_Item>();
    
    public User (string email, string hashedPassword, string fullName) {
        Email = email;
        HashedPassword = hashedPassword;
        FullName = fullName;
    }

    public User () { }

    public static User GetByUser(int UserId) {
        return Context.Users.SingleOrDefault(u => u.UserId == UserId);
    }


    //code pour calculer expense (les depenses)...

    public double TricountExpenses(Tricount tricount) {
        double myExpenses = 0.0;

        foreach (Operation operation in tricount.Operations) {
            int sumRepatitionWeight = 0;
            foreach (User participant in tricount.Participants) {
                Repartition repartition = Repartition.GetByKey(operation.OperationId, participant.UserId);
                if (repartition == null)
                    continue;
                sumRepatitionWeight += repartition.Weight;
            }

            Repartition userRepartition = Repartition.GetByKey(operation.OperationId, this.UserId);
            if (userRepartition == null)
                continue;

            double userWeight = userRepartition.Weight;
            double userExpenseRatio = userWeight / sumRepatitionWeight;
            myExpenses += operation.Amount * userExpenseRatio;
        }

        return myExpenses;
    }

    //code calcule pauyement
    public double TricountPayements(Tricount tricount) {
        double myPayment = 0.0;
        ICollection<Operation>  operationList = tricount.Operations;
        String initiator, participant;

        foreach (Operation operation in operationList) {
            initiator = operation.Initiator.FullName;
            participant = this.FullName;
            if (initiator == participant) {
                myPayment += operation.Amount;
            }
        }
        return myPayment;
    }


    // code de du calcule de la balance 
    public double? TricountBalance(Tricount tricount) {

        double? expense = this.TricountExpenses(tricount);
        double? payment = this.TricountPayements(tricount);
        double? value = null;
       
        if (expense == null && payment == null) {
            value = null;
        } else if (expense == null) {
            value = payment;
        } else if (payment == null) {
            value = -expense;
        } else {
            value = payment - expense;
        }

        return value;
    }
    //la balnce de l'utilisateur

    public double? MyBalance() {
        Console.WriteLine("MyBalance");
        double? sumBalance = null;
        foreach (Tricount tricount in MyTricounts) {
            double? balance = this.TricountBalance(tricount);
            if (balance != null) {
                sumBalance += this.TricountBalance(tricount);
            }
        }

        return sumBalance;
    }
    //Override.
    public override string ToString() {
        return $"<User: Id = {UserId}, FullName = {FullName}, Role = {Role}";
    }
    
}

