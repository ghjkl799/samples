using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

Console.WriteLine("Hello, World!");

var db = new MyDbContext();
db.Database.EnsureDeleted();
db.Database.EnsureCreated();


var dok = new Dokumentum("2025/1", "Z1");
var dokEntity = new DokumentumEntity { Value = dok };

db.Dokumentum_Entity.Add(dokEntity);
db.SaveChanges();

dokEntity.Value = dokEntity.Value with { TulajdonosSzerv = "Z2" };
db.SaveChanges();


dokEntity.Value = dokEntity.Value with { TulajdonosSzerv = "Z2", Megosztas = [new ("X1"), new("X2")] };
db.SaveChanges();


Console.ReadLine();


class MyDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ConsoleApp1;Integrated Security=True;MultipleActiveResultSets=True");
        options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        options.EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<DokumentumEntity>().OwnsOne(q => q.Value, 
            dokumentumNavigation => {

                dokumentumNavigation.ToTable("Dokumentum_Dokumentum");

                ////ezt lehete valami easy-automatizálni
                //dokumentumNavigation.Property(q => q.Nytsz).HasColumnName(nameof(Dokumentum.Nytsz));
                //dokumentumNavigation.Property(q => q.TulajdonosSzerv).HasColumnName(nameof(Dokumentum.TulajdonosSzerv));

                dokumentumNavigation.OwnsMany(dokumentum => dokumentum.Megosztas, megosztasNavigationBuilder => {
                    megosztasNavigationBuilder.ToTable("Dokumentum_Megosztasok");
                    megosztasNavigationBuilder.WithOwner().HasForeignKey("DokumentumId");
                    megosztasNavigationBuilder.Property<int>("Id");
                    megosztasNavigationBuilder.HasKey("Id");
                });
            }
        );

        //model.Entity<DokumentumEntity>()
        //    .HasMany(q => q.Histories)
        //    .WithOne()
        //    .IsRequired();

        //model.Entity<DokumentumHistory>()
        //    .OwnsOne(q => q.Value, dokumentumNavigation =>
        //    {
        //        dokumentumNavigation.ToJson();
        //        dokumentumNavigation.OwnsMany(dokumentum =>  dokumentum.Megosztas);
        //    });

        //model.Entity<DokumentumHistory>()
        //    .Property(q => q.Value)
        //    .HasConversion(
        //        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null!),
        //        v => JsonSerializer.Deserialize<Dokumentum>(v, (JsonSerializerOptions)null!)!
        //    );

    }

    public DbSet<DokumentumEntity> Dokumentum_Entity { get; set; } = null!;

    //public DbSet<DokumentumHistory> DokumentumHistory { get; set; } = null!;
}

class Entity<T> where T : class
{
    public int Id { get; set; }
    public required T Value { get; set {
        //if (field != null)
        //{
        //    Histories.Add(new History<T>
        //    {
        //        Value = Value,
        //        EntityCreatedAt = CreatedAt,
        //        EntityCreatedBy = CreatedBy,
        //    });
        //}
        field = value;
    } }
    public string CreatedBy { get; set; } = "entity interceptor currentuser";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    //public ICollection<History<T>> Histories { get; set; } = [];
}

//class History<T>
//{
//    public int Id { get; set; }
//    public required T Value { get; set; }
//    public string EntityCreatedBy { get; set; } = string.Empty;
//    public DateTime EntityCreatedAt { get; set; }
//    public string HistoryCreatedBy { get; set; } = "history interceptor currentuser";
//    public DateTime HistoryCreatedAt { get; set; } = DateTime.Now;
//}

class DokumentumEntity : Entity<Dokumentum>;
//class DokumentumHistory : History<Dokumentum>;

record Dokumentum(string Nytsz, string TulajdonosSzerv)
{
    public ICollection<Megosztas> Megosztas { get; set; } = [];
}

record Megosztas(string Szerv, bool CsakVezeto = false, bool AlarendeltekIs = true);