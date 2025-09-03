using ManagementTestSystem.Domain.Models.DUT;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace ManagementTestSystem.Infra.Contexts
{
    public class MongoDatabaseContext : DbContext
    {
        public MongoDatabaseContext() { }

        public DbSet<DutModel> duts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // To remove the requests to the Migration History table

            Database.SetInitializer<MongoDatabaseContext>(null);
            // To remove the plural names   
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }

        //public DbSet<DutModel> DutModels {  get; set; } 

        ////public DbSet<GenericInstrument> Instruments { get; set; }
        ////public DbSet<GenericDUT> Duts { get; set; }
        ////public DbSet<Device> Devices { get; set; }
        ////public DbSet<Network> Networks { get; set; }

        //public MongoDatabaseContext(DbContextOptions options) : base(options)
        //{
        //}

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //    modelBuilder.Entity<GenericInstrument>().ToCollection("instruments");
        //    modelBuilder.Entity<GenericDUT>().ToCollection("duts");
        //    //modelBuilder.Entity<Device>().ToCollection("devices");
        //    //modelBuilder.Entity<Network>().ToCollection("networks");
        //}
    }
}
