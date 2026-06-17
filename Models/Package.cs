using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WebApplication1.Controllers
{
	public class Package
	{

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Package_ID { get; set; }
        [Required]
        [DisplayName("Package Name")]
        [MinLength(3), MaxLength(10)]
        public string Package_Name { get; set; }
    }
}