using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Models
{
    public class Login
    {
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [Required(ErrorMessage = "Enter Password")]
        public string password { get; set; }

        [Required(ErrorMessage = "Enter User Name")]
        [DataType(DataType.Password)]        
        public string username { get; set; }
        public int personId { get; set; }

        public string firstname { get; set; }
    }
}