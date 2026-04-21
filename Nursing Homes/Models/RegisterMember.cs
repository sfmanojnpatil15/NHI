using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Models
{
    public class RegisterMember
    {

        public int? CompanyID { get; set; }
        public int? iDefaultAddressID { get; set; }
        public int? iDefaultPersonID { get; set; }
        public int? iDefaultEmailID { get; set; }
        public int? iDefaultPhoneID { get; set; }

        public int? iAdminID { get; set; }
        public int? iAdminEmailID { get; set; }
        public int? iAdminPhoneID { get; set; }

        public int? iRegisterProviderID { get; set; }
        public int? iRegisterProviderEmailID { get; set; }
        public int? iRegisterProviderPhoneID { get; set; }

        public int? iDirectorID { get; set; }
        public int? iDirectorEmailID { get; set; }
        public int? iDirectorPhoneID { get; set; }

        public int? iAccountID { get; set; }
        public int? iAccountAddressID { get; set; }
        public int? iAccountEmailID { get; set; }
        public int? iAccountPhoneID { get; set; }

        public int? iNursingHomeAddressID { get; set; }
        public int? iNursingHomeEmailID { get; set; }
        public int? iNursingHomePhoneID { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Is this Nursing home part of a group or organisation?")]
        public int? PartOfGroup { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Is invoicing by Group or Nursing Home")]
        public string InvoicingByGroup { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Company/Group/Organisation/Owner Registered Name:")]
        public string GroupName { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Nursing Home Name:")]
        [StringLength(60, MinimumLength = 0)]
        public string CompanyName { get; set; }

        [DisplayName("Nursing Home Brief Description:")]
        public string NursingHomeDesc { get; set; }

        //[Required(ErrorMessage = "*")]
        [StringLength(40, ErrorMessage = "Address1 cannot be longer than 40 characters.")]
        [DisplayName("Address1")]
        public string Address1 { get; set; }

        [StringLength(40, ErrorMessage = "Address2 cannot be longer than 40 characters.")]
        [DisplayName("Address2")]
        public string Address2 { get; set; }

        [StringLength(40, ErrorMessage = "Address1 cannot be longer than 40 characters.")]
        [DisplayName("Address3")]
        public string Address3 { get; set; }

        [StringLength(40, ErrorMessage = "County cannot be longer than 40 characters.")]
        [DisplayName("County")]
        public string County { get; set; }

        [StringLength(30, ErrorMessage = "Country cannot be longer than 30 characters.")]
        [DisplayName("Country")]
        public string Country { get; set; }

        //[Required(ErrorMessage = "*")]
        [StringLength(30, ErrorMessage = "First Name cannot be longer than 30 characters.")]
        [DisplayName("First Name")]
        public string Person1FirstName { get; set; }

        //[Required(ErrorMessage = "*")]
        [StringLength(30, ErrorMessage = "Last Name cannot be longer than 30 characters.")]
        [DisplayName("Last Name")]
        public string Person1LastName { get; set; }

        [StringLength(30, ErrorMessage = "Title cannot be longer than 30 characters.")]
        [DisplayName("Title")]
        public string Person1Title { get; set; }

        [DisplayName("E-mail Address")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        public string Person1EmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Mobile No cannot be longer than 15 characters.")]
        [DisplayName("Mobile No")]
        public string Person1MobileNo { get; set; }

        [DisplayName("Are there Vacancies at present?")]
        public string Vacanciespresent { get; set; }

        // [Required(ErrorMessage = "*")]
        [StringLength(40, ErrorMessage = "Address1 cannot be longer than 40 characters.")]
        [DisplayName("Address 1")]
        public string NursingHomesAddress1 { get; set; }

        [StringLength(40, ErrorMessage = "Address2 cannot be longer than 40 characters.")]
        [DisplayName("Address 2")]
        public string NursingHomesAddress2 { get; set; }

        [StringLength(40, ErrorMessage = "Address3 cannot be longer than 40 characters.")]
        [DisplayName("Address 3")]
        public string NursingHomesAddress3 { get; set; }

        [StringLength(30, ErrorMessage = "County cannot be longer than 30 characters.")]
        [DisplayName("County")]
        public string NursingHomeCounty { get; set; }

        [DisplayName("Email Address")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        public string NursingHomeEmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Main Tel No cannot be longer than 15 characters.")]
        [DisplayName("Main Tel No")]
        public string NursingHomeTelphoneNo { get; set; }

        [DisplayName("Website Address")]
        public string NursingHomeWebSiteAddress { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("I agree to accept the policies and charter of Nursing Homes Ireland, to abide by its rules and work to further its aims.  ")]
        public bool TermsAndCondition { get; set; }

        [DisplayName("HSE CHO")]
        public string HCSCHO { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Number Of Registered beds")]        
        public int NumberOfBeds { get; set; }
        //VS
       
        [DisplayName("GNVB Reg.")]
        public string GNVBReg { get; set; }
        //VS

        [DisplayName("NHI Region")]
        public string NHIRegion { get; set; }

        [StringLength(30, ErrorMessage = "First Name cannot be longer than 30 characters.")]
        [DisplayName("First Name")]
        public string RegisteredProviderFirstName { get; set; }

        [StringLength(30, ErrorMessage = "Last Name cannot be longer than 30 characters.")]
        [DisplayName("Last Name")]
        public string RegisteredProviderLastName { get; set; }

        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        public string RegisteredProviderEmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Phone cannot be longer than 15 characters.")]
        [DisplayName("Phone")]
        public string RegisteredProviderPhone { get; set; }

        //Director of Nursing/Person in Charge:

        [StringLength(30, ErrorMessage = "First Name cannot be longer than 30 characters.")]
        [DisplayName("First Name")]
        public string DirectorFirstName { get; set; }

        [StringLength(30, ErrorMessage = "Last Name cannot be longer than 30 characters.")]
        [DisplayName("Last Name")]
        public string DirectorLastName { get; set; }

        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        public string DirectorEmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Phone cannot be longer than 15 characters.")]
        [DisplayName("Phone")]
        public string DirectorPhone { get; set; }

        //Accounting/Invoicing Address:
        [StringLength(30, ErrorMessage = "First Name cannot be longer than 30 characters.")]
        [DisplayName("First Name")]
        public string AccountingFirstName { get; set; }

        [StringLength(30, ErrorMessage = "Last Name cannot be longer than 30 characters.")]
        [DisplayName("Last Name")]
        public string AccountingLastName { get; set; }

        // [Required(ErrorMessage = "*")]
        [StringLength(40, ErrorMessage = "Address1 cannot be longer than 40 characters.")]
        [DisplayName("Address1")]
        public string AccountingAddress1 { get; set; }

        [StringLength(40, ErrorMessage = "Address2 cannot be longer than 40 characters.")]
        [DisplayName("Address2")]
        public string AccountingAddress2 { get; set; }

        [StringLength(40, ErrorMessage = "Address3 cannot be longer than 40 characters.")]
        [DisplayName("Address3")]
        public string AccountingAddress3 { get; set; }

        [StringLength(30, ErrorMessage = "County cannot be longer than 30 characters.")]
        [DisplayName("County")]
        public string AccountingCounty { get; set; }

        [DisplayName("Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        public string AccountingEmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Tel. No. cannot be longer than 15 characters.")]
        [DisplayName("Tel. No.")]
        public string AccountingPhone { get; set; }

        //Website Portal Administrator for each nursing Home
        [StringLength(30, ErrorMessage = "First Name cannot be longer than 30 characters.")]
        [DisplayName("First Name")]
        public string AdminFirstName { get; set; }

        [StringLength(30, ErrorMessage = "Last Name cannot be longer than 30 characters.")]
        [DisplayName("Last Name")]
        public string AdminlastName { get; set; }

        [DisplayName("Email")]
        public string AdminEmailAddress { get; set; }

        [StringLength(15, ErrorMessage = "Phone cannot be longer than 15 characters.")]
        [DisplayName("Phone")]
        public string AdminPhone { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DisplayName("Expiry date of current registration")]
        public DateTime? ExpiryDate { get; set; }

        public enum Group
        {
            Yes = 1,
            No = 0
        }

        public enum Vacancies
        {
            Yes = 1,
            No = 0
        }

        /* GT:RK:20161229:Fields */
        /// <summary>
        /// Trading Name
        /// </summary>
        [DisplayName("Trading Name:")]
        [StringLength(50, ErrorMessage = "Trading Name cannot be longer than 50 characters.")]
        public string TradingName { get; set; }

        //Default City 
        [StringLength(30, ErrorMessage = "Town cannot be longer than 30 characters.")]
        [DisplayName("Town:")]
        public string Town { get; set; }

        //Nursing home City 
        [StringLength(30, ErrorMessage = "Town cannot be longer than 30 characters.")]
        [DisplayName("Town:")]
        public string NursingHomeTown { get; set; }

        //Accounting City 
        [StringLength(30, ErrorMessage = "Town cannot be longer than 30 characters.")]
        [DisplayName("Town:")]
        public string AccountingTown { get; set; }
    }
}