using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nursing_Homes.Models
{
    public class Payments
    {
        #region Payment Area
        public int PaymentID { get; set; }
        public int CompanyID { get; set; }

        [Required(ErrorMessage = "*.")]
        [DisplayName("Company Name:")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "*.")]
        [DisplayName("Person Name:")]
        public string PersonName { get; set; }
        public int PersonID { get; set; }

        [DisplayName("Description:")]
        public string Description { get; set; }

        [Required(ErrorMessage = "*.")]
        [DisplayName("Currency:")]
        public string Currency { get; set; }

        public int CurrencyID { get; set; }

        [Required(ErrorMessage = "*.")]
        [DisplayName("Pricing List:")]
        public string PricingList { get; set; }
        public int PricingListID { get; set; }

        [DisplayName("Order Ref. No:")]
        public string OrderRefNo { get; set; }

        [Required(ErrorMessage = "Please Select Payment Method")]
        [DisplayName("Payment Method:")]
        public string PaymentMode { get; set; }

        //Payment Details        
        [DisplayName("Product Family:")]
        public string ProductFamily { get; set; }
        public int ProductFamilyID { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Product Name:")]
        public string ProductName { get; set; }
        public int ProductID { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Unit Of Measure:")]
        public string UOM { get; set; }
        public int UOMID { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Total Beds:")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("List Price:")]
        public double ListPrice { get; set; }

        [Required(ErrorMessage = "*")]
        [DisplayName("Quoted Price:")]
        public double QuotedPrice { get; set; }

        [DisplayName("Membership Amount:")]
        public double TotalQuotedPrice { get; set; }

        [DisplayName("Upload Document:")]
        public string DownloadUploadTemplate { get; set; }

        public string Stage { get; set; }
        public string Status { get; set; }

        public string FilePath { get; set; }

        public string PaymentFor { get; set; }

        [DisplayName("Date")]
        public string CreatedDate { get; set; }

        #endregion

        /*Sage Pay Details */
        #region Sage Pay Details

        [DisplayName("First Name:")]
        public string FirstName { get; set; }

        [DisplayName("Last Name:")]
        public string LastName { get; set; }

        [DisplayName("Card Type:")]
        public string CardType { get; set; }
        public int CadrTypeId { get; set; }

        [DisplayName("Card Number:")]           //With no spaces or separators
        public string CardNumber { get; set; }

        [DisplayName("Card Holder Name:")]
        public string CardHolderName { get; set; }


        [DisplayName("Start Date:")]//Where available. Use MMYY format e.g. 0207
        public int StartDate { get; set; }

        [DisplayName("Expiry Date:")]//Use MMYY format with no / or - separators e.g. 1109
        public string ExpiryDate { get; set; }

        [DisplayName("Card Verification Value:")]//Additional 3 digits on card signature strip, 4 on Amex cards
        [DataType(DataType.Password)]
        public string CardVerificationValue { get; set; }

        [DisplayName("Address 1:")]
        public string paymAddress1 { get; set; }

        [DisplayName("Address 2:")]
        public string paymAddress2 { get; set; }

        [DisplayName("Address 3:")]
        public string paymAddress3 { get; set; }

        [DisplayName("Address 4:")]
        public string paymAddress4 { get; set; }

        [DisplayName("Address 5:")]
        public string paymAddress5 { get; set; }

        [DisplayName("City:")]
        public string paymCity { get; set; }

        [DisplayName("Post Code:")]
        public string paymPostCode { get; set; }

        [DisplayName("Country:")]
        public string paymCountry { get; set; }

        [DisplayName("State:")]
        public string paymState { get; set; }

        public int EventId { get; set; }
        public SelectList CountryList { get; set; }

        #endregion
    }


}