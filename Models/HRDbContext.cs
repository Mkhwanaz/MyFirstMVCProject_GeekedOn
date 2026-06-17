using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using WebApplication1.Controllers;

namespace WebApplication1.Models
{
    public class HRDbContext : DbContext
    {
        public HRDbContext() : base("HRDbfgds")
        {

        }

        public virtual DbSet<Subscriber> Subscribers { get; set; }
        public virtual DbSet<Package> Packages { get; set; }
    }
}