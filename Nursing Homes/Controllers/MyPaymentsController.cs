using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using Nursing_Homes.CRMWebService;
using Nursing_Homes.Repository;
using System.Data;
using System.Configuration;
using System.Net;
using System.Web.Hosting;
using System.IO;

namespace Nursing_Homes.Controllers
{
    [SessionExpireFilter]
    public class MyPaymentsController : Controller
    {
        //
        // GET: /MyPayments/

        public ActionResult Index()
        {

            return View();
        }

        //
        // GET: /MyPayments/Details/5

        public ActionResult Details(int companyid)
        {
            //MvcApplication.LogonWebService();
            List<Payments> PaymentGrid = new List<Payments>();

            var objPaymentModel = new List<Payments>();
            int PaymentStatusCount = 0; //used for payment status.
            try
            {
                //Session["Group"] = null;
                //DataSet dsPayments = DataAccess.Search("vPaymentsDetails", "paym_companyid = " + companyid + " OR comp_groupCompany=" + companyid);
                DataTable dtPayment = MvcApplication.GetDataTable("Select * from  vPaymentsDetails(Nolock) Where paym_companyid = " + companyid + " OR comp_groupCompany=" + companyid);
                if (dtPayment.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtPayment.Rows)
                    {
                        string sTemplateMode = " "; //Default set as blank with space.
                        string sPaymentFor = "", sCompName = "";

                        if (dr["paym_paymentmode"].ToString().ToLower() == "ddn") //direct debit note
                        {
                            sTemplateMode = "Upload/Download template";
                            sPaymentFor = "Membership";
                        }
                        else if (dr["paym_paymentmode"].ToString().ToLower() == "cp")//card payment
                        {
                            sPaymentFor = "Membership";
                        }
                        else if (dr["paym_paymentmode"].ToString().ToLower() == "other")
                        {
                            sPaymentFor = "Membership";
                        }
                        else if (dr["paym_paymentmode"].ToString().ToLower() == "paybycard")
                        {
                            sPaymentFor = "Vetting Application";
                        }
                        else if (dr["paym_paymentmode"].ToString().ToLower() == "on-account")
                        {
                            sPaymentFor = "Vetting Application";
                        }
                        else if (dr["paym_paymentmode"].ToString().ToLower() == "vetting application payment")
                        {
                            sPaymentFor = "Vetting Application";
                        }

                        //RK:20170110:S:Update membership and Payment status.    
                        if (dr["paym_status"].ToString().ToLower() == "completed")
                            PaymentStatusCount = 0;
                        else
                            PaymentStatusCount++;
                        //RK:20170110:E:Update membership and Payment status.

                        //RK:201708024:S:Add Nursing Home Name.
                        string dCreatedDate = "";
                        //bool IsGroup = CheckIsGroup(companyid);
                        //if (IsGroup == true)
                        //    Session["Group"] = "y";

                        if (!String.IsNullOrEmpty(dr["Paym_CreatedDate"].ToString()))
                            dCreatedDate = Convert.ToString(dr["Paym_CreatedDate"]);
                        if (dCreatedDate != "")
                        {
                            //DateTime dt = DateTime.ParseExact(dCreatedDate, "yyyy-MM-ddTHH:mm:ss", null);
                            //dCreatedDate = dt.ToString("dd/MM/yyyy");

                            DateTime dt1 = Convert.ToDateTime(dCreatedDate);
                            dCreatedDate = dt1.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        }

                        objPaymentModel.Add(new Payments { PaymentID = Convert.ToInt32(dr["Paym_paymentid"]), TotalQuotedPrice = Convert.ToDouble(dr["Paym_totalQuotedPrice"].ToString()), CompanyName = dr["comp_nursinghomename"].ToString(), PersonName = dr["pers_firstName"].ToString() + " " + dr["pers_lastName"].ToString(), OrderRefNo = dr["Paym_OrderRefno"].ToString(), PaymentMode = dr["Paym_paymentmode"].ToString(), Stage = dr["Paym_stage"].ToString(), Status = dr["Paym_status"].ToString(), DownloadUploadTemplate = sTemplateMode, PaymentFor = sPaymentFor, CreatedDate = dCreatedDate, Description = dr["Paym_Description"].ToString() });
                    }

                    //RK:20170110:S:Update membership and Payment status.
                    if (PaymentStatusCount == 0)
                    {
                        Session["Status"] = null;
                        //Session["MembershipStatus"] = "Membership Paid";
                        Session["MembershipStatus"] = "Member";
                    }
                    ////RK:20170110:S:Update membership and Payment status.

                    Payments objPayments = new Payments();
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Payment Details List");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }

            return View(objPaymentModel);
        }

        //
        // GET: /MyPayments/Create

        public ActionResult Create(int companyid, int personid)
        {
            //MvcApplication.LogonWebService();
            #region Declaration
            string sCompanyName = "";
            string sPersonName = "";
            int iTotalBeds = 0;
            bool IsGroupCompany = false;
            bool IsPaymentByGroup = false;
            double dblTotalQuotedPrice = 0.00;
            #endregion

            #region Old Code.
            /*
            DataSet ds = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + companyid + "'", "comp_IsGroupCompany,comp_InvoiceByGroup,comp_registeredbeds,comp_name,comp_companyid", "");
            if (ds.Tables.Count > 0)
            {
                sCompanyName = ds.Tables[0].Rows[0]["name"].ToString();
                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsGroupCompany"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["IsGroupCompany"].ToString().ToLower() == "y")
                    {
                        IsGroupCompany = true;
                    }
                }

                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["InvoiceByGroup"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["InvoiceByGroup"].ToString().ToLower() == "group")
                    {
                        IsPaymentByGroup = true;
                    }
                }

                if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["registeredbeds"].ToString()))
                {
                    iTotalBeds = Convert.ToInt32(ds.Tables[0].Rows[0]["registeredbeds"].ToString());
                }

                DataSet dsTotalBeds = DataAccess.getDataWithFieldList("company", "comp_groupcompany='" + companyid + "'", "comp_companyid,comp_registeredbeds", "");
                if (dsTotalBeds.Tables.Count > 0)
                {
                    foreach (DataRow dr in dsTotalBeds.Tables[0].Rows)
                    {

                        if (!String.IsNullOrEmpty(dr["registeredbeds"].ToString()))
                        {
                            iTotalBeds += Convert.ToInt32(dr["registeredbeds"]);
                        }
                    }
                }

            }
            */
            #endregion

            //S:RK:24Jan2018:New Code
            #region New Code.
            string SqlQuery = "";
            SqlQuery = " Select comp_IsGroupCompany,comp_InvoiceByGroup,ISNULL(comp_registeredbeds,0)comp_registeredbeds From company(Nolock) where comp_deleted is null and comp_companyid=" + companyid;
            DataTable dtComp = new DataTable();
            dtComp = MvcApplication.GetDataTable(SqlQuery);

            if (dtComp.Rows.Count > 0)
            {

                if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_IsGroupCompany"].ToString()))
                    if (Convert.ToString(dtComp.Rows[0]["comp_IsGroupCompany"]).ToLower() == "y")
                        IsGroupCompany = true;

                if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_InvoiceByGroup"].ToString()))
                    if (Convert.ToString(dtComp.Rows[0]["comp_InvoiceByGroup"]).ToLower() == "y")
                        IsPaymentByGroup = true;
                if (!String.IsNullOrEmpty(dtComp.Rows[0]["comp_registeredbeds"].ToString()))
                    iTotalBeds = Convert.ToInt32(dtComp.Rows[0]["comp_registeredbeds"].ToString());
            }

            SqlQuery = "";
            dtComp.Clear();

            //Total Beds 
            SqlQuery = "Select sum(ISnull(comp_registeredbeds,0)) registeredbeds From company(Nolock) Where Comp_Deleted is null and  ISNULL(comp_membershipstatus,'')<> 'member' and comp_groupcompany=" + companyid;

            string sBed = "";
            sBed = MvcApplication.GetColumnValue(SqlQuery);
            if (sBed == "") sBed = "0";

            iTotalBeds += Convert.ToInt32(sBed);
            SqlQuery = "";
            #endregion

            #region Person Full Name.
            SqlQuery = "Select pers_firstname+' '+pers_lastname as FullName From Person(Nolock) Where pers_personid=" + personid;
            sPersonName = MvcApplication.GetColumnValue(SqlQuery);
            SqlQuery = "";
            #endregion

            #region Calculated Member Cost
            HomeController objHome = new HomeController();
            dblTotalQuotedPrice = objHome._CalculateMembershipAmount(IsGroupCompany, IsPaymentByGroup, companyid);
            #endregion

            #region old Code.
            /*
            DataSet dsPerson = DataAccess.getDataWithFieldList("Person", "pers_personid = '" + personid + "'", "pers_personid,pers_firstname, pers_lastname", "");
            if (dsPerson.Tables.Count > 0)
            {
                sPersonName = dsPerson.Tables[0].Rows[0]["firstname"].ToString() + " " + dsPerson.Tables[0].Rows[0]["lastname"].ToString();
            }

            HomeController objHome = new HomeController();
            dblTotalQuotedPrice = objHome.CalculateMembershipAmount(IsGroupCompany, IsPaymentByGroup, companyid);
             */
            #endregion

            Payments objPayment = new Payments();
            //RK:20170105:S:Get Address Details for SagePay.
            #region Display default address details if payment mode is Credit card.
            string sWhereClause = "";
            try
            {
                if (IsGroupCompany == true && IsPaymentByGroup == true)
                    sWhereClause = "isnull(adli_companyID,0) ='" + companyid + "'";
                else
                    sWhereClause = " adli_type='SalesLedger' and isnull(adli_companyID,0)=" + companyid;

                //get address details from group of company.
                #region old Code.
                // DataSet dsAddress = DataAccess.getDataWithFieldList("VGetPersonDetails", sWhereClause, "Pers_FirstName,Pers_LastName,addr_Address1,addr_Address2,Addr_Address3,Addr_Address4,Addr_Address5,Addr_City,Addr_Country,Addr_PostCode,addr_state", "");
                #endregion

                SqlQuery = "Select Pers_FirstName,Pers_LastName,addr_Address1,addr_Address2,Addr_Address3,Addr_Address4,Addr_Address5,Addr_City,Addr_Country,Addr_PostCode,addr_state From VGetPersonDetails(Nolock) Where 1=1 and " + sWhereClause;
                dtComp = MvcApplication.GetDataTable(SqlQuery);
                
                if (dtComp.Rows.Count > 0)
                {
                    objPayment.FirstName = Convert.ToString(dtComp.Rows[0]["Pers_FirstName"]);
                    objPayment.LastName = Convert.ToString(dtComp.Rows[0]["Pers_LastName"]);
                    objPayment.paymAddress1 = Convert.ToString(dtComp.Rows[0]["addr_Address1"]);
                    objPayment.paymAddress2 = Convert.ToString(dtComp.Rows[0]["addr_Address2"]);
                    objPayment.paymAddress3 = Convert.ToString(dtComp.Rows[0]["Addr_Address3"]);
                    objPayment.paymAddress4 = Convert.ToString(dtComp.Rows[0]["Addr_Address4"]);
                    objPayment.paymAddress5 = Convert.ToString(dtComp.Rows[0]["Addr_Address5"]);
                    objPayment.paymCity = Convert.ToString(dtComp.Rows[0]["Addr_City"]);
                    ViewBag.CountryCode = Convert.ToString(dtComp.Rows[0]["Addr_Country"]);
                    objPayment.paymPostCode = Convert.ToString(dtComp.Rows[0]["Addr_PostCode"]);
                    objPayment.paymState = Convert.ToString(dtComp.Rows[0]["Addr_State"]);
                }

                SqlQuery = "";
                dtComp.Clear();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error: " + ex.Message.ToString() + " StackTrace= " + ex.StackTrace.ToString());
            }
            #endregion
            //RK:20170105:E:Get Address Details for SagePay.

            #region Payment Details.
            double _price = MvcApplication.GetProductCost(0, "MEMBERSHIP");
            objPayment.CompanyID = companyid;
            objPayment.CompanyName = sCompanyName;
            objPayment.PersonID = personid;
            objPayment.PersonName = sPersonName;
            objPayment.Quantity = iTotalBeds;
            objPayment.ListPrice = _price;
            objPayment.QuotedPrice = _price;
            objPayment.TotalQuotedPrice = dblTotalQuotedPrice;
            objPayment.Description = "Membership Payment";
            #endregion

            #region Old code.
            /*
             objPayment.CompanyID = companyid;
            objPayment.CompanyName = sCompanyName;
            objPayment.PersonID = personid;
            objPayment.PersonName = sPersonName;
            objPayment.Currency = "EUR";
            objPayment.CurrencyID = DataAccess.GetIDValue("currency", "curr_symbol='EUR'", "curr_currencyid", "currencyid");
            objPayment.PricingList = "Default";
            objPayment.PricingListID = DataAccess.GetIDValue("PricingList", "prli_name = 'Default'", "PrLi_PricingListID", "PricingListID");

            //RK:15Sept2017:not in use.
            //objPayment.ProductFamily = "BLANK";
            //objPayment.ProductFamilyID = DataAccess.GetIDValue("ProductFamily", "prfa_name = 'BLANK'", "PrFa_ProductFamilyID", "ProductFamilyID");
            //objPayment.ProductName = "Membership Per Bed";
            objPayment.ProductName = DataAccess.GetFieldValue("NewProduct", "prod_code = 'MEMBERSHIP001'", "prod_productid,prod_name", "name");
            objPayment.ProductID = DataAccess.GetIDValue("NewProduct", "prod_code = 'MEMBERSHIP001'", "prod_productid", "productid");
            objPayment.UOM = "EACH";
            objPayment.UOMID = DataAccess.GetIDValue("UOM", "uom_description = 'EACH'", "UOM_UOMID", "UOMID");
            objPayment.Quantity = iTotalBeds;
            //objPayment.ListPrice = DataAccess.GetListPrice(objPayment.ProductID.ToString(), objPayment.UOMID.ToString(), objPayment.PricingListID.ToString(), objPayment.CurrencyID.ToString());
            //objPayment.QuotedPrice = objPayment.ListPrice;
            //objPayment.TotalQuotedPrice = dblTotalQuotedPrice;
            double _price = MvcApplication.GetProductCost(0, "MEMBERSHIP001");
            objPayment.ListPrice = _price;
            objPayment.QuotedPrice = _price;
            objPayment.TotalQuotedPrice = dblTotalQuotedPrice;

            objPayment.Description = "Membership Payment";
             */
            #endregion
            
            //E:RK:24Jan2018:New Code
            return View(objPayment);
        }

        [HttpPost]
        public ActionResult Create(Payments objPayment)
        {
            try
            {
                #region Declarations.
                int compId = 0, iPaymentID = 0, iSalesOrderID = 0, TransactionStatus = 0, iOrderId = 0;
                string sPaymAddress = "", sSalesOrderRefNo = "", CaptPaymentMode = "", OrderStatus = "", payStatus = "";
                bool IsTransactionCompleted = false;
                TempData["PaymentStatus"] = null;

                #endregion
                #region remove Validation
                ModelState.Remove("Currency");
                ModelState.Remove("PricingList");
                ModelState.Remove("ProductName");
                ModelState.Remove("UOM");
                ModelState.Remove("CompanyName");
                #endregion

                if (ModelState.IsValid)
                {
                    #region Declaration.
                    string paymentStatus = "", TransactionKey = "", SecurityKey = "", VendorTxCode = "", StatusDetail = "";
                    #endregion

                    #region Paymnt Header.
                    ewarebase[] CRMBase = new ewarebase[1];
                    crmid newRecordID = new crmid();
                    payment objNewPayment = new payment();
                    #endregion

                    //1. Payment Process
                    if (objPayment.PaymentMode.ToString().ToLower() == "cp")
                    {
                        //If Payment mode is CP then set 1.
                        TransactionStatus = 1;
                        //RK:29Nov2017:Order status should be Unprocessed for all Payment Method.
                        //OrderStatus = "Processed";                        
                        CaptPaymentMode = "Card Payment";

                        sPaymAddress = objPayment.paymAddress1 + " " + objPayment.paymAddress2 + " " + objPayment.paymAddress3 + " " + objPayment.paymAddress4 + " " + objPayment.paymAddress5;

                        //Payment Transaction.
                        #region SagePay Process.
                        DataTable dtsagePay = new DataTable();
                        SagePayProcess objSagePay = new SagePayProcess();

                        //RK:20170127:Get ddl Country value. 
                        string _CountryCode = Request.Form["CountryCode"].ToString();

                        dtsagePay = objSagePay.SagepPayProcessData(objPayment.CardType, objPayment.CardHolderName, Convert.ToString(objPayment.CardNumber), Convert.ToString(objPayment.CardVerificationValue), objPayment.Description, Convert.ToString(objPayment.ExpiryDate), objPayment.FirstName, objPayment.LastName, sPaymAddress, objPayment.paymCity, objPayment.paymState, _CountryCode, objPayment.paymPostCode, objPayment.TotalQuotedPrice);

                        if (dtsagePay.Rows.Count > 0)
                        {
                            paymentStatus = Convert.ToString(dtsagePay.Rows[0]["PaymentStatus"]);
                            StatusDetail = Convert.ToString(dtsagePay.Rows[0]["StatusDetail"]);
                            TransactionKey = Convert.ToString(dtsagePay.Rows[0]["TransactionKey"]);
                            SecurityKey = Convert.ToString(dtsagePay.Rows[0]["SecurityKey"]);
                            VendorTxCode = Convert.ToString(dtsagePay.Rows[0]["VendorTxCode"]);
                        }

                        if (paymentStatus.ToLower() == "ok")
                        {
                            IsTransactionCompleted = true;
                            TempData["PaymentStatus"] = "Payment process has been successfully completed. Thank you !";
                        }
                        else if (paymentStatus.ToLower() == "malformed")
                        {
                            IsTransactionCompleted = false;
                            TempData["PaymentStatus"] = StatusDetail;
                        }
                        else
                        {
                            IsTransactionCompleted = false;
                            TempData["PaymentStatus"] = StatusDetail;
                        }

                        #endregion
                    }

                    //2. If Transaction is completed successfully then add entry in Payment. 
                    if ((IsTransactionCompleted == false && TransactionStatus == 0) || (objPayment.PaymentMode.ToString().ToLower() == "cp" && IsTransactionCompleted == true))
                    {
                        //S:RK:25Jan2018:New Source code.
                        #region New Code.
                        compId = Convert.ToInt32(objPayment.CompanyID);
                        payStatus = objPayment.Status;

                        if (objPayment.PaymentMode.ToString().ToLower() == "ddn" || objPayment.PaymentMode.ToString().ToLower() == "other")
                            payStatus = "InProgress";

                        int _Status = MvcApplication.SagePayProcess("mem", compId, compId, objPayment.PersonID, objPayment.Description, objPayment.Quantity, objPayment.TotalQuotedPrice,
                            objPayment.PaymentMode, sPaymAddress, paymentStatus, TransactionKey, SecurityKey, VendorTxCode, "", "");

                        if (objPayment.PaymentMode.ToString().ToLower() == "cp" || objPayment.PaymentMode.ToString().ToLower() == "on-account")
                            Session["MembershipStatus"] = "Member";

                        /* S:Order Confirmation Email */
                        MyVettingController objVetting = new MyVettingController();
                        
                        //RK:12March2018: CaptPaymentMode replace objPayment.PaymentMode.ToString()
                        bool isSuccess = objVetting.OrderConfirmationEmail("mem", compId, objPayment.PersonID, objPayment.PaymentMode.ToString(), objPayment.Description, objPayment.CardType, objPayment.TotalQuotedPrice);

                        #endregion
                        //E:RK:25Jan2018:New Source code.
                        #region Old Code
                        /*
                        #region Create Payment
                        
                        objNewPayment.companyid = objPayment.CompanyID;
                        objNewPayment.companyidSpecified = true;
                        objNewPayment.personid = objPayment.PersonID;
                        objNewPayment.personidSpecified = true;
                        objNewPayment.description = objPayment.Description;
                        objNewPayment.prodfamily = objPayment.ProductFamilyID;
                        objNewPayment.prodfamilySpecified = true;
                        objNewPayment.product = objPayment.ProductID;
                        objNewPayment.productSpecified = true;
                        objNewPayment.pricinglist = objPayment.PricingListID.ToString();
                        objNewPayment.currency = objPayment.CurrencyID;
                        objNewPayment.currencySpecified = true;
                        objNewPayment.qty = objPayment.Quantity;
                        objNewPayment.qtySpecified = true;
                        objNewPayment.listprice = objPayment.ListPrice;
                        objNewPayment.listpriceSpecified = true;
                        objNewPayment.quotedprice = objPayment.QuotedPrice;
                        objNewPayment.quotedpriceSpecified = true;
                        objNewPayment.totalquotedprice = objPayment.TotalQuotedPrice;
                        objNewPayment.totalquotedpriceSpecified = true;
                        objNewPayment.paymentmode = objPayment.PaymentMode;

                        ///Transaction fields
                        objNewPayment.paymentstatus = paymentStatus;
                        objNewPayment.transactionkey = TransactionKey;
                        objNewPayment.securitykey = SecurityKey;
                        objNewPayment.vendortxcode = VendorTxCode;
                        //end


                        //RK:20170104:S:Set default values for Direct debit note and other payment. 
                        if (objPayment.PaymentMode.ToString().ToLower() == "ddn" || objPayment.PaymentMode.ToString().ToLower() == "other")
                        {
                            objNewPayment.status = "InProgress";
                            objNewPayment.uom = "EACH";
                        }
                        //RK:20170104:E:Set default values for Direct debit note and other payment.  

                        //RK:20170104:S:Payment Address fields.  
                        #region Set Payment Address fields.
                        if (objPayment.PaymentMode.ToString().ToLower() == "cp")
                        {
                            objPayment.FirstName = objPayment.FirstName;
                            objPayment.LastName = objPayment.LastName;
                            objPayment.paymAddress1 = objPayment.paymAddress1;
                            objPayment.paymAddress2 = objPayment.paymAddress2;
                            objPayment.paymAddress3 = objPayment.paymAddress3;
                            objPayment.paymAddress4 = objPayment.paymAddress4;
                            objPayment.paymAddress5 = objPayment.paymAddress5;
                            objPayment.paymCity = objPayment.paymCity;
                            objPayment.paymCountry = objPayment.paymCountry;
                            objPayment.paymPostCode = objPayment.paymPostCode;
                        }
                        #endregion
                        //RK:20170104:E:Payment Address fields. 

                        CRMBase[0] = objNewPayment;
                        addresult CRMAddResult = MvcApplication.CRMWebService.add("payment", CRMBase);
                        newRecordID = (crmid)CRMAddResult.records[0];
                        iPaymentID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

                        #endregion

                        //3. If Transaction is completed successfully then Create Sales Order.
                        if (objPayment.PaymentMode.ToString().ToLower() == "cp" || objPayment.PaymentMode.ToString().ToLower() == "on-account")
                        {
                            if (IsTransactionCompleted == true)
                            {
                                #region Create Sales Order
                                //iSalesOrderID = CreateSalesOrder(objPayment, iPaymentID, ref sSalesOrderRefNo, Convert.ToDouble(objPayment.Quantity), "membership", "");  
                                iSalesOrderID = CreateSalesOrderForMembership(objPayment, iPaymentID, ref sSalesOrderRefNo, "membership", OrderStatus);

                                #endregion
                            }

                            // Update payment Status
                            #region Update Payment Stage And Status
                            ewarebase[] CRMBaseUpdate = new ewarebase[1];

                            updateresult CRMUpdateResult;
                            payment UpdatePayment = new payment();

                            CRMBaseUpdate = new ewarebase[1];
                            UpdatePayment.paymentid = iPaymentID;
                            UpdatePayment.paymentidSpecified = true;
                            if (IsTransactionCompleted == false)
                            {
                                UpdatePayment.stage = "PaymentTransationFailed";
                                UpdatePayment.status = "InProgress";
                            }
                            else if (iSalesOrderID > 0)
                            {
                                UpdatePayment.orderrefno = sSalesOrderRefNo.TrimEnd(',');
                                UpdatePayment.stage = "Completed";
                                UpdatePayment.status = "Completed";
                            }
                            else if (iSalesOrderID == 0)
                            {
                                UpdatePayment.stage = "SalesOrderPending";
                                UpdatePayment.status = "InProgress";
                            }

                            CRMBaseUpdate[0] = UpdatePayment;
                            CRMUpdateResult = MvcApplication.CRMWebService.update("payment", CRMBaseUpdate);

                            Session["Status"] = null;
                            //Session["MembershipStatus"] = "Membership Paid";
                            Session["MembershipStatus"] = "Member";

                            #endregion
                        }


                        if (iSalesOrderID > 0)
                        {
                            //Update Membership Status.
                            #region Update Membership Status.
                            #region Get Company Details.
                            bool IsGroupCompany = false;

                            DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + objPayment.CompanyID + "'", "comp_companyid,comp_IsGroupCompany", "");
                            if (dsCompany.Tables.Count > 0)
                            {

                                if (!String.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["IsGroupCompany"].ToString()))
                                {
                                    if (dsCompany.Tables[0].Rows[0]["IsGroupCompany"].ToString().ToLower() == "y")
                                    {
                                        IsGroupCompany = true;
                                    }
                                }
                            }
                            #endregion

                            if (IsGroupCompany == true)
                            {
                                #region Update Group Company.
                                DataSet dsNursingHomes = DataAccess.getDataWithFieldList("Company", "comp_groupcompany ='" + objPayment.CompanyID + "'", "comp_companyid,comp_IsGroupCompany", "");

                                if (dsNursingHomes.Tables.Count > 0)
                                {

                                    ewarebase[] CRMBaseCompany = new ewarebase[1];

                                    updateresult CRMUpdateResultCompany;
                                    company UpdateCompany = new company();

                                    CRMBase = new ewarebase[1];
                                    UpdateCompany.companyid = objPayment.CompanyID;
                                    UpdateCompany.companyidSpecified = true;
                                    UpdateCompany.membershipstatus = "Member";
                                    UpdateCompany.stage = "MembershipPaid";

                                    CRMBase[0] = UpdateCompany;
                                    CRMUpdateResultCompany = MvcApplication.CRMWebService.update("Company", CRMBase);

                                    foreach (DataRow dr in dsNursingHomes.Tables[0].Rows)
                                    {
                                        CRMBaseCompany = new ewarebase[1];
                                        UpdateCompany = new company();
                                        CRMBase = new ewarebase[1];

                                        UpdateCompany.companyid = Convert.ToInt32(dr["companyid"].ToString());
                                        UpdateCompany.companyidSpecified = true;
                                        UpdateCompany.membershipstatus = "Member";
                                        UpdateCompany.stage = "MembershipPaid";

                                        CRMBase[0] = UpdateCompany;
                                        CRMUpdateResultCompany = MvcApplication.CRMWebService.update("Company", CRMBase);
                                    }
                                }
                                #endregion
                            }
                            else
                            {
                                #region Update NH Details.
                                ewarebase[] CRMBaseCompany = new ewarebase[1];

                                updateresult CRMUpdateResultCompany;
                                company UpdateCompany = new company();

                                CRMBase = new ewarebase[1];
                                UpdateCompany.companyid = objPayment.CompanyID;
                                UpdateCompany.companyidSpecified = true;
                                UpdateCompany.membershipstatus = "Member";
                                UpdateCompany.stage = "MembershipPaid";

                                CRMBase[0] = UpdateCompany;
                                CRMUpdateResultCompany = MvcApplication.CRMWebService.update("Company", CRMBase);
                                #endregion
                            }

                            #endregion

                            //Order Confirmation Email //
                            MyVettingController objVetting = new MyVettingController();
                            bool isSuccess = objVetting.OrderConfirmationEmail("mem", objPayment.CompanyID, objPayment.PersonID, CaptPaymentMode, objPayment.Description, objPayment.CardType, objPayment.TotalQuotedPrice);

                        }

                        */
                        #endregion

                        Session["Status"] = null;

                        return RedirectToAction("Details", new { companyid = objPayment.CompanyID, personid = objPayment.PersonID });
                    }
                    else
                    {
                        return View(objPayment);
                    }
                }
                else
                {
                    return View(objPayment);
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Payment Log: " + ex.Message.ToString() + " Trace Error: " + ex.StackTrace.ToString());
                return View();
            }
        }

        //
        // GET: /MyPayments/Edit/5

        public ActionResult Edit(int paymentid)
        {
            //Payments objPayment =
            //DataSet ds = DataAccess.Search("payment", "paym_paymentid='" + paymentid + "'");
            //if (ds.Tables.Count > 0)
            //{ 

            //}

            return View();
        }

        //
        // POST: /MyPayments/Edit/5

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        //
        // GET: /MyPayments/Delete/5

        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyPayments/Delete/5

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        /// <summary>
        /// Payment Type=Membership =Payment For Membership        
        /// </summary>
        /// <param name="objPayment">Payment Object</param>
        /// <param name="iPaymentID">Payment id</param>
        /// <param name="sSalesOrderRefNo"></param>
        /// <param name="iTotalQty">Total Qty</param>
        /// <param name="PaymentType">Membership/Garda Vetting/Event</param>
        /// <param name="Description">Its used for Garda Vetting (Payment,Sales Order & their order Items)</param>
        /// <returns></returns>
        public int _CreateSalesOrder(Payments objPayment, int iPaymentID, ref string sSalesOrderRefNo, string PaymentType, string sDescription,
            string OrderStatus, string BillName, string BillAddressId, string ShipName, string ShipAddressId, string VettingdRecords,
            int IsCompany, int IsPersonId)
        {
            #region Veriables declaration.

            string sOrderRefNo = "";
            int iOppoID = 0;
            int iSalesOrderID = 0;
            DataSet ds = new DataSet();
            MyVettingController objVet = new MyVettingController();
            #endregion

            try
            {
                //1. Create Opporunity.
                #region Create Opportunity
                iOppoID = CreateOppotunity(objPayment, PaymentType, sDescription, IsCompany, IsPersonId);
                #endregion

                //int _TempVettId = 0;
                //double _VettingCost = 0.0d, _TotalCost = 0.0d, _VAT = 0.0d, _AmountTax = 0.0d;
                //string _TaxCode = "";

                #region Get Order Item Total
                //int _TempRecordCount = VettingdRecords.Split(',').Length;
                //for (int i = 0; i < _TempRecordCount; i++)
                //{
                //    _TempVettId = Convert.ToInt32(VettingdRecords.Split(',')[i]);
                //    _VettingCost = objVet.GetVettingCost(_TempVettId, "default", ref _AmountTax, ref _VAT, ref _TaxCode);
                //    _TotalCost = _TotalCost + _VettingCost;
                //}
                #endregion


                if (iOppoID > 0)
                {
                    //Get Sales Order Ref No.
                    sOrderRefNo = GetOrderRefNo(iOppoID.ToString(), 0);
                    sSalesOrderRefNo = sOrderRefNo;
                    //2. Create a Sales Order.
                    #region Create Sales Order.
                    //ewarebase[] CRMBase = new ewarebase[1];
                    //crmid newRecordID = new crmid();
                    //orders objNewOrder = new orders();

                    //objNewOrder.currency = objPayment.CurrencyID.ToString();
                    ////objNewOrder.pricinglistid = objPayment.PricingListID.ToString(); 
                    //objNewOrder.pricinglistid = Convert.ToString(DataAccess.GetIDValue("PricingList", "prli_name = 'default'", "PrLi_PricingListID", "PricingListID"));

                    //objNewOrder.opened = DateTime.Now;
                    //objNewOrder.status = "Active";

                    //objNewOrder.description = sDescription;

                    //objNewOrder.contactid = objPayment.PersonID;

                    //objNewOrder.contactidSpecified = true;
                    //objNewOrder.discountamt = 0.00;
                    //objNewOrder.discountamtSpecified = true;
                    //objNewOrder.discountpc = 0.00;
                    //objNewOrder.discountpcSpecified = true;
                    //objNewOrder.discounttype = "PC";


                    //objNewOrder.grossamt = 0;
                    //objNewOrder.grossamtSpecified = true;
                    //objNewOrder.nettamt = 0;
                    //objNewOrder.nettamtSpecified = true;

                    ////objNewOrder.grossamt = objPayment.QuotedPrice;// objPayment.TotalQuotedPrice;
                    ////objNewOrder.grossamtSpecified = true;

                    ////objNewOrder.nettamt = objPayment.QuotedPrice;// objPayment.TotalQuotedPrice;
                    ////objNewOrder.nettamtSpecified = true;

                    //objNewOrder.reference = sOrderRefNo;
                    //objNewOrder.synchstatus = "notlinked";
                    //objNewOrder.conflictresdate = DateTime.Now;
                    //objNewOrder.conflictresdateSpecified = true;
                    //objNewOrder.opportunityid = iOppoID;
                    //objNewOrder.opportunityidSpecified = true;

                    //objNewOrder.billingname = BillName;
                    //objNewOrder.billaddress = GetFullAddress(BillAddressId);
                    //objNewOrder.shippingname = ShipName;
                    //objNewOrder.shipaddress = GetFullAddress(ShipAddressId);

                    ////Garda Vetting Status
                    //objNewOrder.orderstatus = OrderStatus;
                    //objNewOrder.ordertype = "GardaVetting";

                    //CRMBase[0] = objNewOrder;
                    //addresult CRMAddResult = MvcApplication.CRMWebService.add("orders", CRMBase);
                    //newRecordID = (crmid)CRMAddResult.records[0];
                    //iSalesOrderID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

                    //sSalesOrderRefNo = sOrderRefNo;
                    #endregion

                    int pricLstId = 0;
                    pricLstId = DataAccess.GetIDValue("PricingList", "prli_name = 'default'", "PrLi_PricingListID", "PricingListID");

                    iSalesOrderID = MvcApplication.CreateSalesOrder(iOppoID, sOrderRefNo, sDescription, Convert.ToInt32(ShipAddressId), Convert.ToInt32(BillAddressId),
                        ShipName, BillName, objPayment.CurrencyID, pricLstId, objPayment.PersonID, OrderStatus);

                    DataAccess.Generatelog("Order Id: " + Convert.ToString(iSalesOrderID));
                }

                //3. Add Sales Order Items.
                if (iSalesOrderID != 0)
                {
                    int VettId = 0;
                    int RecordCount = VettingdRecords.Split(',').Length;
                    double TotalVettCost = 0.0d, TAmountTax = 0.0d;

                    string UOMId = DataAccess.GetIDValue("UOM", "uom_description = '" + objPayment.UOM.ToString() + "'", "UOM_UOMID", "UOMID").ToString();

                    for (int i = 0; i < RecordCount; i++)
                    {
                        #region vetting Ids
                        VettId = Convert.ToInt32(VettingdRecords.Split(',')[i]);
                        double VettingCost = 0.0d, VAT = 0.0d, AmountTax = 0.0d;
                        string TaxCode = "";
                        #endregion

                        #region Vetting Cost and details
                        VettingCost = objVet.GetVettingCost(VettId, "default", ref AmountTax, ref VAT, ref TaxCode);

                        //VettingCost = VettingCost - AmountTax;

                        TotalVettCost = TotalVettCost + VettingCost;
                        TAmountTax = TAmountTax + AmountTax;
                        #endregion

                        #region Garda Vetting Description
                        string _sDesc = "";
                        _sDesc = objVet.GardaVettingDescription(VettId);
                        #endregion

                        int Result = MvcApplication.CreateOrderItem(iSalesOrderID, Convert.ToDecimal(VettingCost), objPayment.ProductID, (i + 1), UOMId, objPayment.ProductFamilyID, _sDesc, TaxCode, Convert.ToDecimal(AmountTax), Convert.ToDecimal(VAT), objPayment.CurrencyID, VettId, objPayment.PaymentMode);

                        #region Add Order Items.
                        //ewarebase[] CRMBase = new ewarebase[1];
                        //crmid newRecordID = new crmid();
                        //orderitems objNewOrderItems = new orderitems();

                        //objNewOrderItems.orderquoteid = iSalesOrderID;  //Add Order Id.  
                        //objNewOrderItems.orderquoteidSpecified = true;
                        //objNewOrderItems.productfamilyid = objPayment.ProductFamilyID;
                        //objNewOrderItems.productfamilyidSpecified = true;
                        //objNewOrderItems.productid = objPayment.ProductID;
                        //objNewOrderItems.productidSpecified = true;
                        //objNewOrderItems.uomid = DataAccess.GetIDValue("UOM", "uom_description = '" + objPayment.UOM.ToString() + "'", "UOM_UOMID", "UOMID").ToString();

                        //objNewOrderItems.quantity = 1;//dblQty;
                        //objNewOrderItems.quantitySpecified = true;

                        //objNewOrderItems.listprice = VettingCost;// objPayment.ListPrice;
                        //objNewOrderItems.listpriceSpecified = true;

                        //objNewOrderItems.quotedprice = VettingCost;// objPayment.QuotedPrice;
                        //objNewOrderItems.quotedpriceSpecified = true;

                        //objNewOrderItems.quotedpricetotal = VettingCost; //(dblQty * objPayment.ListPrice);
                        //objNewOrderItems.quotedpricetotalSpecified = true;

                        //objNewOrderItems.linetype = "i";
                        //objNewOrderItems.linenumber = 1; //increament number

                        //objNewOrderItems.linenumberSpecified = true;

                        ////S:Added by rk on 22 AUG 17
                        //objNewOrderItems.taxrate = VAT;
                        //objNewOrderItems.taxrateSpecified = true;

                        //objNewOrderItems.amounttax = AmountTax;
                        //objNewOrderItems.amounttaxSpecified = true;

                        //objNewOrderItems.amounttax_cid = objPayment.CurrencyID;
                        //objNewOrderItems.amounttax_cidSpecified = true;

                        //objNewOrderItems.taxcode = TaxCode;
                        ////orit_amounttax	orit_ratetax	orit_taxcode
                        ////1.870000			23.000000			01
                        ////E:Added by rk on 22 AUG 17


                        //objNewOrderItems.description = _sDesc;

                        //CRMBase[0] = objNewOrderItems;
                        //addresult OrderItemResult = MvcApplication.CRMWebService.add("orderitems", CRMBase);
                        //newRecordID = (crmid)OrderItemResult.records[0];
                        //int iSalesOrderItemID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(OrderItemResult.records[0])).crmid1.ToString());
                        #endregion

                        #region Update Garda Vetting Record
                        ////Update Portal Credentails
                        //ewarebase[] CRMBase1 = new ewarebase[1];

                        //updateresult CRMUpdateResult;
                        //gardavetting UpdateVetting = new gardavetting();

                        //CRMBase = new ewarebase[1];
                        //UpdateVetting.gardavettingid = VettId; //Convert.ToInt32(sVetting_Ids.Split(',')[i]);

                        //UpdateVetting.gardavettingidSpecified = true;
                        //UpdateVetting.status = "PaymentCompleted";
                        //UpdateVetting.paymentamount = Math.Round(VettingCost + AmountTax);
                        //UpdateVetting.paymentamountSpecified = true;
                        ////RK:20170130:Get Payment Method value. 
                        //UpdateVetting.paymentdetails = objPayment.PaymentMode;//"Vetting Application Payment";
                        ////RK:20170109:S:Add Date Recieved field. 
                        //UpdateVetting.dateopened = DateTime.Now;
                        //UpdateVetting.dateopenedSpecified = true;
                        ////RK:20170109:E:Add Date Recieved field.
                        //CRMBase1[0] = UpdateVetting;
                        //CRMUpdateResult = MvcApplication.CRMWebService.update("gardavetting", CRMBase1);
                        #endregion
                    }


                    #region Update Sales Order Amount
                    ewarebase[] CRMBaseOrder = new ewarebase[1];
                    orders UpdateOrder = new orders();
                    updateresult CRMUpdateOrder;
                    CRMBaseOrder = new ewarebase[1];
                    UpdateOrder.orderquoteid = iSalesOrderID;
                    UpdateOrder.orderquoteidSpecified = true;

                    UpdateOrder.grossamt = TotalVettCost;
                    UpdateOrder.grossamtSpecified = true;

                    UpdateOrder.nettamt = TotalVettCost;
                    UpdateOrder.nettamtSpecified = true;

                    UpdateOrder.tax = TAmountTax;
                    UpdateOrder.taxSpecified = true;

                    CRMBaseOrder[0] = UpdateOrder;
                    CRMUpdateOrder = MvcApplication.CRMWebService.update("Orders", CRMBaseOrder);
                    #endregion

                    //RK:21Sept2017:S:Update Opportunity Total.
                    #region update Oppo Total
                    int updtStatus = MvcApplication.UpdateOppoTotals(iOppoID, objPayment.CurrencyID);
                    #endregion
                    //RK:21Sept2017:E:Update Opportunity Total.

                }


                return iSalesOrderID;
            }
            catch (Exception)
            {
                throw;
            }

        }


        /// <summary>
        /// Payment Type=Membership =Payment For Membership        
        /// </summary>
        /// <param name="objPayment">Payment Object</param>
        /// <param name="iPaymentID">Payment id</param>
        /// <param name="sSalesOrderRefNo"></param>
        /// <param name="iTotalQty">Total Qty</param>
        /// <param name="PaymentType">Membership/Garda Vetting/Event</param>
        /// <param name="Description">Its used for Garda Vetting (Payment,Sales Order & their order Items)</param>
        /// <returns></returns>
        public int CreateSalesOrderForMembership(Payments objPayment, int iPaymentID, ref string sSalesOrderRefNo, string sDescription, string OrderStatus)
        {
            #region Declaration.
            int iSalesOrderID = 0, iOppoID = 0, iResult = 0;
            double dblQty = 0.0d;
            string sAddressID = "", sOrderRefNo = "", BillingCompanyName = ""; ;

            #endregion
            try
            {

                #region Decalration for Membership.
                string sIsGroup = "";
                string sInvoiceBy = "";
                string sWhereClause = "";
                string _InvoiceBy = "Grp";

                int iCount = 0;

                DataSet ds = new DataSet();
                DataSet dsMaxBeds = new DataSet();
                DataTable dtMaxBeds = new DataTable();
                MyVettingController objVetting = new MyVettingController();


                #endregion

                #region  Get Group/NHI Details.
                ds = DataAccess.getDataWithFieldList("Company", "comp_companyid='" + objPayment.CompanyID + "'", "comp_Name,Comp_PrimaryAddressId,comp_registeredbeds,comp_companyid,comp_isgroupcompany,comp_InvoiceByGroup,comp_partofgroup", "");

                if (ds.Tables.Count > 0)
                {
                    sAddressID = ds.Tables[0].Rows[0]["PrimaryAddressId"].ToString();
                    BillingCompanyName = ds.Tables[0].Rows[0]["Name"].ToString();
                }
                #endregion

                #region Total beds and max beds list
                //Get Max beds List.
                dsMaxBeds = DataAccess.getDataWithFieldList("custom_captions", "capt_family='comp_MaxBeds' and capt_familytype ='Choices'", "capt_code", "");

                dtMaxBeds = dsMaxBeds.Tables[0];
                dtMaxBeds.DefaultView.Sort = "code desc";
                dtMaxBeds = dtMaxBeds.DefaultView.ToTable();

                dsMaxBeds = new DataSet();
                dsMaxBeds.Tables.Add(dtMaxBeds);
                #endregion

                #region Verify Whether it's a group or NHI also get thier registered beds
                if (ds.Tables.Count > 0)
                {
                    sIsGroup = Convert.ToString(ds.Tables[0].Rows[0]["isgroupcompany"]);
                    sInvoiceBy = Convert.ToString(ds.Tables[0].Rows[0]["InvoiceByGroup"]);

                    //isnull(comp_membershipstatus,'')!= 'members' 
                    //Create Order items based on Company Type(GROUP/NH).
                    if (sIsGroup.ToLower() == "y" && sInvoiceBy.ToLower() == "group")
                        sWhereClause = " comp_groupcompany=" + objPayment.CompanyID;
                    else
                    {
                        sWhereClause = " comp_companyid=" + objPayment.CompanyID;
                        iCount = MvcApplication.GetCompanyRegBedsLevel(objPayment.CompanyID);
                    }
                }
                #endregion


                //Get Group/NHI Details.
                #region Get Group/NHI Details.
                ds = null;
                ds = DataAccess.getDataWithFieldList("company", sWhereClause, "comp_companyid,comp_registeredbeds,Comp_PrimaryAddressId,comp_Name,Comp_InvoiceByGroup,comp_isgroupcompany,comp_partofgroup,comp_groupcompany", "registeredbeds desc");
                #endregion

                #region Veriables declaration.

                double RegisterdBeds = 0.0d;
                double dblMaxBeds = 0.0d;
                #endregion

                if (ds.Tables.Count > 0)
                {
                    #region Get Company Details.
                    int IsCompany = 0, IsPersonId = 0;
                    if (ds.Tables[0].Rows.Count == 1)
                    {
                        if (ds.Tables[0].Rows[0]["partofgroup"].ToString().ToLower() != "no")
                        {
                            if (!String.IsNullOrEmpty(ds.Tables[0].Rows[0]["groupcompany"].ToString()))
                            {
                                string sVal = "0";
                                IsCompany = Convert.ToInt32(ds.Tables[0].Rows[0]["groupcompany"].ToString());
                                sVal = DataAccess.GetFieldValue("Company", "Comp_CompanyId=" + IsCompany, "Comp_CompanyId,Comp_PrimaryPersonId", "PrimaryPersonId");

                                if (!String.IsNullOrEmpty(sVal))
                                    IsPersonId = Convert.ToInt32(sVal);
                            }
                        }
                    }
                    #endregion

                    //1. Create Opporunity.
                    #region Create Opportunity
                    iOppoID = CreateOppotunity(objPayment, "membership", sDescription, IsCompany, IsPersonId);
                    #endregion

                    if (iOppoID > 0)
                    {
                        for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                        {
                            //RK:S:Get Billing and shipiing address based on thier type.
                            #region Get Billing and Shipping name and Address data based on Invoice type.

                            string comp_partofgroup = "", comp_InvoiceByGroup = ""; ;
                            string _BillAddressData = "", _ShippingName = "", _ShipAddressData = "", _BillAddress = "0", _ShipAddress = "0";

                            int NHCompId = 0, GRPCompId = 0;
                            bool isValid = false;

                            comp_partofgroup = Convert.ToString(ds.Tables[0].Rows[i]["partofgroup"]);
                            comp_InvoiceByGroup = Convert.ToString(ds.Tables[0].Rows[i]["InvoiceByGroup"]);
                            NHCompId = Convert.ToInt32(ds.Tables[0].Rows[i]["companyId"]);

                            if (!String.IsNullOrEmpty(ds.Tables[0].Rows[i]["groupcompany"].ToString()))
                                GRPCompId = Convert.ToInt32(ds.Tables[0].Rows[i]["groupcompany"]);

                            if (comp_InvoiceByGroup.ToLower() == "group")
                            {
                                _BillAddress = objVetting.GetAddressBasedOnType(GRPCompId, "SalesLedger");
                                _BillAddressData = GetFullAddress(_BillAddress);

                                if (comp_partofgroup.ToLower() == "yes")
                                {
                                    isValid = objVetting.GetCompanyData(NHCompId, "NursingHome", ref _ShippingName, ref _ShipAddress);
                                    _ShipAddressData = GetFullAddress(_ShipAddress);
                                }
                                else
                                {
                                    _ShippingName = BillingCompanyName;
                                    _ShipAddressData = _BillAddressData;
                                }
                            }
                            else
                            {
                                //Billing name
                                isValid = objVetting.GetCompanyData(NHCompId, "SalesLedger", ref BillingCompanyName, ref _BillAddress);
                                _BillAddressData = GetFullAddress(_BillAddress);

                                _ShippingName = BillingCompanyName;
                                isValid = objVetting.GetCompanyData(NHCompId, "NursingHome", ref _ShippingName, ref _ShipAddress);
                                _ShipAddressData = GetFullAddress(_ShipAddress);
                            }

                            #endregion

                            #region Calculate Beds
                            RegisterdBeds = 0.0d;
                            dblMaxBeds = 0.0d;

                            if (!String.IsNullOrEmpty(ds.Tables[0].Rows[i]["registeredbeds"].ToString()))
                                RegisterdBeds = Convert.ToInt32(ds.Tables[0].Rows[i]["registeredbeds"].ToString());


                            //only use of Nurisng home Payment Not Group
                            if (iCount > 0 && ds.Tables[0].Rows.Count == 1)
                                i = iCount - 1; // already increamented in loop.

                            if (RegisterdBeds != 0)
                            {
                                if ((i + 1) == 1)
                                {
                                    //Get 1st Max Bed Qty
                                    dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[0]["code"].ToString());

                                    dblQty = GetValidQty(RegisterdBeds, dblMaxBeds);
                                }
                                else if ((i + 1) >= 2 && (i + 1) <= 5)
                                {
                                    //Get 2nd Max Bed Qty
                                    dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[1]["code"].ToString());

                                    dblQty = GetValidQty(RegisterdBeds, dblMaxBeds);
                                }
                                else if ((i + 1) >= 6 && (i + 1) <= 10)
                                {
                                    //Get 3rd Max Bed Qty
                                    dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[2]["code"].ToString());

                                    dblQty = GetValidQty(RegisterdBeds, dblMaxBeds);
                                }
                                else
                                {
                                    //Get 4rth  Max Bed Qty
                                    dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[3]["code"].ToString());

                                    dblQty = GetValidQty(RegisterdBeds, dblMaxBeds);
                                }
                            }
                            #endregion

                            //Create Sales Odrer with single Item
                            sOrderRefNo = GetOrderRefNo(iOppoID.ToString(), 0);
                            sSalesOrderRefNo += sOrderRefNo + ",";

                            //1 Sales Order with single Item
                            #region Create Sales Order.
                            ewarebase[] CRMBase = new ewarebase[1];
                            crmid newRecordID = new crmid();
                            orders objNewOrder = new orders();

                            objNewOrder.currency = objPayment.CurrencyID.ToString();
                            objNewOrder.pricinglistid = objPayment.PricingListID.ToString();
                            objNewOrder.opened = DateTime.Now;
                            objNewOrder.status = "Active";
                            objNewOrder.description = objPayment.Description;

                            objNewOrder.contactid = objPayment.PersonID;
                            objNewOrder.contactidSpecified = true;

                            objNewOrder.discountamt = 0.00;
                            objNewOrder.discountamtSpecified = true;

                            objNewOrder.discountpc = 0.00;
                            objNewOrder.discountpcSpecified = true;

                            objNewOrder.discounttype = "PC";

                            //dblQty- nothing but No of beds
                            objNewOrder.grossamt = (dblQty * objPayment.ListPrice);
                            objNewOrder.grossamtSpecified = true;
                            objNewOrder.nettamt = (dblQty * objPayment.ListPrice);
                            objNewOrder.nettamtSpecified = true;
                            objNewOrder.reference = sOrderRefNo;

                            objNewOrder.billingname = BillingCompanyName;
                            objNewOrder.billaddress = _BillAddressData;

                            objNewOrder.shippingname = _ShippingName;
                            objNewOrder.shipaddress = _ShipAddressData;

                            objNewOrder.synchstatus = "notlinked";
                            objNewOrder.conflictresdate = DateTime.Now;
                            objNewOrder.conflictresdateSpecified = true;
                            objNewOrder.opportunityid = iOppoID;
                            objNewOrder.opportunityidSpecified = true;

                            objNewOrder.orderstatus = OrderStatus;
                            objNewOrder.ordertype = "Membership";

                            CRMBase[0] = objNewOrder;
                            addresult CRMAddResult = MvcApplication.CRMWebService.add("orders", CRMBase);
                            newRecordID = (crmid)CRMAddResult.records[0];
                            iSalesOrderID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());
                            #endregion

                            //3. Add Sales Order Items.
                            if (iSalesOrderID != 0)
                            {
                                #region Add Order Items.
                                // ewarebase[] CRMBase = new ewarebase[1];
                                // crmid newRecordID = new crmid();
                                orderitems objNewOrderItems = new orderitems();

                                objNewOrderItems.orderquoteid = iSalesOrderID;  //Add Order Id.  
                                objNewOrderItems.orderquoteidSpecified = true;

                                //RK:14Sept2017: Not in use.
                                //objNewOrderItems.productfamilyid = objPayment.ProductFamilyID;
                                //objNewOrderItems.productfamilyidSpecified = true;

                                objNewOrderItems.productid = objPayment.ProductID;
                                objNewOrderItems.productidSpecified = true;
                                objNewOrderItems.uomid = DataAccess.GetIDValue("UOM", "uom_description = '" + objPayment.UOM.ToString() + "'", "UOM_UOMID", "UOMID").ToString();

                                objNewOrderItems.quantity = 1;//Always 1
                                objNewOrderItems.quantitySpecified = true;

                                objNewOrderItems.listprice = (dblQty * objPayment.ListPrice);
                                objNewOrderItems.listpriceSpecified = true;

                                objNewOrderItems.quotedprice = (dblQty * objPayment.QuotedPrice);
                                objNewOrderItems.quotedpriceSpecified = true;

                                //objNewOrderItems.quotedpricetotal = (dblQty * objPayment.ListPrice);
                                //objNewOrderItems.quotedpricetotalSpecified = true;

                                objNewOrderItems.linetype = "i";
                                objNewOrderItems.linenumber = 1;
                                objNewOrderItems.linenumberSpecified = true;

                                objNewOrderItems.description = objPayment.Description;

                                CRMBase[0] = objNewOrderItems;
                                addresult OrderItemResult = MvcApplication.CRMWebService.add("orderitems", CRMBase);
                                newRecordID = (crmid)OrderItemResult.records[0];
                                int iSalesOrderItemID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(OrderItemResult.records[0])).crmid1.ToString());
                                #endregion
                            }
                        }

                        //RK:21Sept2017:S:Update Opportunity Total.
                        #region update Oppo Total
                        int updtStatus = MvcApplication.UpdateOppoTotals(iOppoID, objPayment.CurrencyID);
                        #endregion
                        //RK:21Sept2017:E:Update Opportunity Total.

                    }

                    iResult = 1;

                }


            }
            catch (Exception)
            {
                throw;
            }
            return iResult;
        }

        public int CreateOppotunity(Payments objPayment, string OppoType, string _Description, int IsCompany, int IsPersonId)
        {
            //MvcApplication.LogonWebService();
            int iOppoID = 0;
            try
            {
                ewarebase[] CRMBase = new ewarebase[1];
                crmid newRecordID = new crmid();
                opportunity objNewOpporunity = new opportunity();

                if (IsCompany == 0)
                    IsCompany = objPayment.CompanyID;

                if (IsPersonId == 0)
                    IsPersonId = objPayment.PersonID;

                objNewOpporunity.primarycompanyid = IsCompany;
                objNewOpporunity.primarycompanyidSpecified = true;

                objNewOpporunity.primarypersonid = IsPersonId;
                objNewOpporunity.primarypersonidSpecified = true;

                if (OppoType.ToLower() == "gardavetting")
                    objNewOpporunity.description = _Description;
                else
                    objNewOpporunity.description = "Auto :" + objPayment.CompanyName;

                objNewOpporunity.stage = "Closed";
                objNewOpporunity.status = "Won";
                objNewOpporunity.closed = DateTime.Now;
                objNewOpporunity.closedSpecified = true;
                objNewOpporunity.opened = DateTime.Now;
                objNewOpporunity.openedSpecified = true;
                objNewOpporunity.total_cid = objPayment.CurrencyID;

                CRMBase[0] = objNewOpporunity;
                addresult CRMAddResult = MvcApplication.CRMWebService.add("opportunity", CRMBase);
                newRecordID = (crmid)CRMAddResult.records[0];
                iOppoID = Convert.ToInt32(((Nursing_Homes.CRMWebService.crmid)(CRMAddResult.records[0])).crmid1.ToString());

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in CreateOpportuntiy");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());

            }

            return iOppoID;
        }

        public string GetOrderRefNo(string sOppoID, int iOrderCount)
        {
            //MvcApplication.LogonWebService();
            string sOrderRefFormat = "";
            try
            {
                DataSet ds = DataAccess.getDataWithFieldList("Custom_SysParams", "Parm_Name = 'orderFormat'", "parm_id,parm_value", "");
                if (ds.Tables.Count > 0)
                {
                    sOrderRefFormat = ds.Tables[0].Rows[0]["value"].ToString();
                }

                if (!String.IsNullOrEmpty(sOrderRefFormat))
                {
                    sOrderRefFormat = sOrderRefFormat.Replace("#O", Convert.ToString(sOppoID));
                    sOrderRefFormat = sOrderRefFormat.Replace("#N", Convert.ToString(iOrderCount + 1));
                }

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in GetOrderRefNo");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }

            return sOrderRefFormat;

        }

        [HttpGet]
        public ActionResult DownloadUploadTemplate()
        {
            //MvcApplication.LogonWebService();
            Payments objPayment = new Payments();
            try
            {
                int iCompanyid = Convert.ToInt32(Request.QueryString["companyid"].ToString());
                int iPersonid = Convert.ToInt32(Request.QueryString["personid"].ToString());


                objPayment.CompanyID = iCompanyid;
                objPayment.PersonID = iPersonid;
                objPayment.PaymentID = Convert.ToInt32(Request.QueryString["paymentid"].ToString());

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in DownloadUploadTemplate");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }

            return View(objPayment);

        }

        public string GetLibraryPath()
        {
            //MvcApplication.LogonWebService();
            string sPath = "";
            try
            {
                sPath = MvcApplication.GetColumnValue(" Select IsNull(parm_value,'') parm_value From Custom_SysParams(Nolock) Where parm_Name = 'DocStore'");
            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error in DownloadUploadTemplate");
                DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
            }

            return sPath;
        }

        [HttpPost]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DownloadUploadTemplate(Payments objPayment)
        {
            //MvcApplication.LogonWebService();
            if (Request.Files.Count > 0)
            {
                try
                {
                    var file = Request.Files[0];
                    string sFilePath = "";
                    string sFileName = "";
                    string sLibraryPath = "";

                    if (file != null && file.ContentLength > 0)
                    {
                        var fileName = Path.GetFileNameWithoutExtension(file.FileName);
                        sFileName = fileName.ToString() + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".doc";
                        
                        #region Get Library Folder PAth
                        sLibraryPath = GetLibraryPath();
                        DataAccess.Generatelog("sLibraryPath: " + sLibraryPath);
                        #endregion

                        #region Create Directory
                        if (!Directory.Exists(sLibraryPath + "/" + "DirectDebitNotes"))
                            Directory.CreateDirectory(sLibraryPath + "DirectDebitNotes");
                        #endregion

                        sFilePath = sLibraryPath + "DirectDebitNotes\\" + sFileName;
                        
                        file.SaveAs(sFilePath);
                    }

                    sFilePath = "DirectDebitNotes\\";

                    #region Create Library Record in CRM for company
                    /*
                    ewarebase[] CRMLibrBase = new ewarebase[1];
                    library newLibraryRec = new library();
                    crmid newLibrRecordID = new crmid();

                    newLibraryRec.companyid = objPayment.CompanyID;
                    newLibraryRec.companyidSpecified = true;
                    newLibraryRec.personid = objPayment.PersonID;
                    newLibraryRec.personidSpecified = true;
                    newLibraryRec.filepath = sFilePath;
                    newLibraryRec.filename = sFileName;
                    newLibraryRec.status = "Final";
                    newLibraryRec.note = "Direct Debit Note Uploaded From NHI Portal";

                    CRMLibrBase[0] = newLibraryRec;
                    addresult CRMAddLibraryResult = MvcApplication.CRMWebService.add("library", CRMLibrBase);
                    */
                    #endregion

                    //S:RK:25Jan2018:New Code
                    #region New Code.
                    int librId = MvcApplication.CreateLibraryEntry(objPayment.CompanyID, objPayment.PersonID, sFilePath, sFileName, "final", "Direct Debit Note Uploaded From NHI Portal");
                    #endregion

                    ViewBag.DebitNoteMessage = "Document Uploaded Successfully.";
                    return RedirectToAction("Details", new { companyid = objPayment.CompanyID, persnid = objPayment.PersonID });
                }
                catch (Exception ex)
                {

                    DataAccess.Generatelog("Error in CreateOpportuntiy");
                    DataAccess.Generatelog("Error Details:" + ex.StackTrace.ToString());
                    return View();
                }

            }

            return View();

        }

        public ActionResult DownloadTemplate()
        {
            //MvcApplication.LogonWebService();
            using (var client = new WebClient()) //this is to open new webclient with specifice file
            {
                string sTemplatePath = HostingEnvironment.MapPath(@"~/Templates/Direct Debit Mandate Form.doc");
                var buffer = client.DownloadData(sTemplatePath);
                string sFileName = "Direct Debit Form_ " + DateTime.Now.ToString("yyyyMMddHHmmss") + ".doc";
                return File(buffer, "application/msword", sFileName);
            }
        }

        public Dictionary<string, string> GetOptions(string sCaptionFamily, string sCompanyid)
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> SelectionOptionsList = new Dictionary<string, string>();

            #region old Code.
            //bool IsAllowOnAccount = false;
            //DataSet dsPayment = DataAccess.getDataWithFieldList("company", "comp_companyid='" + sCompanyid + "'", "comp_companyid,comp_AllowPayOnAccount", "");
            //if (dsPayment.Tables.Count > 0)
            //{
            //    if (!String.IsNullOrEmpty(dsPayment.Tables[0].Rows[0]["AllowPayOnAccount"].ToString()))
            //    {
            //        if (dsPayment.Tables[0].Rows[0]["AllowPayOnAccount"].ToString().ToLower() == "y")
            //        {
            //            IsAllowOnAccount = true;
            //        }
            //    }
            //}

            //DataSet ds = new DataSet();
            //string sWhere = "capt_family = '" + sCaptionFamily + "' and capt_familytype='choices'";
            //if (IsAllowOnAccount == false)
            //{
            //    sWhere += " AND capt_code <> 'On-Account' ";
            //}

            //ds = DataAccess.getDataWithFieldList("Custom_captions", sWhere, "capt_code,capt_us,capt_uk", "capt_uk");
            //if (ds.Tables.Count > 0)
            //{
            //    if (ds.Tables[0].Rows.Count > 0)
            //    {
            //        foreach (DataRow RowData in ds.Tables[0].Rows)
            //        {
            //            if (!String.IsNullOrEmpty(RowData["uk"].ToString()))
            //            {
            //                SelectionOptionsList.Add(RowData["code"].ToString(), RowData["uk"].ToString());
            //            }
            //            else if (!String.IsNullOrEmpty(RowData["us"].ToString()))
            //            {
            //                SelectionOptionsList.Add(RowData["code"].ToString(), RowData["us"].ToString());
            //            }
            //        }
            //    }
            //}

            #endregion

            try
            {

                #region new Code.
                DataTable dt = MvcApplication.GetOptions(Convert.ToInt32(sCompanyid), sCaptionFamily, "Choices");
                if (dt.Rows.Count > 0)
                    foreach (DataRow RowData in dt.Rows)
                    {
                        SelectionOptionsList.Add(RowData["capt_code"].ToString(), RowData["capt_Caption"].ToString());
                    }


                dt.Clear();
                dt.Dispose();
                #endregion
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in GetOptions for " + sCaptionFamily);
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }


            return SelectionOptionsList;
        }

        /// <summary>
        /// Get Country List.
        /// </summary>
        /// <returns></returns>
        public static List<SelectListItem> GetCountryList()
        {
            List<SelectListItem> GetCountryList = new List<SelectListItem>();
            try
            {
                /*
                DataSet dsPayment = DataAccess.getDataWithFieldList("Custom_captions", "Capt_Family ='addr_country'", "Capt_Code,Capt_US ", "Order asc");

                if (dsPayment.Tables.Count > 0)
                    if (dsPayment.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow RowData in dsPayment.Tables[0].Rows)
                        {
                            GetCountryList.Add(new SelectListItem() { Text = RowData["US"].ToString(), Value = RowData["Code"].ToString() });
                        }
                    }

                */

                #region new Code.
                DataTable dt = MvcApplication.GetOptions(0, "addr_country", "");
                if (dt.Rows.Count > 0)
                    foreach (DataRow RowData in dt.Rows)
                    {
                        //GetCountryList.Add(RowData["capt_code"].ToString(), RowData["capt_Caption"].ToString());
                        GetCountryList.Add(new SelectListItem() { Text = RowData["capt_Caption"].ToString(), Value = RowData["capt_code"].ToString() });
                    }


                dt.Clear();
                dt.Dispose();
                #endregion
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error" + ex.Message);
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return GetCountryList;
        }

        ///<Summary return Value Qty>
        ///
        public double GetValidQty(double RegisterdBeds, double dblMaxBeds)
        {
            double validQty = 0.0d;
            try
            {
                if (RegisterdBeds >= dblMaxBeds)
                    validQty = dblMaxBeds;
                else
                    validQty = RegisterdBeds;
            }
            catch (Exception ex)
            {
                throw;
            }

            return validQty;
        }

        /// <summary>
        /// Get full address
        /// </summary>
        /// <param name="adreessId"></param>
        /// <returns></returns>
        public string GetFullAddress(string strAdreessId)
        {

            string sAddressData = "";
            string sqlQuery = "";
            DataTable dtAdrress = new DataTable();
            try
            {
                //ds = DataAccess.getDataWithFieldList("Address", "Addr_AddressId='" + strAdreessId + "'", "Addr_Address1,Addr_Address2,Addr_Address3,Addr_Address4,Addr_Address5,Addr_City,Addr_State,Addr_Country,Addr_PostCode", "");
                sqlQuery = "Select  Addr_Address1,Addr_Address2,Addr_Address3,Addr_Address4,Addr_Address5,Addr_City,Addr_State,Addr_Country,Addr_PostCode From Address(Nolock) Where Addr_AddressId=" + strAdreessId;
                dtAdrress = MvcApplication.GetDataTable(sqlQuery);

                if (dtAdrress.Rows.Count > 0)
                {
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Address1"])))
                        sAddressData += Convert.ToString(dtAdrress.Rows[0]["Address1"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Address2"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["Address2"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Address3"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["Address3"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Address4"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["Address4"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Address5"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["Address5"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["City"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["City"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["State"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["State"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["Country"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["Country"]);
                    if (!String.IsNullOrEmpty(Convert.ToString(dtAdrress.Rows[0]["PostCode"])))
                        sAddressData += "\n " + Convert.ToString(dtAdrress.Rows[0]["PostCode"]);
                }

                dtAdrress.Clear();
                dtAdrress.Dispose();
            }
            catch (Exception)
            {
                throw;
            }
            return sAddressData;
        }

        public bool CheckIsGroup(int iCompanyId)
        {
            bool IsGroup = false;
            try
            {
                //string sValue = DataAccess.GetFieldValue("Company", "comp_companyId=" + iCompanyId, "comp_companyId,comp_isgroupcompany", "isgroupcompany");
                string sValue = MvcApplication.GetColumnValue("Select comp_isgroupcompany From Company(Nolock) Where comp_companyId=" + iCompanyId); 
                if (sValue == "") sValue = "N";

                if (sValue.ToLower() == "y")
                    IsGroup = true;
            }
            catch (Exception ex)
            {
                throw;
            }
            return IsGroup;
        }

    }

}
