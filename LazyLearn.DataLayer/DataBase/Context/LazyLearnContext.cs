using LazyLearn.DataLayer.DataBase.DomainClasses;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LazyLearn.DataLayer.DataBase.Context
{
    public class LazyLearnContext : DbContext
    {
        public LazyLearnContext(DbContextOptions<LazyLearnContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            #region This is for Cascade Delete Controlling

            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
          .SelectMany(t => t.GetForeignKeys())
             .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);
            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;

            #endregion

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>().HasQueryFilter(u => !u.IsDeleted);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CourseEpisode>().HasQueryFilter(u => !u.IsDeleted);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CourseGroup>().HasQueryFilter(u => !u.IsDelete);
            base.OnModelCreating(modelBuilder);
        }

        #region User

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        //public DbSet<UserDiscountCode> UserDiscountCodes { get; set; }
        #endregion
        #region Wallet
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletType> WalletTypes { get; set; }
        #endregion
        #region Course
        public DbSet<CourseGroup> CourseGroups { get; set; }
        public DbSet<CourseLevel> CourseLevels { get; set; }
        public DbSet<CourseStatus> CourseStatuses { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseEpisode> CourseEpisodes { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }
        #endregion
        #region Order

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        //public DbSet<Discount> Discounts { get; set; }

        #endregion
    }
}
