using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Models
{
    public class AccessRights
    {
        public int CompanyId { get; set; }

        [Display(Name = "Accounting/Invoicing")]
        public bool Role_AccountingInvoicing { get; set; }

        [Display(Name = "Director of Nursing")]
        public bool Role_DirectorOfNursing { get; set; }

        [Display(Name = "Portal Administrator")]
        public bool Role_PortalaAministrator { get; set; }

        [Display(Name = "Owner")]
        public bool Role_Owner { get; set; }

        [Display(Name = "Registered Provider")]
        public bool Role_RegisteredProvider { get; set; }

    }
}