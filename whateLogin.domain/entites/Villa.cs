using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace whateLogin.domain.entites
{
    public class Villa
    {
        public int Id {  get; set; }
        [Required(ErrorMessage = "Please enter the Villa Name")]
        public  string Name { get; set; }
        public string? Description { get; set; }
      
        [Display(Name = "price per night")]
        [Range(10, 10000)]
        public double price { get; set; }
        public int sqft {  get; set; }
        [Range(1 , 10)]
        public int occupancy { get; set; }
        public string image { get; set; }

        [NotMapped]
        public IFormFile file { get; set; }
        public DateTime? createDate { get; set; }
        public DateTime? updateDate { get; set; }
    }
}
