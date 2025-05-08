
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Server.Models
{
    public class DBContext : DbContext
    {

        public DBContext() 
        {

        }

        public DBContext( DbContextOptions<DBContext> options)
        : base(options)
        {
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    //base.OnModelCreating(modelBuilder);
        //}

        public virtual DbSet<Donor> Donors { get; set; }
        public virtual DbSet<Gift> Gifts { get; set; }

        public virtual DbSet<Manager> Managers { get; set; }
        public virtual DbSet<Purchas> Purchases { get; set; }
        public virtual DbSet<ShoppingCart> ShoppingCart { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<FullGift> FullGift { get; set; }
    //     protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{

    //    OnModelCreatingPartial(modelBuilder);
    //}

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
        

    }
}
