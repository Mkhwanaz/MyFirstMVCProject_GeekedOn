using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
	public class Subscriber
	{
        [Key]
        public string Subscriber_ID { get; set; }
        [Required]
        [MinLength(3), MaxLength(20)]
        public string Subscriber_Name { get; set; }
        [Required]
        [EmailAddress]
        public string Subscriber_Email { get; set; }
        [Required]
        public int MonthsSubscribed { get; set; }
        public double SubscriptionFee { get; set; }

        //Foreign key
        public Package Packages { get; set; }
        public virtual int Package_ID { get; set; }

        public string GetPackageName()
        {
          HRDbContext db = new HRDbContext();
            var package = (from d in db.Packages
                           where d.Package_ID == Package_ID
                           select d.Package_Name).Single();
            return package;
        }

        public double calculateFee()
        {
            double fee = 0;
            if (GetPackageName() == "Standard")
            {
                fee = MonthsSubscribed * 80;
            }

            else if (GetPackageName() == "Premium")
            {
                fee = MonthsSubscribed * 150;
            }
            return fee;
        }
    }
}