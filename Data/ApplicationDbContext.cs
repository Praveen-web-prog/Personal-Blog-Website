using Microsoft.EntityFrameworkCore;
using Personal_Blog_Api1.Models.Entity;

namespace Personal_Blog_Api1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }


        public DbSet<AddNewArticleEntity> addNewArticleEntities { get; set; }

        public DbSet<UserCredentialsEntity> userCredentialsEntities { get; set; }
    }
}
