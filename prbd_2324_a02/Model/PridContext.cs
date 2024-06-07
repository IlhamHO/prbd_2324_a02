using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PRBD_Framework;
using System.Configuration;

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

        //-> auto-increment
        modelBuilder.Entity<Tricount>()
            .Property(tricount => tricount.TricountId)
            .ValueGeneratedOnAdd();
        //<-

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
          .WithOne(item => item.User)
          .OnDelete(DeleteBehavior.ClientCascade);

        modelBuilder.Entity<Template>()
          .HasMany(template => template.Template_Items)
          .WithOne(item => item.Template)
          .OnDelete(DeleteBehavior.ClientCascade);
        // ***
        modelBuilder.Entity<Template>()
        .HasOne(template => template.TemplateTricount)
        .WithMany(tricount => tricount.Templates)
        .HasForeignKey(template => template.TemplateTricountId)
        .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Template_Item>()
        .HasOne(template_item => template_item.Template)
        .WithMany(template => template.Template_Items)
        .HasForeignKey(template_item => template_item.TemplateId)
        .OnDelete(DeleteBehavior.Cascade);

        // ***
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
                }
            );

        modelBuilder.Entity<Repartition>().HasKey(Repartition => new { Repartition.UserId, Repartition.OperationId });
        modelBuilder.Entity<Template_Item>().HasKey(Template_Item => new { Template_Item.UserId, Template_Item.TemplateId });


        SeedDate(modelBuilder);
    }


    private static void SeedDate(ModelBuilder modelBuilder) {

        var boris = new User {
            UserId = 1, Email = "boverhaegen@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Boris", Role = Role.Member, Iban = null
        };
        var benoit = new User {
            UserId = 2, Email = "bepenelle@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Benoît", Role = Role.Member, Iban = null
        };
        var xavier = new User {
            UserId = 3, Email = "xapigeolet@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Xavier", Role = Role.Member, Iban = null
        };
        var michel = new User {
            UserId = 4, Email = "mamichel@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Marc", Role = Role.Member, Iban = null
        };
        var admin = new User {
            UserId = 5, Email = "admin@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Administrator", Role = Role.Administrator, Iban = null
        };
        var bruno = new User {
            UserId = 6, Email = "brgrimonpont@epfc.eu",
            HashedPassword = SecretHasher.Hash("Password1,"),
            FullName = "Bruno", Role = Role.Member, Iban = null
        };
        modelBuilder.Entity<User>().HasData(boris, benoit, xavier, michel, admin, bruno );
        
        modelBuilder.Entity<Tricount>()
            .HasData(
                new Tricount {
                    TricountId = 1,
                    TitleTricount = "Gers 2023",
                    Description = "",
                    CreateAtTricount = DateTime.Parse("2023-10-10 18:42:24"),
                    CreatorUserId = 1,
                },
                new Tricount {
                    TricountId = 2,
                    TitleTricount = "Resto badminton",
                    Description = "",
                    CreateAtTricount = DateTime.Parse("2023-10-10 19:25:10"),
                    CreatorUserId = 1,
                },
                new Tricount {
                    TricountId = 4,
                    TitleTricount = "Vacances",
                    Description = "A la mer du nord",
                    CreateAtTricount = DateTime.Parse("2023-10-10 19:31:09"),
                    CreatorUserId = 1,
                },
                new Tricount {
                    TricountId = 5,
                    TitleTricount = "Grosse virée",
                    Description = "A Torremolinos",
                    CreateAtTricount = DateTime.Parse("2023-08-15 10:00:00"),
                    CreatorUserId = 2,
                },
                new Tricount {
                    TricountId = 6,
                    TitleTricount = "Torhout Werchter",
                    Description = "Memorabile",
                    CreateAtTricount = DateTime.Parse("2023-06-02 18:30:12"),
                    CreatorUserId = 3,
                }


            );
        
        modelBuilder.Entity<Subscription>()
            .HasData(
                new Subscription {
                    UserId = 1,
                    TricountId = 1,
                },
                new Subscription {
                    UserId = 1,
                    TricountId = 2,
                },
                new Subscription {
                    UserId = 1,
                    TricountId = 4,
                },
                new Subscription {
                    UserId = 1,
                    TricountId = 6,
                },
                new Subscription {
                    UserId = 2,
                    TricountId = 2,
                },
                new Subscription {
                    UserId = 2,
                    TricountId = 4,
                },
                new Subscription {
                    UserId = 2,
                    TricountId = 5,
                },
                new Subscription {
                    UserId = 2,
                    TricountId = 6,
                },
                new Subscription {
                    UserId = 3,
                    TricountId = 4,
                },
                new Subscription {
                    UserId = 3,
                    TricountId = 5,
                },
                new Subscription {
                    UserId = 3,
                    TricountId = 6,
                },
                new Subscription {
                    UserId = 4,
                    TricountId = 4,
                },
                new Subscription {
                    UserId = 4,
                    TricountId = 5,
                },
                new Subscription {
                    UserId = 4,
                    TricountId = 6,
                }
             );

        modelBuilder.Entity<Operation>()
            .HasData(
                new Operation {
                    OperationId = 1,
                    TitleOperation = "Colruyt",
                    TricountId = 4,
                    Amount = 100,
                    OperationDate = DateTime.Parse("2023-10-13"),
                    InitiatorId = 2,
                },
                new Operation {
                    OperationId = 2,
                    TitleOperation = "Plein essence",
                    TricountId = 4,
                    Amount = 75,
                    OperationDate = DateTime.Parse("2023-10-13"),
                    InitiatorId = 1,
                },
                new Operation {
                    OperationId = 3,
                    TitleOperation = "Grosses courses LIDL",
                    TricountId = 4,
                    Amount = 212.45,
                    OperationDate = DateTime.Parse("2023-10-13"),
                    InitiatorId = 3,
                },
                new Operation {
                    OperationId = 4,
                    TitleOperation = "Apéros",
                    TricountId = 4,
                    Amount = 31.89745622,
                    OperationDate = DateTime.Parse("2023-10-13"),
                    InitiatorId = 1,
                },
                new Operation {
                    OperationId = 5,
                    TitleOperation = "Boucherie",
                    TricountId = 4,
                    Amount = 25.5,
                    OperationDate = DateTime.Parse("2023-10-26"),
                    InitiatorId = 2,
                },
                new Operation {
                    OperationId = 6,
                    TitleOperation = "Loterie",
                    TricountId = 4,
                    Amount = 34,
                    OperationDate = DateTime.Parse("2023-10-26"),
                    InitiatorId = 1,
                },
                new Operation {
                    OperationId = 7,
                    TitleOperation = "Sangria",
                    TricountId = 5,
                    Amount = 42,
                    OperationDate = DateTime.Parse("2023-08-16"),
                    InitiatorId = 2,
                },
                new Operation {
                    OperationId = 8,
                    TitleOperation = "Jet Ski",
                    TricountId = 5,
                    Amount = 250,
                    OperationDate = DateTime.Parse("2023-08-17"),
                    InitiatorId = 3,
                },
                new Operation {
                    OperationId = 9,
                    TitleOperation = "PV parking",
                    TricountId = 5,
                    Amount = 15.5,
                    OperationDate = DateTime.Parse("2023-08-16"),
                    InitiatorId = 3,
                },
                new Operation {
                    OperationId = 10,
                    TitleOperation = "Tickets",
                    TricountId = 6,
                    Amount = 220,
                    OperationDate = DateTime.Parse("2023-06-08"),
                    InitiatorId = 1,
                },
                new Operation {
                    OperationId = 11,
                    TitleOperation = "Décathlon",
                    TricountId = 6,
                    Amount = 199.99,
                    OperationDate = DateTime.Parse("2023-07-01"),
                    InitiatorId = 2,
                }
            );

        modelBuilder.Entity<Repartition>()
            .HasData(
                new Repartition {
                    OperationId = 1,
                    UserId = 1,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 1,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 2,
                    UserId = 1,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 2,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 3,
                    UserId = 1,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 3,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 3,
                    UserId = 3,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 4,
                    UserId = 1,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 4,
                    UserId = 2,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 4,
                    UserId = 3,
                    Weight = 3,
                },
                new Repartition {
                    OperationId = 5,
                    UserId = 1,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 5,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 5,
                    UserId = 3,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 6,
                    UserId = 1,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 6,
                    UserId = 3,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 7,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 7,
                    UserId = 3,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 7,
                    UserId = 4,
                    Weight = 3,
                },
                new Repartition {
                    OperationId = 8,
                    UserId = 3,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 8,
                    UserId = 4,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 9,
                    UserId = 2,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 9,
                    UserId = 4,
                    Weight = 5,
                },
                new Repartition {
                    OperationId = 10,
                    UserId = 1,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 10,
                    UserId = 3,
                    Weight = 1,
                },
                new Repartition {
                    OperationId = 11,
                    UserId = 2,
                    Weight = 2,
                },
                new Repartition {
                    OperationId = 11,
                    UserId = 4,
                    Weight = 2,
                }
            );

        modelBuilder.Entity<Template>()
           .HasData(
               new Template {
                   TemplateId = 1,
                   TitleTemplate = "Boris paye double",
                   TemplateTricountId = 4,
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

    public DbSet<Repartition> Repartitions => Set<Repartition>();

    public DbSet<Template_Item> Template_Items => Set<Template_Item>();
}