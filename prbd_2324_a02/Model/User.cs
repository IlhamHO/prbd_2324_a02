using PRBD_Framework;
using System.DirectoryServices.ActiveDirectory;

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
    
    public User (string email, string hashedPassword, string fullName, Role role) {
        Email = email;
        HashedPassword = hashedPassword;
        FullName = fullName;
        Role = role;
    }

    public User () { }



    //Override
    public override string ToString() {
        return $"<User: Id = {UserId}, FullName = {FullName}, Role = {Role}";
    }

}

