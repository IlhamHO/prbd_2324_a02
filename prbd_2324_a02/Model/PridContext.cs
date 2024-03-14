using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using PRBD_Framework;
using System.Configuration;
using System.Windows.Xps.Serialization;

namespace prbd_2324_a02.Model;

public class PridContext : DbContextBase
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        base.OnConfiguring(optionsBuilder);

        /*
         * SQLite
         */

         //var connectionString = ConfigurationManager.ConnectionStrings["SqliteConnectionString"].ConnectionString;
         //optionsBuilder.UseSqlite(connectionString);

        /*
         * SQL Server
         */

        var connectionString = ConfigurationManager.ConnectionStrings["MsSqlConnectionString"].ConnectionString;
        optionsBuilder.UseSqlServer(connectionString);

        ConfigureOptions(optionsBuilder);
    }

    private static void ConfigureOptions(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseLazyLoadingProxies()
            .LogTo(Console.WriteLine, LogLevel.Information) // permet de visualiser les requêtes SQL générées par LINQ
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors() // attention : ralentit les requêtes
            ;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
        .HasMany(user => user.MyTricounts)
        .WithOne(tricount => tricount.Creator)
        .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<Tricount>()
            .HasMany(tricount => tricount.Operations)
            .WithOne(operation => operation.Tricount)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<User>()
            .HasMany(user => user.Repartitions)
            .WithOne(repartition => repartition.User)
            .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<Operation>()
            .HasMany(operation => operation.Repartitions)
            .WithOne(repartition => repartition.Operation)
            .OnDelete(DeleteBehavior.ClientCascade);
       
        modelBuilder.Entity<User>()
          .HasMany(user => user.Template_Items)
          .WithOne(item=> item.User)
          .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<Template>()
          .HasMany(template => template.Template_Items)
          .WithOne(item => item.Template)
          .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<User>()
            .HasMany(user => user.OtherTricounts)
            .WithMany(tricount => tricount.Participants).
            UsingEntity<Subscription>(
                
                right => right.HasOne(f => f.Tricount).WithMany().HasForeignKey(nameof(Tricount.TricountId))
                .OnDelete(DeleteBehavior.ClientCascade),
                 left => left.HasOne(f => f.User).WithMany().HasForeignKey(nameof(User.UserId))
                .OnDelete(DeleteBehavior.ClientCascade),
                joinEntity => {
                    joinEntity.HasKey(f => new { f.UserId, f.TricountId });
                });

        modelBuilder.Entity<Repartition>().HasKey(Repartition => new { Repartition.UserId, Repartition.OperationId });
        modelBuilder.Entity<Template_Item>().HasKey(Template_Item => new { Template_Item.UserId, Template_Item.TemplateId });


        SeedDate(modelBuilder);
        Console.WriteLine("Test pour voir");
    }


    private static void SeedDate(ModelBuilder modelBuilder) {

        int countUsers = 0;

        var boris = new User {
            UserId = ++countUsers, Email = "boverhaegen@epfc.eu",
            HashedPassword = "3D4AEC0A9B43782133B8120B2FDD8C6104ABB513FE0CDCD0D1D4D791AA42E338:C217604FDAEA7291C7BA5D1D525815E4:100000:SHA256",
            FullName = "Boris2", Role = Role.Member, Iban = null
        };
        var benoit = new User {
            UserId = ++countUsers, Email = "bepenelle@epfc.eu",
            HashedPassword = "9E58D87797C6795D294E6762B6C05116D075BC18445AD4078C25674809DB57EF:C91E0B85B7264877C0424D52494D6296:100000:SHA256",
            FullName = "Benoît", Role = Role.Member, Iban = null
        };
        var xavier = new User {
            UserId = ++countUsers, Email = "xapigeolet@epfc.eu",
            HashedPassword = "5B979AB86EC73B0996F439D0BC3947ECCFA0A41310C77533EA36CB409DBB1243:0CF43009110DE4B4AA6D4E749F622755:100000:SHA256",
            FullName = "Xavier", Role = Role.Member, Iban = null
        };
        var michel = new User {
            UserId = ++countUsers, Email = "mamichel@epfc.eu",
            HashedPassword = "955F147CE3473774E35EE58F4233AA84AE9118C6ECD4699DD788B8D588238034:5514D1DD0A97E9BA7FE4C0B5A4E89351:100000:SHA256",
            FullName = "Marc", Role = Role.Member, Iban = null
        };
        var admin = new User {
            UserId = ++countUsers, Email = "admin@epfc.eu",
            HashedPassword = "C9949A02A5DFBE50F1DA289DC162E3C97443AB09CE6F6EB1FD0C9D51B5241BBD:5533437973C5BC6459DB687CA5BDE76C:100000:SHA256",
            FullName = "Administrator", Role = Role.Administrator, Iban = null
        };
        modelBuilder.Entity<User>().HasData(boris, benoit, xavier, michel, admin);

        int countTricount = 0;
        modelBuilder.Entity<Tricount>()
            .HasData(
                new Tricount {
                    TricountId = 1,
                    TitleTricount = "Tricount 1",
                    Description = "Description Tricount 1",
                    CreateAtTricount = DateTime.Now,
                    CreatorUserId = 1
                },
                new Tricount {
                    TricountId = 2,
                    TitleTricount = "Tricount 2",
                    Description = "Admin tricount",
                    CreateAtTricount = DateTime.Now,
                    CreatorUserId = 5
                },
                new Tricount {
                    TricountId = 4,
                    TitleTricount = "Tricount 3",
                    Description = "Test avec un CreatorUserID hors zone - ça marche pas",
                    CreateAtTricount = DateTime.Now,
                    CreatorUserId = 2
                }
            ) ;
        modelBuilder.Entity<Subscription>()
            .HasData(
                new Subscription {
                    UserId = 1,
                    TricountId = 1
                }
             );
        modelBuilder.Entity<Template>()
           .HasData(
               new Template {
                   TemplateId = 1,
                   TitleTemplate ="Boris paye double",
                   TemplateTricountId= 4,
               },
                new Template {
                    TemplateId = 2,
                    TitleTemplate = "Benoit ne paye rien",
                    TemplateTricountId = 4,
                }
            );
        modelBuilder.Entity<Template_Item>()
              .HasData(
                  new Template_Item {
                      TemplateId = 1,
                      UserId = 1,
                      Weight = 2,
                  },
                  new Template_Item {
                      TemplateId = 1,
                      UserId = 2,
                      Weight = 1,
                  },
                  new Template_Item {
                      TemplateId = 1,
                      UserId = 3,
                      Weight = 1,
                  },
                  new Template_Item {
                      TemplateId = 2,
                      UserId = 1,
                      Weight = 1,
                  },
                  new Template_Item {
                      TemplateId = 2,
                      UserId = 3,
                      Weight = 1,
                  }
            );
      


    }
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Tricount> Tricounts => Set<Tricount>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Template> Templates => Set<Template>();
}