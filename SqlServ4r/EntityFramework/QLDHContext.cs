using Domain.Patients;
using Domain.QLDH_Entities;
using Microsoft.EntityFrameworkCore;

namespace SqlServ4r.EntityFramework
{
    public class QLDHContext : DbContext
    {
        public QLDHContext(DbContextOptions<QLDHContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            builder.Entity<XML_BNN>().HasNoKey();
            builder.Entity<XML_DBCLS>().HasNoKey();
            builder.Entity<XML_DVCLS>().HasNoKey();
            builder.Entity<XML_DVKTVTYT>().HasNoKey();
            builder.Entity<XML_KQ_KSK>().HasNoKey();
            builder.Entity<XML_KSK>().HasNoKey();
            builder.Entity<XML_THUOC>().HasNoKey();
            builder.Entity<XML_RESULT_EXAMINATION>().HasNoKey();
            builder.Entity<XML_COUNT_RESULT_EXAMINATION>().HasNoKey();
            builder.Entity<XML_TONGHOP>().HasNoKey();
        }


        public DbSet<XML_BNN> XML_BNN { get; set; }
        public DbSet<XML_CHECKIN> XML_CHECKIN { get; set; }
        public DbSet<XML_DBCLS> XML_DBCLS { get; set; }
        public DbSet<XML_DVCLS> XML_DVCLS { get; set; }
        public DbSet<XML_DVKTVTYT> XML_DVKTVTYT { get; set; }
        public DbSet<XML_KQ_KSK> XML_KQ_KSK { get; set; }
        public DbSet<XML_KSK> XML_KSK { get; set; }
        public DbSet<XML_THUOC> XML_THUOC { get; set; }
        public DbSet<XML_TONGHOP> XML_TONGHOP { get; set; }




        public DbSet<XML_RESULT_EXAMINATION> XML_RESULT_EXAMINATION { get; set; }
        public DbSet<XML_COUNT_RESULT_EXAMINATION> XML_COUNT_RESULT_EXAMINATION { get; set; }
    }
}