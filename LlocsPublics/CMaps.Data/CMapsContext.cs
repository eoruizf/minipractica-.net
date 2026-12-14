using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class CMapsContext : DbContext
{
    public CMapsContext() { }

    public CMapsContext(DbContextOptions<CMapsContext> options)
        : base(options)
    {
    }

    public static string RutaSqlite => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "CMaps.db");

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (options.IsConfigured) return;

        options.UseSqlite($"Data Source={RutaSqlite}")
               .UseLazyLoadingProxies();
    }

    public DbSet<Usuari> Usuaris { get; set; }
    public DbSet<Zona> Zones { get; set; }
    public DbSet<LlocPublic> Llocs { get; set; }
    public DbSet<Ressenya> Ressenyes { get; set; }

    protected override void ConfigureConventions(
        ModelConfigurationBuilder builder)
    {
        builder.Properties<DateTime>()
               .HaveConversion<UtcConverter>();
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Zona pare i subzones
        mb.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);
        

        // Usuari i ressenyes
        mb.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.UsuariId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índexs únics
        mb.Entity<Usuari>()
            .HasIndex(u => u.NomUsuari)
            .IsUnique();

        mb.Entity<Usuari>()
            .HasIndex(u => u.Email)
            .IsUnique();

        mb.Entity<Ressenya>()
            .HasIndex(r => new { r.LlocId, r.UsuariId })
            .IsUnique();
        
        mb.Entity<Usuari>()
            .Property(u => u.Karma)
            .HasDefaultValue(0);
        
        mb.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasDefaultValue(Estat.ACTIU);

        // Enums guardats com a text
        mb.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasConversion<string>();

        // Índex geogràfic
        mb.Entity<LlocPublic>()
            .HasIndex(l => new { l.Latitud, l.Longitud });

        // Precisió del preu
        mb.Entity<LlocPublic>()
            .Property(l => l.Preu)
            .HasPrecision(4, 2);

        // Dades inicials 
         Seed.Aplicar(mb);
    }

}