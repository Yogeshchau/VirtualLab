using Microsoft.EntityFrameworkCore;
using VirtualLab._3__Domain.ViewModel;

namespace VirtualLab._5__Infrastructure.Context
{
    public class ApplicationDbContext: DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<LabModel> LabTable { get; set; }
        public DbSet<StepModel> Steps { get; set; }

        public DbSet<AttemptModel> Attempt { get; set; }
        public DbSet<ProgressModel> Progress{ get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LabModel>()
                .Property(x => x.id)
                .ValueGeneratedNever();   // backend auto generate nahi kareगा

            modelBuilder.Entity<StepModel>()
                .Property(x => x.Id)
                .ValueGeneratedNever();

            modelBuilder.Entity<AttemptModel>()
               .Property(a => a.id)
               .ValueGeneratedNever();  // frontend se aane wala step id use hoga

            base.OnModelCreating(modelBuilder);
        }

       


    }
}
