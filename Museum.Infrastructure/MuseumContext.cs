using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Models;

namespace Museum.Infrastructure;

public class MuseumContext : IdentityDbContext<User>
{
    public DbSet<HallModel> Halls => Set<HallModel>();
    public DbSet<ExhibitModel> Exhibits => Set<ExhibitModel>();
    public DbSet<PaintingModel> Paintings => Set<PaintingModel>();
    public DbSet<SculptureModel> Sculptures => Set<SculptureModel>();
    public DbSet<InventoryCardModel> InventoryCards => Set<InventoryCardModel>();

    public MuseumContext() { }

    public MuseumContext(DbContextOptions<MuseumContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite("Data Source=museum.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<HallModel>(hall =>
        {
            hall.ToTable("Halls");
            hall.HasKey(h => h.Id);
            hall.Property(h => h.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<ExhibitModel>(exhibit =>
        {
            exhibit.UseTptMappingStrategy();
            exhibit.ToTable("Exhibits");
            exhibit.HasKey(e => e.Id);
            exhibit.Property(e => e.Title).HasMaxLength(200).IsRequired();

            // один-до-багатьох
            exhibit.HasOne(e => e.Hall)
                .WithMany(h => h.Exhibits)
                .HasForeignKey(e => e.HallId)
                .OnDelete(DeleteBehavior.Restrict);

            // один-до-одного
            exhibit.HasOne(e => e.InventoryCard)
                .WithOne(c => c.Exhibit)
                .HasForeignKey<InventoryCardModel>(c => c.ExhibitId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PaintingModel>().ToTable("Paintings");
        modelBuilder.Entity<SculptureModel>().ToTable("Sculptures");

        modelBuilder.Entity<InventoryCardModel>(card =>
        {
            card.ToTable("InventoryCards");
            card.HasKey(c => c.Id);
            card.Property(c => c.Number).HasMaxLength(50).IsRequired();
        });
    }
}
