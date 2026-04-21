using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.EnterpriseServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace Nursing_Homes.Models
{
    public class People
    {
        public int? iEmailID { get; set; }
        public int? iPhoneID { get; set; }

        public int PersonID { get; set; }
        public int CompanyID { get; set; }
        public string PersonName { get; set; }

        [Required(ErrorMessage = "Please Enter First Name.")]
        [DisplayName("First Name :")]
        public string PersonFirstName { get; set; }

        [Required(ErrorMessage = "Please Enter Last Name.")]
        [DisplayName("Last Name :")]
        public string PersonLasttName { get; set; }

        [DisplayName("Title :")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please Select Role.")]
        [DisplayName("Role :")]
        public string Role { get; set; }

        //1.Regulation
        [DisplayName("Regulation:")] //[DisplayName("Regulation/HIQA:")]
        public bool Regulation { get; set; }
        //2-HIQA

        [DisplayName("HIQA:")] //[DisplayName("Recruitment:")]
        public bool Recruitment { get; set; }
        //3-Care Practice/Clinical

        [DisplayName("Care Practice/Clinical:")] //[DisplayName("Clinical:")]
        public bool Clinical { get; set; }
        
        //4-Commercial/Financial (inc NTPF)
        [DisplayName("Commercial/Financial (inc NTPF):")] //[DisplayName("Financial:")]
        public bool Financial { get; set; }
        //5-Accounts
        [DisplayName("Accounts:")]
        public bool Accounts { get; set; }
        //6-Recruitment/HR
        [DisplayName("Recruitment/HR:")] //[DisplayName("HR:")]
        public bool hr { get; set; }
        //7-Garda Vetting
        [DisplayName("Garda Vetting:")]
        public bool Gardavetting { get; set; }
        //8-Public Affairs/Representation/PR/Media
        [DisplayName("Public Affairs/Representation/PR/Media:")]  //[DisplayName("Representation:")]
        public bool Representation { get; set; }
        //9-Events
        [DisplayName("Events:")] //[DisplayName("NHI Events:")]
        public bool NHIevents { get; set; }
        //new field
        [DisplayName("Training:")] //[DisplayName("NHI Training:")]
        public bool NHITraining { get; set; }
        //10-Training & Education
        [DisplayName("Training & Education:")] //[DisplayName("Training:")]
        public bool Training { get; set; }
        //11-Marketing
        [DisplayName("Marketing:")]
        public bool Marketing { get; set; }
        //12-NHI Governance (AGM, Regions etc.)
        [DisplayName("NHI Governance (AGM, Regions etc.):")]//[DisplayName("NHI Meetings:")]
        public bool NHImeetings { get; set; }

        [DisplayName("Activity Coordinator:")]//[DisplayName("NHI Meetings:")]
        public bool NHIActCordinator { get; set; }


        /* S:Not in Used */
        [DisplayName("Funding/NTPF:")]
        public bool Funding { get; set; }

        [DisplayName("Business:")]
        public bool Business { get; set; }

        [DisplayName("Procurement:")]
        public bool Procurement { get; set; }
        /* E:Not in Used */

        [Required(ErrorMessage = "Please Enter Phone No.")]
        [DisplayName("Phone :")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please Enter Email Address")]
        [DisplayName("Email :")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]// added by gaurav, 26-11-2020
        //[RegularExpression(@"[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,4}", ErrorMessage = "Please Enter Correct Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please Enter Valid User Name")]
        [DisplayName("Portal User Name:")]
        public string UserName { get; set; }

        [DisplayName("Does this person require portal access?")]
        public bool IsEnabled { get; set; }

        public string UserStatus { get; set; }

        [Required(ErrorMessage = "Please Select Status")]
        [DisplayName("Does this person still work in your organisation?")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Please Enter Old Password")]
        [DisplayName("Old Password:")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Please Enter New Password")]
        [DisplayName("New Password:")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please Enter Confirm Password")]
        [DisplayName("Confirm Password:")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        public List<People> Peoples { get; set; }
        public IEnumerable<People> Peopless { get; set; }

        public string _hdnEmailAddressId { get; set; }

        public int PersonRowsCount { get; set; }

        //RK:04 Dec,2017:Security Policy.
        #region Add menu Fields over here.
        [DisplayName("Group Details:")]
        public bool _Menu_GroupDetails { get; set; }

        [DisplayName("My Nursing Homes:")]
        public bool _Menu_MyNursingHome { get; set; }

        [DisplayName("My People Admin:")]
        public bool _Menu_MyPeopleAdmin { get; set; }

        [DisplayName("My Vetting:")]
        public bool _Menu_MyVetting { get; set; }

        [DisplayName("My Vetting Status:")]
        public string _Menu_MyVetting_Status { get; set; }

        [DisplayName("My Payments:")]
        public bool _Menu_MyPayments { get; set; }

        [DisplayName("My Events:")]
        public bool _Menu_Events { get; set; }

        [DisplayName("My Recruitment:")]
        public bool _Menu_Recruitment { get; set; }

        [DisplayName("My Queries:")]
        public bool _Menu_MyQueries { get; set; }

        [DisplayName("My Training:")]
        public bool _Menu_MyTraining { get; set; }

        [DisplayName("Can Download Vetting Disclosure?")]
        public bool _Menu_CanDownloadVettingDisclosure { get; set; }

        [DisplayName("Can Download Vetting Disclosure Status?")]
        public string _Menu_CanDownloadVettingDisclosureStatus { get; set; }

        #endregion

        public String pers_db_hidefromportal { get; set; }

        public enum StatusType
        {
            Y = 1,
            N = 2
        }

    }
}