using System.Data.Entity;
using MVCApplication.Models; // if your entities are in this namespace

namespace MVCApplication.Models
{
    public class ApplicationDbContext : DbContext
    {
        // Calls DbContext(string nameOrConnectionString)
        public ApplicationDbContext()
            : base("DefaultConnection")
        {
        }

        public DbSet<Person> People { get; set; }
        public DbSet<State> States { get; set; }
    }

    public class ApplicationDbInitializer : CreateDatabaseIfNotExists<ApplicationDbContext>
    {
        protected override void Seed(ApplicationDbContext context)
        {
            var states = new[]
            {
                new State { Name = "Andhra Pradesh" },
                new State { Name = "Karnataka" },
                new State { Name = "Kerala" },
                new State { Name = "Tamil Nadu" },
                new State { Name = "Maharashtra" },
                new State { Name = "Delhi" },
                new State { Name = "Uttar Pradesh" }
            };

            context.States.AddRange(states);
            context.SaveChanges();

            base.Seed(context);
        }
    }
}
