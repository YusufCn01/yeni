using Microsoft.EntityFrameworkCore;

// ENTITIES
using OtoERP.Entities.Stok;
using OtoERP.Entities.Cari;
using OtoERP.Entities.Finans;
using OtoERP.Entities.Common;
using OtoERP.Entities.Security;
using OtoERP.Entities.Licensing;

// CONFIGURATIONS
using OtoERP.Entities.Configurations.Stok;

namespace OtoERP.Entities.DbContext
{
    public class OtoERPContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public OtoERPContext(DbContextOptions<OtoERPContext> options)
            : base(options)
        {
        }

        // ===========================
        // STOK
        // ===========================
        public DbSet<StokKarti> StokKartlari => Set<StokKarti>();
        public DbSet<StokBarkod> StokBarkodlari => Set<StokBarkod>();
        public DbSet<StokGrup> StokGruplari => Set<StokGrup>();
        public DbSet<Marka> Markalar => Set<Marka>();
        public DbSet<Kategori> Kategoriler => Set<Kategori>();
        public DbSet<StokHareket> StokHareketleri => Set<StokHareket>();

        // ===========================
        // CARİ
        // ===========================
        public DbSet<CariKart> CariKartlar => Set<CariKart>();
        public DbSet<CariGrup> CariGruplari => Set<CariGrup>();
        public DbSet<CariHareket> CariHareketleri => Set<CariHareket>();

        // ===========================
        // FİNANS
        // ===========================
        public DbSet<Kasa> Kasalar => Set<Kasa>();
        public DbSet<KasaHareket> KasaHareketleri => Set<KasaHareket>();
        public DbSet<BankaHesap> BankaHesaplari => Set<BankaHesap>();
        public DbSet<BankaHareket> BankaHareketleri => Set<BankaHareket>();
        public DbSet<Depo> Depolar => Set<Depo>();

        // ===========================
        // COMMON
        // ===========================
        public DbSet<Birim> Birimler => Set<Birim>();
        public DbSet<ParaBirimi> ParaBirimleri => Set<ParaBirimi>();
        public DbSet<NumaraSerisi> NumaraSerileri => Set<NumaraSerisi>();
        public DbSet<BelgeTuruAyari> BelgeTuruAyarlari => Set<BelgeTuruAyari>();

        // ===========================
        // SECURITY
        // ===========================
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

        // ===========================
        // LICENSING
        // ===========================
        public DbSet<License> Licenses => Set<License>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================
            // TABLO ADLARI
            // =====================
            modelBuilder.Entity<StokKarti>().ToTable("StokKartlari");
            modelBuilder.Entity<StokBarkod>().ToTable("StokBarkodlari");
            modelBuilder.Entity<StokGrup>().ToTable("StokGruplari");
            modelBuilder.Entity<Marka>().ToTable("Markalar");
            modelBuilder.Entity<Kategori>().ToTable("Kategoriler");
            modelBuilder.Entity<StokHareket>().ToTable("StokHareketleri");

            modelBuilder.Entity<CariKart>().ToTable("CariKartlar");
            modelBuilder.Entity<CariGrup>().ToTable("CariGruplari");
            modelBuilder.Entity<CariHareket>().ToTable("CariHareketleri");

            modelBuilder.Entity<Kasa>().ToTable("Kasalar");
            modelBuilder.Entity<KasaHareket>().ToTable("KasaHareketleri");
            modelBuilder.Entity<BankaHesap>().ToTable("BankaHesaplari");
            modelBuilder.Entity<BankaHareket>().ToTable("BankaHareketleri");
            modelBuilder.Entity<Depo>().ToTable("Depolar");

            modelBuilder.Entity<Birim>().ToTable("Birimler");
            modelBuilder.Entity<ParaBirimi>().ToTable("ParaBirimleri");
            modelBuilder.Entity<NumaraSerisi>().ToTable("NumaraSerileri");
            modelBuilder.Entity<BelgeTuruAyari>().ToTable("BelgeTuruAyarlari");

            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<Permission>().ToTable("Permissions");
            modelBuilder.Entity<RolePermission>().ToTable("RolePermissions");

            modelBuilder.Entity<License>().ToTable("Licenses");

            // ===========================
            // CONFIGURATIONS LOAD
            // ===========================
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StokKartiConfig).Assembly);

            // ===========================
            // ROLEPERMISSION KOMPOZİT KEY
            // ===========================
            modelBuilder.Entity<RolePermission>()
                .HasKey(rp => new { rp.RolesRoleID, rp.PermissionsPermissionID });
        }
    }
}
