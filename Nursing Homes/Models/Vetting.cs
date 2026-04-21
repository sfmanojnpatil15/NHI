using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Models
{
    public class Vetting
    {
        public int GardaVettingID { get; set; }
        public int CompanyID { get; set; }

        [DisplayName("Nursing Home Name:")]
        public string CompanyName { get; set; }
       // [DisplayName("Nursing Home Name:")]
        public string vettingInvitationIssue { get; set; }
        public int PersonID { get; set; }

        [DisplayName("First Name:")]
        public string PersonName { get; set; }

        [Required(ErrorMessage = "Please Select Application Type.")]
        [DisplayName("Application Type:")]
        public string ApplicationType { get; set; }

        [StringLength(20, ErrorMessage = "Forename cannot be longer than 20 characters.")]
        [Required(ErrorMessage = "Please Enter Forename.")]
        [DisplayName("Forename(s):")]
        public string ForeName { get; set; }

        [StringLength(50, MinimumLength = 0, ErrorMessage = "Middle name cannot be longer than 50 characters.")]
        [DisplayName("Middle Name(s):")]
        [DefaultValue("")]
        public string MiddleName { get; set; }

        [StringLength(25, MinimumLength = 0, ErrorMessage = "Surname name cannot be longer than 25 characters.")]
        [Required(ErrorMessage = "Please Enter Surname Name.")]
        [DisplayName("Surname:")]
        public string Surname { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Date of Birth:")]
        [Required(ErrorMessage = "Please Enter Valid Date Of Birth.")]
        //return type change from DateTime to String to dispaly date in dd/MM/yyyy format bay Gaurav Gurav, 05-09-2020
        public String DateOfBirth { get  ; set ; }

        [Required(ErrorMessage = "Please Enter Your Email Address")]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email address")]
        [EmailAddress]// added by gaurav, 26-11-2020
        //[RegularExpression(@"[a-zA-Z0-9_\\.-]+@([a-zA-Z0-9-]+\\.)+[a-zA-Z]{2,4}", ErrorMessage = "Please Enter Correct Email")]
        [DisplayName("Email:")]
        public string Contact1Email { get; set; }
       

        [Required(ErrorMessage = "Please Enter Confirm Email Address")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        [Display(Name = "Confirm address")]
        [DisplayName("Confirm Email:")]
        [CustomeValidatorforContact1Email()]//Added by gaurav, 26-11-2020
        public string Contact1ConfirmEmail { get ; set ; }

        [Required(ErrorMessage = "Please Enter Contact No.")]
        [DisplayName("Contact Number:")]
        public string Contact1No { get; set; }

        [Required(ErrorMessage = "Please Enter Email Address.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        [DisplayName("Parent/Guardian Email:")]
        public string Contact2Email { get; set; }

    
        [Required(ErrorMessage = "Please Enter Confirm Email Address.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        [DisplayName("Confirm Email:")]
        [CustomeValidatorforContact2Email()]//Added by gaurav, 26-11-2020
        public string Contact2ConfirmEmail { get; set; }

        [Required(ErrorMessage = "Please Enter Parent/Guardian Contact Number.")]
        [DisplayName("Parent/Guardian Contact Number:")]
        public string Contact2No { get; set; }

        [Required(ErrorMessage = "Please Select Job Title.")]
        [DisplayName("Job Title")]
        public string JobTitle { get; set; }

        [DisplayName("Current Address")]
        public string CurrentAddress { get; set; }

        [DisplayName("Of No Fixed Abode:")]
        public bool OfNoFixedAbode { get; set; }
        
        [Required(ErrorMessage = "Please Enter Address Line 1.")]
        [RegularExpression(@"^(?=.{3,}$).*", ErrorMessage = "String length must be greater than or equal 3 characters.")]
        [DisplayName("Line 1:")]
        public string Line1 { get; set; }
        
        [Required(ErrorMessage = "Please Enter Address Line 2.")]
        [RegularExpression(@"^(?=.{3,}$).*", ErrorMessage = "String length must be greater than or equal 3 characters.")]
        [DisplayName("Line 2:")]
        public string Line2 { get; set; }
       
        [DisplayName("Line 3:")]
        public string Line3 { get; set; }
        
        [DisplayName("Line 4:")]
        public string Line4 { get; set; }
       
        [DisplayName("Line 5:")]
        public string Line5 { get; set; }

        //[Required(ErrorMessage = "Please Enter Postcode.")]
        [StringLength(15, MinimumLength = 0, ErrorMessage = "Post Code cannot contain more than 15 characters")]
        [DisplayName("EirCode\\Postcode:")]
        public string PostCode { get; set; }

        [DisplayName("NVB Ref No.:")]
        public string RefNo { get; set; }

        [DisplayName("Affiliate Organisation:")]
        public string AffiliateOrganisation { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please tick the box. ")]
        [DisplayName("Identity of the Vetting Subject has been validated in line with the Accepted Documentation Table")]
        //[DisplayName("The vetting subject has provided documentation to validate identity as required and has consented to the making of this application in accordance with Section 13(4)(e) National Vetting Bureau (Children & Vulnerable Persons) Act 2012 to 2016.:")]
        public bool DeclarationofConsent1 { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please tick the box. ")]
        [DisplayName("Consent to the making of this application in accordance with Section 13(4)(e) & Section 13(6) National Vetting Bureau (Children & Vulnerable Persons) Act 2012 to 2016 has been obtained. Including NVB 3 Parent/Guardian Consent where required.:")]
        public bool DeclarationofConsent2 { get; set; }

        //[Remote("Create", HttpMethod = "Post", ErrorMessage = "Please Select Valid Date.")]
        [DisplayFormat(DataFormatString = "{dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [DisplayName("Date of Consent:")]
        [Required(ErrorMessage = "Please Select Valid Date.")]
        //return type change from DateTime to String to dispaly date in dd/MM/yyyy format bay Gaurav Gurav, 05-09-2020
       // public DateTime DateofConsent { get; set; }
        public string DateofConsent { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Please tick the box. ")]
        [DisplayName("I accept the Terms & Conditions of this application.")]
        //[DisplayName("The affiliate organisation undertakes that that its has obtained all necessary information, carried out all necessary checks,  will keep all required records on file and is complying with its vetting agreement with NHI.:")]
        public bool DateofConsentDesc { get; set; }

        [DisplayName("Nursing Homes")]
        public string NursingHomeId { get; set; }

        public string Status { get; set; }
        public double AmountPaid { get; set; }
        public string MemberStatus { get; set; }
        public string DownloadVettingDisclosure { get; set; }
        public string MakePayment { get; set; }

        public string gardPaymentDetails { get; set; }

        //Generate NHI Ref No.
        [DisplayName("Your Reference:")]
        public string NHIRef { get; set; }

        public int IsPostBack { get; set; }

        public bool BulkPayment { get; set; }

        //Its used for garda vetting Bulk Payment
        public string hdnVettingIds { get; set; }

        
        public string CreatedDate { get; set; }

        public DateTime dtCreatedDate { get; set; }

        public string OpnedDate { get; set; }
    }
}