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
using System.Net.Mail;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Hosting;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Collections;
using System.Data.Common;


namespace Nursing_Homes.Controllers
{
    //Convert DateofConsent, DateOfBirt data type to string by gaurav to disaply date in dd/MM/yyyy format, 05-09-2020

    public class MyVettingController : Controller
    {
        //
        // GET: /MyVetting/
        [SessionExpireFilter]
        public ActionResult Index(int companyid, int personid)

        {
            return View();
        }



        public Dictionary<string, string> GetActionList()           //fetch the Country List type details from the table
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> SelectionOptionsList = new Dictionary<string, string>();
            //DataSet ds = new DataSet();
            try
            {
                SelectionOptionsList.Add("1", "Download PDF");
                SelectionOptionsList.Add("2", "Make Payment");
                SelectionOptionsList.Add("3", "Submit To NHI");
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }
            return SelectionOptionsList;
        }




        public void AssingFilterValue(String strWhereClause)
        {
            TempData["gard_createddate"] = string.Empty;
            TempData["Comp_Name"] = string.Empty;
            TempData["gard_name"] = string.Empty;
            //TempData["Action"] = string.Empty;
            TempData["gard_NHIRefNo"] = string.Empty;
            TempData["gard_refNo"] = string.Empty;
            TempData["gard_status"] = string.Empty;
            TempData["gard_dateopened"] = string.Empty;
            if (!string.IsNullOrEmpty(strWhereClause))
            {
                string strTemp = strWhereClause;
                strTemp = strTemp.Replace("and", "*");
                string[] tempArray = strTemp.Split('*');
                for (int i = 0; i < tempArray.Length; i++)
                {
                    string[] temp = { };
                    if (tempArray[i].Contains("gard_createddate"))
                    {
                        //Crated Date
                        temp = tempArray[i].Split('=');
                        TempData["gard_createddate"] = temp[1].Replace("'", string.Empty);
                    }
                    if (tempArray[i].Contains("Comp_Name"))
                    {
                        //Nursing home name
                        //Modify by Gaurav, 06-10-2020, Change = by like 
                        temp = tempArray[i].Replace("like", "=").Split('=');
                        TempData["Comp_Name"] = temp[1].Replace("'", string.Empty).Replace("%", string.Empty).TrimStart().TrimEnd();
                    }
                    if (tempArray[i].Contains("gard_name"))
                    {
                        //Applicant Name
                        //Modify by Gaurav, 06-10-2020, Change = by like 
                        temp = tempArray[i].Replace("like","=").Split('=');
                        TempData["gard_name"] = temp[1].Replace("'", string.Empty).Replace("%",string.Empty).TrimStart().TrimEnd();
                    }
                    if (tempArray[i].Contains("gard_status"))
                    {
                        //Status
                        temp = tempArray[i].Split('=');
                        TempData["gard_status"] = temp[1].Replace("'", string.Empty);
                    }
                    if (tempArray[i].Contains("gard_NHIRefNo"))
                    {
                        //Ref number
                        //Modify by Gaurav, 07-10-2020, Change = by like 
                        temp = tempArray[i].Replace("like", "=").Split('=');
                        TempData["gard_NHIRefNo"] = temp[1].Replace("'", string.Empty).Replace("%", string.Empty).TrimStart().TrimEnd();
                    }
                    if (tempArray[i].Contains("gard_refNo"))
                    {
                        //Ref number
                        //Modify by Gaurav, 07-10-2020, Change = by like 
                        temp = tempArray[i].Replace("like", "=").Split('=');
                        TempData["gard_refNo"] = temp[1].Replace("'", string.Empty).Replace("%", string.Empty).TrimStart().TrimEnd();
                    }

                    if (tempArray[i].Contains("gard_dateopened"))
                    {
                        //Submitted to NHI date
                        temp = tempArray[i].Split('=');
                        TempData["gard_dateopened"] = temp[1].Replace("'", string.Empty);
                    }
                    //Added by Mike DB 13/05/21
                    if (tempArray[i].Contains("gard_dateclosed"))
                    {
                        //Date Disclosure Uploaded
                        temp = tempArray[i].Split('=');
                        TempData["gard_dateclosed"] = temp[1].Replace("'", string.Empty);
                    }
                }
            }
        }


        //VS
        // GET: /MyVetting/Details/5
        [SessionExpireFilter]
        public ActionResult Details(int companyid, int personid)
        {
            
            string strWhereClause = "";
           // Adde By Gaurav , 08 - 09 - 2020
            if (Session["strWhereClause"] != null)
            {
                strWhereClause = Session["strWhereClause"].ToString();
            }
            AssingFilterValue(strWhereClause);

            //VS

            if (TempData.ContainsKey("backurl"))
            {
                var abc = TempData["backurl"].ToString();
                TempData.Remove("backurl");
                return Redirect(abc);
            }
            //VS
            List<Vetting> objVetting = new List<Vetting>();
            var objVettingModel = new List<Vetting>();
            @ViewBag.VettingIds = "";
            string allowDownload = "";

            try
            {
                //to add action value to where clause which is depend on grad_status
                string strCondition = strWhereClause.Replace("Action", "gard_status");

                string strSQL = "Select * From vGardaVettingRecords (Nolock) ";
                strSQL += " left join company on gard_company = Comp_CompanyId ";
                strSQL += " Where ( gard_company='" + companyid + "' OR gard_NursingHome='" + companyid + "' or comp_groupcompany = '" + companyid + "') ";
                strSQL += " and Comp_Deleted is null ";
                strSQL += strCondition;
                strSQL += " order by gard_createddate desc";

                // DataTable dtVettingList = MvcApplication.GetDataTable("Select * From GardaVetting(Nolock) Where gard_deleted is null and  ( gard_company='" + companyid + "' OR gard_NursingHome='" + companyid + "')");
                //DataTable dtVettingList = MvcApplication.GetDataTable("Select * From vGardaVettingRecords(Nolock) Where ( gard_company='" + companyid + "' OR gard_NursingHome='" + companyid + "')");
                DataTable dtVettingList = MvcApplication.GetDataTable(strSQL);

                //--MNP get logged in person details
                string strPersSQL = "SELECT pers_personid,ISNULL(pers_downloadvettingdisclosure,'') AS pers_downloadvettingdisclosure FROM PERSON (nolock)";
                strPersSQL += " Where pers_deleted is null and pers_PersonId = " + personid;

                DataTable dtPersonRec = MvcApplication.GetDataTable(strPersSQL);
                if (dtPersonRec.Rows.Count > 0)
                {
                    allowDownload = dtPersonRec.Rows[0]["pers_downloadvettingdisclosure"].ToString();
                }

                //--MNP

                if (dtVettingList.Rows.Count > 0)
                {
                    foreach (DataRow RowData in dtVettingList.Rows)
                    {
                        //GT:RK:20170112:variable initialization
                        double dblAmountPaid = 0.00d;
                        string sMemberStatus = "", sDownload = "", sMakePayment = " ";
                        string dOpenedDate = "", dCreatedDate = "";


                        if (!String.IsNullOrEmpty(RowData["Gard_amountpaid"].ToString()))
                            dblAmountPaid = Convert.ToDouble(RowData["Gard_amountpaid"].ToString());


                        if (!String.IsNullOrEmpty(RowData["Gard_memberstatus"].ToString()))
                            sMemberStatus = RowData["Gard_memberstatus"].ToString();

                        if (!String.IsNullOrEmpty(RowData["Gard_CreatedDate"].ToString()))
                            dCreatedDate = Convert.ToString(RowData["Gard_CreatedDate"]);


                        if (dCreatedDate != "")
                        {
                            DateTime CreatedDt = Convert.ToDateTime(dCreatedDate);
                            //DateTime dt = DateTime.ParseExact(dCreatedDate, "yyyy-MM-dd HH:mm:ss", null);
                            //dCreatedDate = dt.ToString("dd/MM/yyyy");
                            dCreatedDate = CreatedDt.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        }

                        //RK:20170719:[DBC925-D]-Add submit to link on List. 
                        if (!String.IsNullOrEmpty(RowData["Gard_status"].ToString()))
                        {
                            //--MNP - S
                            //if (RowData["Gard_status"].ToString().ToLower() == "nvbcompleted")
                            //    sMakePayment = "Download PDF"; //sDownload = "Download PDF";
                            if (RowData["Gard_status"].ToString().ToLower() == "nvbcompleted" && allowDownload.ToString().ToLower() == "y")
                                sMakePayment = "Download PDF"; //sDownload = "Download PDF";
                            //--MNP -E
                            else if (RowData["Gard_status"].ToString().ToLower() == "emailconfirmed")
                                sMakePayment = "Make Payment";
                            else if (RowData["Gard_status"].ToString().ToLower() == "paymentcompleted" || RowData["Gard_status"].ToString().ToLower() == "returnederror")
                                sMakePayment = "Submit To NHI";

                            //RK:20170817:Display submit to NHI Date
                            //if (RowData["status"].ToString().ToLower() == "submitted to nhi")
                            if (RowData["Gard_status"].ToString().ToLower() != "created" && RowData["Gard_status"].ToString().ToLower() != "emailconfirmed" && RowData["Gard_status"].ToString().ToLower() != "paymentcompleted" && RowData["Gard_status"].ToString().ToLower() != "downloadexpired")
                            {
                                if (!String.IsNullOrEmpty(RowData["Gard_dateopened"].ToString()))
                                {
                                    dOpenedDate = Convert.ToString(RowData["Gard_dateopened"]);

                                    //DateTime dt1 = DateTime.ParseExact(dOpenedDate, "yyyy-MM-ddTHH:mm:ss", null);
                                    // dOpenedDate = dt1.ToString("dd/MM/yyyy");
                                    DateTime dt1 = Convert.ToDateTime(dOpenedDate);
                                    dOpenedDate = dt1.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                                }
                            }
                        }

                        //Added by RK on 23 aug
                        //string AffOrg = Convert.ToString(RowData["Gard_AffiliateOrganisation"]);
                        string AffOrg = Convert.ToString(RowData["comp_nursinghomename"]);


                        objVettingModel.Add(new Vetting { GardaVettingID = Convert.ToInt32(RowData["Gard_GardaVettingID"].ToString()), PersonName = RowData["Gard_firstname"].ToString() + " " + RowData["Gard_surname"].ToString(), NHIRef = RowData["gard_NHIRefNo"].ToString(), RefNo = RowData["Gard_refno"].ToString(), Status = RowData["GardStatus"].ToString(), AmountPaid = dblAmountPaid, MemberStatus = sMemberStatus, DownloadVettingDisclosure = sDownload, MakePayment = sMakePayment, JobTitle = RowData["Gard_jobtitle"].ToString(), AffiliateOrganisation = AffOrg, dtCreatedDate =Convert.ToDateTime(dCreatedDate), OpnedDate = dOpenedDate });
                    }
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Garda vetting List: " + ex.Message.ToString());
            }

            return View(objVettingModel);
        }

        [HttpPost]
        public ActionResult Details(string sVetting_Ids)
        {
            Session["sVetting_Ids"] = sVetting_Ids;
            return RedirectToAction("MakeApplicantPayment", new { vettingid = 0, companyid = Session["companyid"], personid = Session["personid"] });
        }

        //
        // GET: /MyVetting/Create
        [HttpGet]
        [SessionExpireFilter]
        public ActionResult Create()
        {
            Vetting objVetting = new Vetting();
            string _Query = "Select comp_companyid,IsNull(comp_IsGroupCompany,'N')comp_IsGroupCompany,comp_name,comp_nursinghomename From Company(Nolock) Where comp_companyid=" + Session["companyid"].ToString();
            DataTable dtVetting = MvcApplication.GetDataTable(_Query);


            if (dtVetting.Rows.Count > 0)
            {

                if (dtVetting.Rows[0]["comp_IsGroupCompany"].ToString().ToLower() == "y")
                    objVetting.AffiliateOrganisation = dtVetting.Rows[0]["Comp_Name"].ToString();
                else
                    objVetting.AffiliateOrganisation = dtVetting.Rows[0]["comp_nursinghomename"].ToString();
                /*
                if (!String.IsNullOrEmpty(dtVetting.Rows[0]["comp_IsGroupCompany"].ToString()))
                {
                    if (dtVetting.Rows[0]["comp_IsGroupCompany"].ToString().ToLower() == "y")
                        objVetting.AffiliateOrganisation = dtVetting.Rows[0]["Comp_Name"].ToString();
                    else
                        objVetting.AffiliateOrganisation = dtVetting.Rows[0]["comp_nursinghomename"].ToString();
                }
                else
                {
                    if (!String.IsNullOrEmpty(dtVetting.Rows[0]["comp_nursinghomename"].ToString()))
                    {
                        objVetting.AffiliateOrganisation = dtVetting.Rows[0]["comp_nursinghomename"].ToString();
                    }
                }
                 */
            }

            dtVetting.Clear();


            return View(objVetting);
        }

        //
        // POST: /MyVetting/Create

        [HttpPost]
        [SessionExpireFilter]
        public ActionResult Create(Vetting objVetting)
        {
            #region Check if IsPostback or not.
            objVetting.IsPostBack = 1; //Ispostback true
            #endregion

            
            #region Validation
            int iAge = GetAge(Convert.ToDateTime(objVetting.DateOfBirth));

            if (iAge >= 18)
            {
                ModelState.Remove("Contact2Email");
                ModelState.Remove("Contact2ConfirmEmail");
                ModelState.Remove("Contact2No");
            }
            else if (iAge > 15 && iAge < 18)
            {
                ModelState.Remove("Contact1Email");
                ModelState.Remove("Contact1ConfirmEmail");
                ModelState.Remove("Contact1No");
            }
            #endregion

            try
            {
                int iVettingID = 0;

                #region Validate Date
                //RK:S:20170902:Add validation for Date Of Consent and date Of Birth                                
                int ErrorCount = ValidateDates(Convert.ToDateTime(objVetting.DateofConsent), Convert.ToDateTime(objVetting.DateOfBirth));

                if (ErrorCount == 1)
                    ModelState.AddModelError("DateofConsent", "Please Select Valid Date.");
                if (ErrorCount == 2)
                    ModelState.AddModelError("DateOfBirth", "Please Enter Valid Date Of Birth.");
                if (ErrorCount == 3)
                {
                    ModelState.AddModelError("DateOfBirth", "Please Enter Valid Date Of Birth.");
                    ModelState.AddModelError("DateofConsent", "Please Select Valid Date.");
                }
                //RK:E:20170902:Add validation for Date Of Consent and date Of Birth
                #endregion

                if (ModelState.IsValid)
                {
                    #region Set Garda Vetting Fields.
                    //RK:20170720:[DBC9025-D]-add Nursing Home field.                    
                    int iCompanyId = 0, nhiId = 0, personId = 0;
                    string sEmailAddress = "", sEmail1 = "", sEmail2 = "", Contact1 = "", Contact2 = "";
                    char ofnofixedabode = 'Y', DeclarationofConsent1 = 'Y', DeclarationofConsent2 = 'Y', dateofconsent1 = 'Y';
                    double _prodCost = 0;

                    personId = Convert.ToInt32(Session["personid"].ToString());

                    if (objVetting.NursingHomeId != null)
                    {
                        iCompanyId = Convert.ToInt32(objVetting.NursingHomeId);
                        nhiId = Convert.ToInt32(Session["companyid"].ToString());
                    }
                    else
                    {
                        iCompanyId = Convert.ToInt32(Session["companyid"].ToString());
                        nhiId = Convert.ToInt32(MvcApplication.GetColumnValue("Select isnull(comp_groupcompany,0) comp_groupcompany From Company(Nolock) Where Comp_companyId=" + iCompanyId));

                    }

                    if (objVetting.OfNoFixedAbode == false)
                        ofnofixedabode = 'N';

                    if (objVetting.DeclarationofConsent1 == false)
                        DeclarationofConsent1 = 'N';

                    if (objVetting.DeclarationofConsent2 == false)
                        DeclarationofConsent2 = 'N';

                    if (objVetting.DateofConsentDesc == false)
                        dateofconsent1 = 'N';

                    if (objVetting.Contact1Email != null)
                    {
                        sEmailAddress = objVetting.Contact1Email.ToString();
                        sEmail1 = sEmailAddress;
                        Contact1 = objVetting.Contact1No;
                    }
                    else if (objVetting.Contact2Email != null)
                    {
                        sEmailAddress = objVetting.Contact2Email.ToString();
                        sEmail2 = sEmailAddress;
                        Contact2 = objVetting.Contact2No;
                    }


                    string Line3 = "", Line4 = "", Line5 = "", PostCode = "";
                    string ForeName = "", MiddleName = "", Surname = "";
                    string AppType = "", AffOrg = "";
                    if (objVetting.ForeName != null) ForeName = objVetting.ForeName;
                    if (objVetting.MiddleName != null) MiddleName = objVetting.MiddleName;
                    if (objVetting.Surname != null) Surname = objVetting.Surname;


                    if (objVetting.Line3 != null) Line3 = objVetting.Line3;
                    if (objVetting.Line4 != null) Line4 = objVetting.Line4;
                    if (objVetting.Line5 != null) Line5 = objVetting.Line5;
                    if (objVetting.PostCode != null) PostCode = objVetting.PostCode;
                    if (objVetting.ApplicationType != null) AppType = objVetting.ApplicationType;
                    if (objVetting.AffiliateOrganisation != null) AffOrg = objVetting.AffiliateOrganisation;

                    _prodCost = Convert.ToDouble(MvcApplication.GetProductCost(iCompanyId, ""));

                    #endregion

                    //Add record
                    #region Add Record
                    iVettingID = MvcApplication._InsertVettingRecord(0, iCompanyId, nhiId, personId, AppType, ForeName, MiddleName, Surname, Convert.ToDateTime(objVetting.DateOfBirth),
                        sEmail1, Contact1, sEmail2, Contact2, objVetting.JobTitle, _prodCost, ofnofixedabode, objVetting.Line1, objVetting.Line2, Line3, Line4, Line5, PostCode, AffOrg, DeclarationofConsent1, DeclarationofConsent2,
                       Convert.ToDateTime(objVetting.DateofConsent), dateofconsent1, "");
                    #endregion
                    //Send Confirmation Email                    
                    #region SendConfirmationEmail
                    //RK:20170112:S:Add Affiliate Name in Template.
                    //RK:20170728:Skip Email Confirmation

                    if (iVettingID > 0)
                        SendConfirmationEmail(sEmailAddress, iVettingID, objVetting.ForeName + " " + objVetting.Surname, objVetting.AffiliateOrganisation);
                    #endregion

                    return RedirectToAction("Details", new { companyid = Session["companyid"], personid = Session["personid"] });
                }
                else
                {
                    DataAccess.Generatelog("Garda Vetting Model validates failed");
                    ViewBag.ApplicationType = objVetting.ApplicationType;
                    ViewBag.NursingHomeId = Convert.ToString(objVetting.NursingHomeId);
                    ViewBag.JobTitle = objVetting.JobTitle;
                    return View(objVetting);
                }

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Date Vaidation error:" + ex.Message.ToString());
                return View();
            }
        }

        //
        // GET: /MyVetting/Edit/5
        [SessionExpireFilter]
        public ActionResult Edit(int vettingid)
        {

            //MvcApplication.LogonWebService();
            Vetting objVetting = new Vetting();
            ViewBag.EditRight = "";
            //DataSet ds = DataAccess.Search("gardavetting", "Gard_GardaVettingID='" + vettingid + "'");
            DataTable dt = MvcApplication.GetDataTable("Select * from gardavetting(Nolock) Where Gard_GardaVettingID='" + vettingid + "'");

            if (dt.Rows.Count > 0)
            {

                ViewBag.applicationtype = dt.Rows[0]["Gard_applicationtype"].ToString();
                ViewBag.Status = dt.Rows[0]["Gard_status"].ToString();
                TempData["backurl"] = Request.UrlReferrer.ToString();
                objVetting.GardaVettingID = Convert.ToInt32(dt.Rows[0]["Gard_GardaVettingID"].ToString());
                objVetting.ApplicationType = dt.Rows[0]["Gard_applicationtype"].ToString();

                objVetting.CompanyID = Convert.ToInt32(dt.Rows[0]["Gard_company"].ToString());
                objVetting.PersonID = Convert.ToInt32(dt.Rows[0]["Gard_person"].ToString());
                objVetting.PersonName = dt.Rows[0]["Gard_name"].ToString();
                objVetting.ForeName = dt.Rows[0]["Gard_firstname"].ToString();
                //MNP
                //string strMiddleName = Convert.ToString(dt.Rows[0]["Gard_middlename"]);

                //if (strMiddleName == "0") 
                //    strMiddleName = String.Empty;
                //objVetting.MiddleName = strMiddleName;

                objVetting.MiddleName = Convert.ToString(dt.Rows[0]["Gard_middlename"]);

                objVetting.Surname = dt.Rows[0]["Gard_surname"].ToString();
                objVetting.Status = dt.Rows[0]["Gard_status"].ToString();

                if (!String.IsNullOrEmpty(dt.Rows[0]["Gard_dateofbirth"].ToString()))
                {
                    objVetting.DateOfBirth = Convert.ToDateTime(dt.Rows[0]["Gard_dateofbirth"].ToString()).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    // objVetting.DateOfBirth = Convert.ToDateTime(dt.Rows[0]["Gard_dateofbirth"].ToString());
                }

                objVetting.Contact1Email = dt.Rows[0]["Gard_Email"].ToString();
                objVetting.Contact1ConfirmEmail = dt.Rows[0]["Gard_ConfirmEmail"].ToString();
                objVetting.Contact1No = dt.Rows[0]["Gard_ContactNumber"].ToString();
                objVetting.Contact2Email = dt.Rows[0]["Gard_ParentEmail"].ToString();
                objVetting.Contact2ConfirmEmail = dt.Rows[0]["Gard_ConfirmEmail2"].ToString();
                objVetting.Contact2No = dt.Rows[0]["Gard_ParentContactNo"].ToString();
                ViewBag.JobTitle = dt.Rows[0]["Gard_JobTitle"].ToString();
                objVetting.JobTitle = dt.Rows[0]["Gard_JobTitle"].ToString();
                //VS



                //VS


                DataTable dts = MvcApplication.GetDataTable("select dbo.GetTrans('gard_vettingInvitationIssue',gard_vettingInvitationIssue) as gard_vettingInvitationIssue from Gardavetting where Gard_GardaVettingID = '" + vettingid + "'");
                objVetting.vettingInvitationIssue = dts.Rows[0]["gard_vettingInvitationIssue"].ToString().Replace("\r\n", Environment.NewLine);
                //VS




                //RK:20170720:[DBC9025-D]-add Nursing Home field.
                if (dt.Rows[0]["Gard_NursingHome"].ToString() != "0")
                {
                    objVetting.NursingHomeId = dt.Rows[0]["Gard_company"].ToString();
                    ViewBag.NursingHomeId = dt.Rows[0]["Gard_company"].ToString();
                }

                if (dt.Rows[0]["Gard_Ofnofixedabode"].ToString() != null)
                {
                    if (dt.Rows[0]["Gard_Ofnofixedabode"].ToString().ToLower() == "y")
                    {
                        objVetting.OfNoFixedAbode = true;
                    }
                    else
                    {
                        objVetting.OfNoFixedAbode = false;
                    }
                }
                else
                {
                    objVetting.OfNoFixedAbode = false;
                }

                objVetting.Line1 = dt.Rows[0]["Gard_line1"].ToString();
                objVetting.Line2 = dt.Rows[0]["Gard_line2"].ToString();
                objVetting.Line3 = dt.Rows[0]["Gard_line3"].ToString();
                objVetting.Line4 = dt.Rows[0]["Gard_line4"].ToString();
                objVetting.Line5 = dt.Rows[0]["Gard_line5"].ToString();
                objVetting.PostCode = dt.Rows[0]["Gard_postcode"].ToString();
                objVetting.AffiliateOrganisation = dt.Rows[0]["Gard_affiliateorganisation"].ToString();
                objVetting.Contact1No = dt.Rows[0]["Gard_ContactNumber"].ToString();
                objVetting.Contact1No = dt.Rows[0]["Gard_ContactNumber"].ToString();
                objVetting.RefNo = dt.Rows[0]["Gard_refno"].ToString();
                if (dt.Rows[0]["Gard_declarationofconsent1"].ToString() != null)
                {
                    if (dt.Rows[0]["Gard_declarationofconsent1"].ToString().ToLower() == "y")
                    {
                        objVetting.DeclarationofConsent1 = true;
                    }
                    else
                    {
                        objVetting.DeclarationofConsent1 = false;
                    }
                }
                else
                {
                    objVetting.DeclarationofConsent1 = false;
                }

                if (dt.Rows[0]["Gard_declarationofconsent2"].ToString() != null)
                {
                    if (dt.Rows[0]["Gard_declarationofconsent2"].ToString().ToLower() == "y")
                    {
                        objVetting.DeclarationofConsent2 = true;
                    }
                    else
                    {
                        objVetting.DeclarationofConsent2 = false;
                    }
                }
                else
                {
                    objVetting.DeclarationofConsent2 = false;
                }

                if (!String.IsNullOrEmpty(dt.Rows[0]["Gard_dateofconsent"].ToString()))
                {

                    objVetting.DateofConsent = Convert.ToDateTime(dt.Rows[0]["Gard_dateofconsent"].ToString()).ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }

                if (dt.Rows[0]["Gard_dateofconsent1"].ToString() != null)
                {
                    if (dt.Rows[0]["Gard_dateofconsent1"].ToString().ToLower() == "y")
                    {
                        objVetting.DateofConsentDesc = true;
                    }
                    else
                    {
                        objVetting.DateofConsentDesc = false;
                    }
                }
                else
                {
                    objVetting.DateofConsentDesc = false;
                }
                //RK:20170207:NHI Ref No.
                objVetting.NHIRef = Convert.ToString(dt.Rows[0]["Gard_NHIRefNo"]);

                //gard_status='LinkwithApplicant' and datediff(dd,isnull(gard_LinkWithAppDate,GETDATE()),GETDATE())=30
                if (dt.Rows[0]["Gard_status"].ToString().ToLower() == "invitationexpired")
                    @ViewBag.EditRight = "Yes";
            }
            //VS
            if (objVetting.Status == "ReturnedError")
            {
                string strSession = objVetting.Status;
                TempData["Status"] = strSession;
            }
            //VS

            return View(objVetting);
        }


        // POST: /MyVetting/Edit/5
        [HttpPost]
        [SessionExpireFilter]
        public ActionResult Edit(Vetting objVetting, FormCollection collection, string actionType)
        {
            ////vs
            //TempData["CurrentUrl"] = Request.Url.ToString();
            ////VS
            int _vettingId = Convert.ToInt32(Request.QueryString["vettingid"].ToString());
            //MvcApplication.LogonWebService();
            try
            {
                #region validations
                int iAge = GetAge(Convert.ToDateTime(objVetting.DateOfBirth));

                if (iAge >= 18)
                {
                    ModelState.Remove("Contact2Email");
                    ModelState.Remove("Contact2ConfirmEmail");
                    ModelState.Remove("Contact2No");
                }
                else if (iAge > 15 && iAge < 18) //else if (iAge > 16 && iAge < 18)
                {
                    ModelState.Remove("Contact1Email");
                    ModelState.Remove("Contact1ConfirmEmail");
                    ModelState.Remove("Contact1No");
                }

                //RK:S:20170902:Add validation for Date Of Consent and date Of Birth
                //Convert DateofConsent, DateOfBirt data type to string by gaurav, 05-09-2020
                int ErrorCount = ValidateDates(Convert.ToDateTime(objVetting.DateofConsent), Convert.ToDateTime(objVetting.DateOfBirth));

                if (ErrorCount == 1)
                    ModelState.AddModelError("DateofConsent", "Please Select Valid Date.");
                if (ErrorCount == 2)
                    ModelState.AddModelError("DateOfBirth", "Please Enter Valid Date Of Birth.");
                if (ErrorCount == 3)
                {
                    ModelState.AddModelError("DateOfBirth", "Please Enter Valid Date Of Birth.");
                    ModelState.AddModelError("DateofConsent", "Please Select Valid Date.");
                }
                //RK:S:20170902:Add validation for Date Of Consent and date Of Birth
                #endregion

                if (ModelState.IsValid)
                {

                    #region Declaration
                    //RK:20170720:[DBC9025-D]-add Nursing Home field.
                    int iCompanyId = 0, nhiId = 0, personId = 0;
                    string sEmailAddress = "", sEmail1 = "", sEmail2 = "", Contact1 = "", Contact2 = "";
                    string Line3 = "", Line4 = "", Line5 = "", PostCode = "", _actionType = "";
                    char ofnofixedabode = 'Y', DeclarationofConsent1 = 'Y', DeclarationofConsent2 = 'Y', dateofconsent1 = 'Y';
                    double _amounttopaid = 0;
                    #endregion

                    #region Get column Values and Validations
                    _amounttopaid = GetProductAmount(Convert.ToInt32(Session["companyid"]), _vettingId);

                    //RK:20170720:[DBC9025-D]-add Nursing Home field.
                    if (!string.IsNullOrEmpty(objVetting.NursingHomeId))
                    {
                        iCompanyId = Convert.ToInt32(objVetting.NursingHomeId);
                        nhiId = Convert.ToInt32(Session["companyid"].ToString());
                    }
                    else
                    {
                        iCompanyId = Convert.ToInt32(Session["companyid"].ToString());
                        nhiId = Convert.ToInt32(MvcApplication.GetColumnValue("Select isnull(comp_groupcompany,0) comp_groupcompany From Company(Nolock) Where Comp_companyId=" + iCompanyId));

                    }
                    //end

                    if (objVetting.OfNoFixedAbode == false)
                        ofnofixedabode = 'N';

                    if (objVetting.DeclarationofConsent1 == false)
                        DeclarationofConsent1 = 'N';

                    if (objVetting.DeclarationofConsent2 == false)
                        DeclarationofConsent2 = 'N';

                    if (objVetting.DateofConsentDesc == false)
                        dateofconsent1 = 'N';

                    if (objVetting.Contact1Email != null)
                    {
                        sEmailAddress = objVetting.Contact1Email.ToString();
                        sEmail1 = sEmailAddress;
                        Contact1 = objVetting.Contact1No;
                    }
                    else if (objVetting.Contact2Email != null)
                    {
                        sEmailAddress = objVetting.Contact2Email.ToString();
                        sEmail2 = sEmailAddress;
                        Contact2 = objVetting.Contact2No;
                    }

                    if (objVetting.Line3 != null) Line3 = objVetting.Line3;
                    if (objVetting.Line4 != null) Line4 = objVetting.Line4;
                    if (objVetting.Line5 != null) Line5 = objVetting.Line5;
                    if (objVetting.PostCode != null) PostCode = objVetting.PostCode;

                    if (objVetting.PersonID != null) personId = objVetting.PersonID;

                    if (actionType.ToLower() == "submit to nhi")
                        _actionType = "SubmittedtoNHI"; ////If action type submit to nhi ,update status and date of opene.

                    #endregion

                    #region Resend confirmation email
                    if (actionType.ToLower() == "resend confirmation email")
                    {
                        string _email = "";
                        if (objVetting.Contact1Email != null)
                            _email = objVetting.Contact1Email.ToString();
                        else if (objVetting.Contact2Email != null)
                            _email = objVetting.Contact2Email.ToString();
                        //_vettingId = 4202;
                        //sEmailAddress = "";
                        SendConfirmationEmail(sEmailAddress, _vettingId, objVetting.ForeName + " " + objVetting.Surname, objVetting.AffiliateOrganisation);
                    }
                    #endregion

                    #region Update vetting record
                    _vettingId = MvcApplication._InsertVettingRecord(_vettingId, iCompanyId, nhiId, personId, objVetting.ApplicationType, objVetting.ForeName, objVetting.MiddleName,
                        objVetting.Surname, Convert.ToDateTime(objVetting.DateOfBirth), sEmail1, Contact1, sEmail2, Contact2, objVetting.JobTitle, _amounttopaid, ofnofixedabode,
                        objVetting.Line1, objVetting.Line2, Line3, Line4, Line5, PostCode, objVetting.AffiliateOrganisation, DeclarationofConsent1, DeclarationofConsent2,
                       Convert.ToDateTime(objVetting.DateofConsent), dateofconsent1, _actionType);
                    #endregion

                    return RedirectToAction("Details", new { companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
                }
                else
                {
                    ViewBag.Status = objVetting.Status;
                    ViewBag.JobTitle = objVetting.JobTitle;
                    ViewBag.ApplicationType = objVetting.ApplicationType;

                    if (objVetting.Status.ToLower() != "invitation expired")
                        ViewBag.EditRight = "";

                    return View(objVetting);
                }
                // TODO: Add update logic here
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Vetting Update " + ex.InnerException);
                return View(objVetting);
            }
        }

        //
        // GET: /MyVetting/Delete/5
        [SessionExpireFilter]
        public ActionResult Delete(int id)
        {
            return View();
        }

        //
        // POST: /MyVetting/Delete/5

        [HttpPost]
        [SessionExpireFilter]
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

        public bool SendConfirmationEmail(string sEmailAddress, int iVettingID, string sApplicantName, string AffiliateName)
        {
            //MvcApplication.LogonWebService();
            bool isDelivered = false;
            int iCompanyiD = Convert.ToInt32(Session["companyid"].ToString());
            int iPersonID = Convert.ToInt32(Session["personid"].ToString());
            string sEmailTemplate = "";
            string sSubject = "";
            string sServerName = "";

            //DataSet dsServer = DataAccess.getDataWithFieldList("custom_captions", "capt_code='ConfirmEmailLink' and capt_familytype ='Tags'", "capt_code, capt_us,capt_uk", "");
            //if (dsServer.Tables.Count > 0)
            //{
            //    sServerName = dsServer.Tables[0].Rows[0]["us"].ToString();
            //}

            sServerName = MvcApplication.GetColumnValue(" Select ISNULL(capt_uk,'') From custom_captions(Nolock) Where capt_code='ConfirmEmailLink' and capt_familytype ='Tags'");

            //RK:28FEB2018: Modify transaltion entry 
            //string sURL = "<a href='http://" + sServerName + "/Nursing Home/MyVetting/ConfirmEmail?vettingid=" + iVettingID.ToString() + "&flag=0'>Confirm</a>";
            string sURL = "<a href='" + sServerName + "/MyVetting/ConfirmEmail?vettingid=" + iVettingID.ToString() + "&flag=0'>Confirm</a>";

            MyNursingHomesController objNursingHome = new MyNursingHomesController();
            objNursingHome.GetEmailTemplate("ConfirmEmailAddress", ref sEmailTemplate, ref sSubject);
            sEmailTemplate = sEmailTemplate.Replace("#PersonName#", sApplicantName);
            sEmailTemplate = sEmailTemplate.Replace("#EmailConfirmationLink#", sURL);
            //RK:20170112:S:Add Affiliate Name in Template.
            sEmailTemplate = sEmailTemplate.Replace("#Affiliatenursinghomename#", AffiliateName);
            //RK:20170112:E:Add Affiliate Name in Template.
            objNursingHome.SendEmail(sEmailAddress, "vetting", sEmailTemplate, sSubject, iCompanyiD, iPersonID, iVettingID);

            return isDelivered;
        }

        [AllowAnonymous]
        public ActionResult ConfirmEmail(int Vettingid, int flag)
        {
            try
            {
                var sEmailTemplate = "";
                string sSubject = "";
                string sEmailAddress = "";
                string Message = "";

                int Result = MvcApplication.UpdateGardaVettingRecord(Vettingid, flag, "", "");
               
               
                if (Result == 1)
                {
                    TempData["SignUpMessage"] = "Online Application Completed.";
                }
                else if (Result == 2)

                {
                    //VS
                    string strSQL = "select Gard_Person,* from GardaVetting where Gard_GardaVettingID = " + Vettingid;
                    string strPassword = MvcApplication.GetColumnValue(strSQL);
                    int iPersonID = Convert.ToInt32(strPassword);
                    MyNursingHomesController objNursingHome = new MyNursingHomesController();

                    objNursingHome.GetEmailNotification("AcknowledgeofEmailConfirmation", ref sEmailTemplate, ref sSubject);
                    string _query = "select Comp_Name,Pers_FirstName,Pers_LastName,* from GardaVetting inner join Company on  Company.Comp_CompanyId = GardaVetting.Gard_Company inner join Person on Person.Pers_PersonId = GardaVetting.Gard_Person where Gard_GardaVettingID =" + Vettingid;


                    DataTable dtTemplate = MvcApplication.GetDataTable(_query);
                    DataTableReader reader = dtTemplate.CreateDataReader();
                    IEnumerator enumerator = reader.GetEnumerator();

                    while (enumerator.MoveNext())
                    {
                        DbDataRecord dataRecord = (DbDataRecord)enumerator.Current;
                        for (int i = 0; i < dataRecord.FieldCount; i++)
                        {
                            string fieldName = dataRecord.GetName(i).ToString();
                            string fieldValue = dataRecord.GetValue(i).ToString();
                            if (!string.IsNullOrEmpty(fieldValue))
                            {
                                string pattren = "#" + fieldName + "#";
                                sEmailTemplate = Regex.Replace(sEmailTemplate, pattren, fieldValue, RegexOptions.IgnoreCase);
                            }
                            else
                            {
                                Message = "No data found";
                            }
                        }

                    }
                    int iCompanyiD = Convert.ToInt32(dtTemplate.Rows[0]["Gard_Company"]);
                    sEmailAddress = "select Emai_EmailAddress,Emai_EmailId, ELink_EmailId,*From EmailLink left join Email on ELink_EmailId =Emai_EmailId ";
                    sEmailAddress += " left join GardaVetting on Gard_Person = ELink_RecordID";
                    sEmailAddress += " Where ELink_RecordID=" + iPersonID;
                    sEmailAddress += " and elink_entityid= 13 and  Gard_GardaVettingID=" + Vettingid;//added by gaurav 30-11-2020 add elink_entityid= 13 condition
                    sEmailAddress += " and ELink_Deleted is null";
                    DataTable dt = MvcApplication.GetDataTable(sEmailAddress);
                    sEmailAddress = dt.Rows[0]["Emai_EmailAddress"].ToString();
                    objNursingHome.SendEmail(sEmailAddress, "vetting", sEmailTemplate, sSubject, iCompanyiD, iPersonID, Vettingid);
                    //VS
                    TempData["SignUpMessage"] = "Your email address for your Vetting application has been confirmed.";

                }
                else if (Result == 0)
                {
                    
                    TempData["SignUpMessage"] = "Your email address has already been confirmed.";
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return View();
        }

        [SessionExpireFilter]
        public ActionResult DownloadVettingDisclosure(int vettingid)
        {
            MyPaymentsController objPayment = new MyPaymentsController();

            string sFilePath = objPayment.GetLibraryPath();
            string sVettingID = vettingid.ToString();

            DataTable dt = MvcApplication.GetLibraryPath(" and libr_gardavettingid='" + vettingid + "'");
            if (dt.Rows.Count > 0)
            {
                if (!String.IsNullOrEmpty(dt.Rows[0]["libr_filepath"].ToString()))
                    sFilePath += dt.Rows[0]["libr_filepath"].ToString() + "\\" + dt.Rows[0]["libr_filename"].ToString();

            }
            else
            {
                TempData["DownLoadMessage"] = "Unable To Download Disclosure Document.";
                return RedirectToAction("Details", new { vettingid = sVettingID, companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
            }
            //VS
            string FileName = "";
            string[] separators = { "_", " " };
            //string value = "E_CRM Library_Library_Discolsed Processed_NHI00-9765-G987";
            string[] words = sFilePath.Split(separators, StringSplitOptions.RemoveEmptyEntries);


            if (sFilePath.Length > 1)
            {

                FileName = words[6];


            }
            string CurrentFileName = FileName;
            //VS
            // string CurrentFileName = sFilePath;
            string strFileName = dt.Rows[0]["libr_filename"].ToString();

            string contentType = string.Empty;
            if (CurrentFileName.Contains(".pdf"))
                contentType = "application/pdf";
            else if (CurrentFileName.Contains(".docx"))
                contentType = "application/docx";

            //Clear Data Table
            dt.Clear();

            return File(CurrentFileName, contentType, strFileName);
        }

        [HttpGet]
        [SessionExpireFilter]
        public ActionResult MakeApplicantPayment(int vettingid)
        {
            //MvcApplication.LogonWebService();
            if (ModelState.IsValid)
            {
                #region Assign value.
                string sVetting_Ids = "";

                if (vettingid != 0)
                {
                    Session["sVetting_Ids"] = null;
                }
                else
                {
                    if (Session["sVetting_Ids"] != null)
                        sVetting_Ids = Session["sVetting_Ids"].ToString();
                }

                int iCompanyID = 0;
                int iPersonID = 0;
                string sCompanyName = "";
                string sPersonName = "";
                string sGardStatus = "";
                bool IsMember = false;
                int iQty = 1;
                double ProductPrice = 0.0;
                #endregion

                //DataSet dsApplication = DataAccess.Search("gardavetting", "Gard_GardaVettingID='" + vettingid + "'");

                DataTable dtVetting = MvcApplication.GetDataTable("Select Gard_status,Gard_Company,Gard_person From Gardavetting(Nolock) Where Gard_GardaVettingID= '" + vettingid + "'");

                if (dtVetting.Rows.Count > 0)
                {

                    sGardStatus = dtVetting.Rows[0]["Gard_status"].ToString();

                    //RK:20170719:[DBC925-D] Merged Payment and Download coulmns.
                    if (sGardStatus.ToLower() == "nvbcompleted")
                    {
                        #region Download Confirm
                        MyPaymentsController objPayment = new MyPaymentsController();

                        //File Path (enrtry added in Custom_SysParams table with parm_Name = 'DocStore' 
                        string sFilePath = objPayment.GetLibraryPath();

                        string sVettingID = vettingid.ToString();
                        //Pass where clause 
                        DataTable dtlibrary = MvcApplication.GetLibraryPath(" and libr_gardavettingid='" + vettingid + "'");

                        if (dtlibrary.Rows.Count > 0)
                        {
                            if (!String.IsNullOrEmpty(dtlibrary.Rows[0]["libr_filepath"].ToString()))
                                sFilePath += dtlibrary.Rows[0]["libr_filepath"].ToString() + "\\" + dtlibrary.Rows[0]["libr_filename"].ToString();
                        }
                        else
                        {
                            TempData["DownLoadMessage"] = "Unable To Download Disclosure Document.";
                            return RedirectToAction("Details", new { vettingid = sVettingID, companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
                        }


                        string CurrentFileName = sFilePath;
                        string strFileName = dtlibrary.Rows[0]["libr_filename"].ToString();

                        string contentType = string.Empty;

                        if (CurrentFileName.Contains(".pdf"))
                        {
                            contentType = "application/pdf";
                        }

                        else if (CurrentFileName.Contains(".docx"))
                        {
                            contentType = "application/docx";
                        }

                        dtlibrary.Clear();


                        return File(CurrentFileName, contentType, strFileName);


                        #endregion
                    }
                    else if (sGardStatus.ToLower() == "paymentcompleted" || sGardStatus.ToLower() == "returnederror")
                    {
                        #region Submit To NHI
                        int id = MvcApplication.UpdateGardaVettingRecord(Convert.ToInt32(vettingid), 0, "SubmittedtoNHI", "updt");
                        return RedirectToAction("Details", new { vettingid = vettingid, companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
                        #endregion
                    }
                    else if (sGardStatus.ToLower() == "emailconfirmed" || sVetting_Ids != "")
                    {
                        #region Get Id
                        iCompanyID = Convert.ToInt32(dtVetting.Rows[0]["Gard_Company"].ToString());
                        iPersonID = Convert.ToInt32(dtVetting.Rows[0]["Gard_person"].ToString());
                        #endregion
                    }

                    dtVetting.Clear();
                }

                //Payment
                if (sGardStatus.ToLower() == "emailconfirmed" || sVetting_Ids != "")
                {
                    #region Create Payment

                    #region Create Payment Object and get Session values
                    Payments objPayment = new Payments();

                    if (sVetting_Ids != "")
                    {
                        if (Session["Companyid"] != null)
                            iCompanyID = Convert.ToInt32(Session["Companyid"]);
                        if (Session["Personid"] != null)
                            iPersonID = Convert.ToInt32(Session["Personid"]);

                        sGardStatus = "Email Confirmed";
                    }
                    #endregion

                    #region Company and Person data
                    //DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + objPayment.CompanyID + "'", "comp_membershipstatus,comp_companyid,comp_IsGroupCompany,comp_name", "");
                    DataTable _dtTable = new DataTable();
                    string _query = "";
                    _query = "Select comp_membershipstatus,comp_companyid,comp_IsGroupCompany,comp_name From Company(Nolock) Where comp_companyid =" + iCompanyID;
                    _dtTable = MvcApplication.GetDataTable(_query);


                    if (_dtTable.Rows.Count > 0)
                    {

                        if (!String.IsNullOrEmpty(_dtTable.Rows[0]["comp_membershipstatus"].ToString()))
                        {
                            if (_dtTable.Rows[0]["Comp_membershipstatus"].ToString().ToLower() == "member")
                            {
                                IsMember = true;
                            }
                        }

                        sCompanyName = _dtTable.Rows[0]["Comp_name"].ToString();
                    }

                    _dtTable.Clear();
                    _query = "";

                    //DataSet dsPerson = DataAccess.getDataWithFieldList("Person", "pers_personid = '" + iPersonID + "'", "pers_personid,pers_firstname, pers_lastname", "");
                    //GT PIBHO - 23 MARCH 2018 - B - CHANGE SQL QUERY TO GET PERSON DATA.
                    //_query = "Select pers_personid,pers_firstname, pers_lastname From Person(Nolock) Where pers_personid = " + iPersonID;

                    _query = "Select Pers_FirstName,Pers_LastName,addr_Address1,addr_Address2,Addr_Address3,Addr_Address4,";
                    _query += "Addr_Address5,Addr_City,Addr_Country,Addr_PostCode,addr_state From VGetPersonDetails(Nolock)";
                    _query += " where pers_personid = " + iPersonID;
                    _dtTable = MvcApplication.GetDataTable(_query);

                    if (_dtTable.Rows.Count > 0)
                    {
                        sPersonName = _dtTable.Rows[0]["Pers_firstname"].ToString() + " " + _dtTable.Rows[0]["Pers_lastname"].ToString();
                        objPayment.FirstName = _dtTable.Rows[0]["Pers_firstname"].ToString();
                        objPayment.LastName = _dtTable.Rows[0]["Pers_lastname"].ToString();
                        objPayment.paymAddress1 = _dtTable.Rows[0]["addr_Address1"].ToString();
                        objPayment.paymAddress2 = _dtTable.Rows[0]["addr_Address2"].ToString();
                        objPayment.paymAddress3 = _dtTable.Rows[0]["addr_Address3"].ToString();
                        objPayment.paymAddress4 = _dtTable.Rows[0]["addr_Address4"].ToString();
                        objPayment.paymAddress5 = _dtTable.Rows[0]["addr_Address5"].ToString();
                        objPayment.paymCity = _dtTable.Rows[0]["Addr_City"].ToString();
                        ViewBag.CountryCode = _dtTable.Rows[0]["Addr_Country"].ToString();
                        objPayment.paymPostCode = _dtTable.Rows[0]["Addr_PostCode"].ToString();
                        objPayment.paymState = _dtTable.Rows[0]["Addr_State"].ToString();

                    }
                    //GT PIBHO - 23 MARCH 2018 - E - CHANGE SQL QUERY TO GET PERSON DATA.

                    _dtTable.Clear();
                    _query = "";
                    #endregion

                    #region Old Code
                    /*
                    objPayment.Currency = "EUR";
                    objPayment.CurrencyID = DataAccess.GetIDValue("currency", "curr_symbol='EUR'", "curr_currencyid", "currencyid");
                    objPayment.PricingList = "Default";
                    objPayment.PricingListID = DataAccess.GetIDValue("PricingList", "prli_name = 'Default'", "PrLi_PricingListID", "PricingListID");

                    //RK:14Sept2017:Product Code.
                    if (IsMember == true)
                    {                        //objPayment.ProductName = "Garda Vetting Members Rate";
                        objPayment.ProductID = DataAccess.GetIDValue("NewProduct", "prod_code= 'GVMEMBER'", "prod_productid", "productid");
                    }
                    else if (IsMember == false)
                    {
                        //objPayment.ProductName = "Garda Vetting Non-Members Rate";
                        objPayment.ProductID = DataAccess.GetIDValue("NewProduct", "prod_code = 'GVNONMEMBER'", "prod_productid", "productid");
                    }

                    objPayment.ProductName = DataAccess.GetFieldValue("NewProduct", "prod_productid= '" + objPayment.ProductID + "'", "prod_productid,prod_name", "name");
                    objPayment.UOM = "EACH";
                    objPayment.UOMID = DataAccess.GetIDValue("UOM", "uom_description = 'EACH'", "UOM_UOMID", "UOMID");



                    

                   
                                        double VettingPrice = 0.0d, VAT = 0.0d, AmountTax = 0.0d;
                                        string TaxCode = "";

                                        if (vettingid != 0)
                                        {
                                            VettingPrice = GetVettingCost(vettingid, "default", ref AmountTax, ref VAT, ref TaxCode);
                                            VettingPrice = Math.Round(VettingPrice + AmountTax);

                                            _VettingCost = _GetVettingCost(vettingid, "default", IsMember);
                                        }

                                        if (sVetting_Ids != "")
                                        {
                                            iQty = sVetting_Ids.Split(',').Length;
                                            string[] sValue = sVetting_Ids.Split(',');


                                            for (int i = 0; i < iQty; i++)
                                            {
                                                double dCost = 0.0d;
                                                dCost = GetVettingCost(Convert.ToInt32(sValue[i]), "default", ref AmountTax, ref VAT, ref TaxCode);
                                                VettingPrice = VettingPrice + Math.Round(dCost + AmountTax);

                                                _VettingCost += _GetVettingCost(Convert.ToInt32(sValue[i]), "default", IsMember);
                                                //vettingid = Convert.ToInt32(sValue[i]);
                                            }

                                        }
                                        */
                    #endregion

                    #region Calculate Vetting Cost
                    double _VettingCost = 0.0d;

                    if (vettingid != 0)
                        _VettingCost = _GetVettingCost(vettingid, "default", IsMember);


                    if (sVetting_Ids != "")
                    {
                        iQty = sVetting_Ids.Split(',').Length;
                        string[] sValue = sVetting_Ids.Split(',');

                        for (int i = 0; i < iQty; i++)
                        {
                            _VettingCost += _GetVettingCost(Convert.ToInt32(sValue[i]), "default", IsMember);
                        }
                    }
                    #endregion

                    #region Set values to Payment Object
                    objPayment.CompanyID = iCompanyID;
                    objPayment.CompanyName = sCompanyName;
                    objPayment.PersonID = iPersonID;

                    objPayment.PersonName = sPersonName;
                    objPayment.Quantity = iQty;
                    objPayment.QuotedPrice = _VettingCost;
                    objPayment.ListPrice = _VettingCost;
                    objPayment.TotalQuotedPrice = _VettingCost;


                    //RK:20170213:S:Update garda Vetting Description.                    
                    if (sVetting_Ids != "")
                        objPayment.Description = GardaVettingDescription(0);
                    else
                        objPayment.Description = GardaVettingDescription(vettingid);
                    //RK:20170213:E:Update garda Vetting Description.
                    #endregion

                    return View("../MyPayments/Create", objPayment);
                    #endregion
                }

            }
            else
            {
                return View();
            }

            using (var client = new WebClient()) //this is to open new webclient with specifice file
            {
                string sTemplatePath = HostingEnvironment.MapPath(@"~/Templates/Direct Debit Mandate Form.doc");
                var buffer = client.DownloadData(sTemplatePath);
                string sFileName = "Direct Debit Form_ " + DateTime.Now.ToString("yyyyMMddHHmmss") + ".doc";
                return File(buffer, "application/msword", sFileName);
            }
        }

        [HttpPost]
        [SessionExpireFilter]
        public ActionResult MakeApplicantPayment(int vettingid, Payments objPayment)
        {
            try
            {
                //MvcApplication.LogonWebService();
                #region Global Declaration.
                int iPaymentID = 0, iSalesOrderID = 0, TransactionStatus = 0, CompId = 0;
                int ErrorCount = 0;
                string sPaymAddress = "", sSalesOrderRefNo = "", CaptPaymentMode = "";
                string sVetting_Ids = "";
                bool IsTransactionCompleted = false;
                TempData["PaymentStatus"] = null;

                #endregion

                #region remove Validation
                ModelState.Remove("Currency");
                ModelState.Remove("PricingList");
                ModelState.Remove("ProductName");
                ModelState.Remove("UOM");
                #endregion

                if (ModelState.IsValid)
                {

                    CaptPaymentMode = objPayment.PaymentMode;
                    string OrderStatus = "", nhiId = "";
                    if (Session["sVetting_Ids"] != null)
                        sVetting_Ids = Session["sVetting_Ids"].ToString();


                    if (vettingid > 0 || sVetting_Ids != "")
                    {
                        //Get Nursing Home Id if Exists.
                        nhiId = MvcApplication.GetColumnValue("Select ISNULL(gard_company,0)gard_company From GardaVetting(Nolock) Where Gard_GardaVettingID=" + vettingid);

                        #region Payment Declaration.
                        string paymentStatus = "", TransactionKey = "", SecurityKey = "", VendorTxCode = "", StatusDetail = "";
                        #endregion

                        //1. Payment Process.
                        if (objPayment.PaymentMode.ToString().ToLower() == "paybycard")
                        {
                            //If Payment mode is Pay By Card then set 1.
                            TransactionStatus = 1;
                            CaptPaymentMode = "Card Payment";
                            //RK:29Nov2017:Order status should be Unprocessed for all Payment Method.
                            //OrderStatus = "Processed";

                            #region Merge Address
                            sPaymAddress = objPayment.paymAddress1 + " " + objPayment.paymAddress2 + " " + objPayment.paymAddress3 + " " + objPayment.paymAddress4 + " " + objPayment.paymAddress5;
                            #endregion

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
                                //TempData["PaymentStatus"] = "Payment process has been successfully completed. Thank you !";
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
                        if ((IsTransactionCompleted == false && TransactionStatus == 0) || (objPayment.PaymentMode.ToString().ToLower() == "paybycard" && IsTransactionCompleted == true))
                        {

                            //RK:20170209:S:Generate Garda Vetting Description for Payment,Opportunity,Sales Order and their items.
                            #region Generate Garda Vetting Description.
                            string _Description = ""; //GardaVettingDescription(vettingid);

                            if (sVetting_Ids != "") //Bulk Payment
                                _Description = objPayment.Description;
                            else
                                _Description = GardaVettingDescription(vettingid);
                            #endregion
                            //RK:20170209:S:Generate Garda Vetting Description for Payment,Opportunity,Sales Order and their items.

                            //2. Create a Payment Enrtry.
                            #region Create Payment

                            //Get Company Id.
                            if (nhiId == "") nhiId = "0";
                            CompId = nhiId == "0" ? objPayment.CompanyID : Convert.ToInt32(nhiId);

                            int _Status = MvcApplication.SagePayProcess("gv", vettingid, CompId, objPayment.PersonID, _Description, objPayment.Quantity, objPayment.QuotedPrice,
                                objPayment.PaymentMode.ToString(), sPaymAddress, paymentStatus, TransactionKey, SecurityKey, VendorTxCode, sVetting_Ids, "");

                            /* Order Confirmation Email */
                            bool isSuccess = OrderConfirmationEmail("gv", objPayment.CompanyID, objPayment.PersonID, objPayment.PaymentMode.ToString(), objPayment.Description, objPayment.CardType, objPayment.ListPrice);

                            #endregion

                            //Clear Session 
                            //Session["sVetting_Ids"] = null;
                            Session.Remove("sVetting_Ids");

                        }
                        else
                            ErrorCount++;
                    }
                    else
                        ErrorCount++;
                }
                else
                    ErrorCount++;

                if (ErrorCount > 0)
                {
                    @ViewBag.PaymentMethod = "Paybycard";
                    Session["sVetting_Ids"] = sVetting_Ids;
                    // return View(objPayment);
                    return View("../MyPayments/Create", objPayment);
                }


                return RedirectToAction("Details", new { companyid = Session["companyid"], personid = Session["personid"] });
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int GetAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;

            var a = (today.Year * 100 + today.Month) * 100 + today.Day;
            var b = (dateOfBirth.Year * 100 + dateOfBirth.Month) * 100 + dateOfBirth.Day;

            return (a - b) / 10000;
        }

        /// <summary>
        /// Get defined Product cost based on Member/non Member.
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <returns>ProductCost</returns>
        public double GetProductAmount(int CompanyId, int VettingId)
        {
            double ProductCost = 0.0d;
            bool IsMember = false;
            string Membershipstatus = "";
            try
            {
                Membershipstatus = MvcApplication.GetColumnValue(" Select comp_membershipstatus From Company(Nolock) Where comp_companyid =" + CompanyId);

                if (Membershipstatus != "")
                    if (Membershipstatus.ToLower() == "member")
                        IsMember = true;

                ProductCost = _GetVettingCost(VettingId, "default", IsMember);

                /*
                int CurrencyID = 0, PricingListID = 0, ProductFamilyID = 0, ProductID = 0, UOMID = 0;
                //string ProductName = "Garda Vetting Non-Members Rate";
                string ProdCode = "GVNONMEMBER";

                //Check whether it's member or non meber.
                DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + CompanyId + "'", "comp_membershipstatus,comp_companyid,comp_IsGroupCompany,comp_name", "");

                if (dsCompany.Tables.Count > 0)
                {
                    if (!String.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["membershipstatus"].ToString()))
                    {
                        if (dsCompany.Tables[0].Rows[0]["membershipstatus"].ToString().ToLower() == "member")
                        {
                            //ProductName = "Garda Vetting Members Rate";
                            ProdCode = "GVMEMBER";
                            IsMember = true;
                        }
                    }
                }

                CurrencyID = DataAccess.GetIDValue("currency", "curr_symbol='EUR'", "curr_currencyid", "currencyid");
                PricingListID = DataAccess.GetIDValue("PricingList", "prli_name = 'Default'", "PrLi_PricingListID", "PricingListID");
                ProductFamilyID = DataAccess.GetIDValue("ProductFamily", "prfa_name = 'BLANK'", "PrFa_ProductFamilyID", "ProductFamilyID");
                UOMID = DataAccess.GetIDValue("UOM", "uom_description = 'EACH'", "UOM_UOMID", "UOMID");
                ProductID = DataAccess.GetIDValue("NewProduct", "prod_code= '" + ProdCode + "'", "prod_productid", "productid");

                //Get Product Cost Based on Member/Non Member.
                ProductCost = Convert.ToDouble(DataAccess.GetListPrice(ProductID.ToString(), UOMID.ToString(), PricingListID.ToString(), CurrencyID.ToString()));
                */

            }
            catch (Exception ex)
            {
                throw;
            }
            return ProductCost;
        }

        /// <summary>
        /// Generate NHI ref No.
        /// </summary>
        /// <returns></returns>
        public string GenerateNHIRef(int _GardaVettingID)
        {
            string _NHI_RefNo = "";
            try
            {
                #region MyRegion
                //Declaration.
                string _Code = "000000";
                int _lenght = 0;

                //int _GardaVettingID = 0;
                //Get Garda Vetting Max Id.
                //_GardaVettingID = DataAccess.GetIDValue("GardaVetting", "Gard_GardaVettingID=(Select max(gv.Gard_GardaVettingID) FROM Gardavetting(Nolock) gv) ", "Gard_GardaVettingID", "GardaVettingID");

                //Get Id length
                _lenght = (_GardaVettingID).ToString().Length;

                //Generate NHI ref No. 
                _NHI_RefNo = Convert.ToString(DateTime.Now.Year) + "-" + _Code.Substring(0, _Code.Length - _lenght);
                _NHI_RefNo += _GardaVettingID;
                #endregion

            }
            catch (Exception)
            {
            }
            return _NHI_RefNo;
        }

        public string GardaVettingDescription(int _GardaVettingID)
        {
            string _Description = "";
            try
            {
                if (_GardaVettingID != 0)
                {
                    DataTable dtGardaVetting = MvcApplication.GetDataTable("Select gard_Firstname,gard_middlename,gard_Surname,gard_NHIRefNo From GardaVetting(Nolock) Where Gard_GardaVettingID=" + _GardaVettingID);
                    if (dtGardaVetting.Rows.Count > 0)
                    {

                        string FirstName = "", LastName = "", NHIRefNo = "";
                        FirstName = Convert.ToString(dtGardaVetting.Rows[0]["gard_Firstname"]);
                        LastName = Convert.ToString(dtGardaVetting.Rows[0]["gard_Surname"]);
                        NHIRefNo = Convert.ToString(dtGardaVetting.Rows[0]["gard_NHIRefNo"]);

                        if (LastName != "")
                            FirstName += " " + LastName;

                        //"GV REF:XXXXXX Rakesh Kadav"
                        _Description = "GV REF:" + NHIRefNo + " " + FirstName;
                    }

                    dtGardaVetting.Clear();
                }
                else
                {
                    //GV Bulk Payment – 25/07/2017
                    string sGardaVettig = "GV Bulk Payment - ";
                    _Description = sGardaVettig + DateTime.Now.ToString("dd/MM/yyyy");
                }
            }
            catch (Exception)
            {
                throw;
            }

            return _Description;
        }

        /// <summary>
        /// Order Confirmation Email.
        /// </summary>
        /// <param name="PaymentType"></param>
        /// <param name="CompanyId"></param>
        /// <param name="PersonId"></param>
        /// <param name="PaymentMethod"></param>
        /// <param name="Description"></param>
        /// <param name="CardType"></param>
        /// <param name="Amount"></param>
        /// <returns></returns>
        public bool OrderConfirmationEmail(string PaymentType, int CompanyId, int PersonId, string PaymentMethod, string Description, string CardType, double Amount)
        {
            bool IsSuccess = false;
            try
            {
                /* S:Order Confirmation Email */
                #region Order Confirmation Email.
                //Declarations
                string sTemplateName = "Order Confirmation", sTemplateBody = "", sSubject = "";
                string sToAddresses = "";
                string AccPersonId = "";

                //Get Logged in User Email address.                
                sToAddresses = MvcApplication.GetColumnValue("Select ISNULL(epd_EmailAddress,'')epd_EmailAddress From crmemailphonedata(Nolock) Where epd_entityId=13 and epd_RecordId=" + PersonId);

                //Get Account Person Email Address.                                
                AccPersonId = MvcApplication.GetColumnValue("Select ISNULL(Pers_PersonId,0) Pers_PersonId From Person(Nolock) Where pers_deleted IS NULL and Pers_status = 'Active' AND pers_role = 'Accounting'  and Pers_CompanyId=" + CompanyId);

                if (AccPersonId != null)
                    sToAddresses += "," + MvcApplication.GetColumnValue("Select ISNULL(epd_EmailAddress,'')epd_EmailAddress From crmemailphonedata(Nolock) Where epd_entityId=13 and epd_RecordId=" + AccPersonId);


                //Get Email Body
                MyNursingHomesController objNursingHome = new MyNursingHomesController();
                objNursingHome.GetEmailTemplate(sTemplateName, ref sTemplateBody, ref sSubject);

                //Update Email Body
                if (sTemplateBody != "")
                {
                    sTemplateBody = sTemplateBody.Replace("#paymentdescription#", Description);
                    sTemplateBody = sTemplateBody.Replace("#paymentamount#", String.Format("{0:0.00}", Amount));

                    string _PayMethodCapt = MvcApplication.GetColumnValue("Select ISNULL(capt_uk,capt_us) capt_uk from Custom_Captions Where capt_deleted is null and  Capt_Family ='paym_PaymentMode' And capt_code='" + PaymentMethod + "'");
                    sTemplateBody = sTemplateBody.Replace("#PaymentMethod#", _PayMethodCapt);
                    //Todo:12March18
                    //if (PaymentMethod == "Paybycard" || PaymentMethod == "CP" || PaymentMethod == "Card Payment"){

                    string _PayCardTypeCapt = MvcApplication.GetColumnValue("Select ISNULL(Capt_UK,Capt_US) Capt_UK From Custom_Captions(Nolock) Where Capt_Deleted is null and Capt_Family ='paym_CardType' and Capt_Code='" + CardType + "'");
                    sTemplateBody = sTemplateBody.Replace("#cardtype#", _PayCardTypeCapt);
                    //}
                    //else
                    //    sTemplateBody = sTemplateBody.Replace("#cardtype#", "");
                }
                #endregion

                #region Send Email.
                objNursingHome.SendEmail(sToAddresses, "payment", sTemplateBody, sSubject, CompanyId, PersonId, 0);
                IsSuccess = true;
                #endregion
                /* E:Order Confirmation Email */
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error While Sending Order Confirmation Email: " + ex.Message);
            }
            return IsSuccess;
        }

        public Dictionary<string, string> GetNusringHome(int CompanyId)           //fetch the Country List type details from the table
        {
            //MvcApplication.LogonWebService();
            Dictionary<string, string> NusingHomeList = new Dictionary<string, string>();
            DataTable dt = new DataTable();

            try
            {
                //ds = DataAccess.getDataWithFieldList("Company", " comp_deleted is null and ISNULL(comp_partofgroup,'N')='Y' and comp_groupcompany='" + CompanyId + "'", "comp_companyId,comp_Name", "comp_name");
                dt = MvcApplication.GetDataTable("Select comp_companyId,comp_Name,comp_nursinghomename From Company(Nolock) Where comp_deleted is null and ISNULL(comp_partofgroup,'N')='Y' and comp_groupcompany='" + CompanyId + "'");

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow RowData in dt.Rows)
                    {
                        NusingHomeList.Add(RowData["Comp_CompanyId"].ToString(), RowData["comp_nursinghomename"].ToString());
                    }

                    System.Web.HttpContext.Current.Session["CompStatus"] = "y";
                }
                else
                    System.Web.HttpContext.Current.Session["CompStatus"] = "n";

            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }

            return NusingHomeList;
        }

        public bool GetCompanyData(int sCompanyId, string addrType, ref string BillingName, ref string BillingAddressId)
        {
            bool IsValid = false;
            try
            {
                /***************************************/
                DataSet dsData = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + sCompanyId + "'", "comp_companyid,comp_Name", "");

                string dtData = MvcApplication.GetColumnValue(" Select comp_Name From Company(Nolock) Where comp_deleted is null and comp_companyid =" + sCompanyId);
                if (dtData != "")
                {
                    BillingName = dtData;
                    IsValid = true;
                }
                /***************************************/

                //Get Address Id
                BillingAddressId = GetAddressBasedOnType(sCompanyId, addrType);

            }
            catch (Exception)
            {
                throw;
            }
            return IsValid;
        }

        public double GetVettingCost(int VettingId, string ProdType, ref double AmountTax, ref double VAT, ref string TaxCode)
        {
            #region Declaration
            double ProdCost = 0.0d;
            double Amt = 0.0d;
            int companyId = 0;
            int CurrencyID = 0, PricingListID = 0, ProductFamilyID = 0, ProductId = 0, UOMID = 0;
            bool IsMember = false;
            //string ProdName = "";
            string ProdCode = "";
            int MemberStatus = 0;
            #endregion

            try
            {
                #region Get product Cost

                DataSet dsData = DataAccess.getDataWithFieldList("gardavetting", "Gard_GardaVettingID='" + VettingId + "'", "gard_company", "");
                if (dsData.Tables.Count > 0)
                {
                    if (!String.IsNullOrEmpty(dsData.Tables[0].Rows[0]["Company"].ToString()))
                        companyId = Convert.ToInt32(dsData.Tables[0].Rows[0]["Company"]);
                }

                dsData = null;
                DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "Comp_CompanyId ='" + companyId + "'", "comp_membershipstatus,Comp_CompanyId", "");
                if (dsCompany.Tables.Count > 0)
                {
                    if (!String.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["membershipstatus"].ToString()))
                    {
                        if (dsCompany.Tables[0].Rows[0]["membershipstatus"].ToString().ToLower() == "member")
                        {
                            IsMember = true;
                        }
                    }
                }

                CurrencyID = DataAccess.GetIDValue("currency", "curr_symbol='EUR'", "curr_currencyid", "currencyid");
                PricingListID = DataAccess.GetIDValue("PricingList", "prli_name = 'Default'", "PrLi_PricingListID", "PricingListID");
                ProductFamilyID = DataAccess.GetIDValue("ProductFamily", "prfa_name = 'BLANK'", "PrFa_ProductFamilyID", "ProductFamilyID");


                if (IsMember == true)
                {
                    //ProdName = "Garda Vetting Members Rate";
                    //ProductId = DataAccess.GetIDValue("NewProduct", "prod_name = 'Garda Vetting Members Rate'", "prod_productid", "productid");
                    ProdCode = "GVMEMBER";
                    MemberStatus = 1;
                }
                else
                {
                    MemberStatus = 0;
                    ProdCode = "GVNONMEMBER";
                    //ProdName = "Garda Vetting Non-Members Rate";
                }

                ProductId = DataAccess.GetIDValue("NewProduct", "prod_code= '" + ProdCode + "'", "prod_productid", "productid");
                UOMID = DataAccess.GetIDValue("UOM", "uom_description = 'EACH'", "UOM_UOMID", "UOMID");

                //Product Cost as per type
                ProdCost = DataAccess.GetListPrice(Convert.ToString(ProductId), Convert.ToString(UOMID), Convert.ToString(PricingListID), Convert.ToString(CurrencyID));

                #endregion

                #region Get Tax Amount
                //Get Tax Amount
                TaxCode = DataAccess.GetFieldValue("NewProduct", "prod_code = '" + ProdCode + "'", "prod_productid,prod_taxcode", "taxcode");
                TaxCode = DataAccess.GetCaptCode(TaxCode, "prod_taxcode");

                //if (TaxCode != "" && ProdType.ToLower() == "default")


                string strGVM_VAT = "";
                double GVM_VAT = 0.0d;

                //Get actual product Amount
                #region Get actual product Amount
                PricingListID = DataAccess.GetIDValue("PricingList", "prli_name='Default'", "PrLi_PricingListID", "PricingListID");
                Amt = DataAccess.GetListPrice(Convert.ToString(ProductId), Convert.ToString(UOMID), Convert.ToString(PricingListID), Convert.ToString(CurrencyID));
                #endregion

                //Default for Member
                #region Default for Member
                strGVM_VAT = DataAccess.GetFieldValue("Custom_Captions", "capt_deleted is null and capt_code='NHI_VAT' and capt_family='VAT'", "Capt_CaptionId,capt_Us", "Us");

                if (!String.IsNullOrEmpty(strGVM_VAT))
                    GVM_VAT = Convert.ToDouble(strGVM_VAT);

                VAT = GVM_VAT;
                #endregion

                //Non Member
                #region Non Member
                if (MemberStatus == 0)
                {
                    strGVM_VAT = DataAccess.GetFieldValue("Custom_Captions", "capt_deleted is null and capt_code='NHI_VAT' and capt_family='VAT'", "Capt_CaptionId,capt_UK", "UK");

                    if (!String.IsNullOrEmpty(strGVM_VAT))
                        GVM_VAT = Convert.ToDouble(strGVM_VAT);
                    VAT = GVM_VAT;
                }
                #endregion


                //Ready Code to get VAT
                //if (VAT == 0)
                //VAT = GetVAT(TaxCode);
                if (VAT > 0 && ProdCost > 0)
                {
                    AmountTax = ((ProdCost * VAT) / 100);
                    AmountTax = Math.Round(AmountTax, 2);

                    //ProdCost = Math.Round(ProdCost + AmountTax);
                }

                #endregion

            }
            catch (Exception)
            {
                throw;
            }
            return ProdCost;
        }

        public double _GetVettingCost(int VettingId, string ProdType, bool IsMember)
        {
            #region Declaration
            int MemberStatus = 0;
            string _query = "";
            decimal BasicCost = 0.0m, VAT = 0.0m;
            double ProdCost = 0.0d;

            #endregion

            try
            {
                //GVMEMBER
                #region Get product Cost
                BasicCost = MvcApplication.GetVettingProductCost(VettingId, ProdType);
                #endregion

                if (BasicCost > 0)
                {

                    if (IsMember == true)
                        MemberStatus = 1;

                    #region Default for Member (1-capt_US else 0-capt_UK)
                    _query = " Select case when " + MemberStatus + "=1 then isnull(capt_Us,0) else isnull(Capt_UK,0) end TAX From Custom_Captions(Nolock)  Where capt_deleted is null and capt_code='NHI_VAT' and capt_family='VAT'";
                    VAT = Convert.ToDecimal(MvcApplication.GetColumnValue(_query));
                    #endregion

                    if (VAT > 0)
                    {
                        VAT = ((BasicCost * VAT) / 100);
                        VAT = Math.Round(VAT, 2);
                    }

                    ProdCost = Convert.ToDouble(Math.Round((BasicCost + VAT),2));

                }

                _query = "";

            }
            catch (Exception)
            {
                throw;
            }
            return ProdCost;
        }

        public bool CheckIsPartOfGroup(int PayType, int iCompanyId, ref int IsCompany, ref int IsPersonId, ref string AddrType, ref string InvoiceType)
        {
            bool Isgroup = true;
            try
            {
                AddrType = "NursingHome";//singlePayment 

                if (PayType != 0) //Bulk Payment and NO- Part of group
                    AddrType = "SalesLedger";

                //DataSet ds = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + iCompanyId + "'", "comp_companyId,comp_InvoiceByGroup,comp_partofgroup,isnull(comp_groupcompany,0)comp_groupcompany", "");
                DataTable dtCompany = MvcApplication.GetDataTable("Select comp_companyId,comp_InvoiceByGroup,comp_partofgroup,isnull(comp_groupcompany,0)comp_groupcompany From Company(Nolock) Where comp_companyid ='" + iCompanyId + "'");

                if (dtCompany.Rows.Count == 1)
                {

                    InvoiceType = dtCompany.Rows[0]["Comp_InvoiceByGroup"].ToString();

                    if (dtCompany.Rows[0]["Comp_partofgroup"].ToString().ToLower() != "no")
                    {
                        AddrType = "SalesLedger";

                        if (!String.IsNullOrEmpty(dtCompany.Rows[0]["Comp_groupcompany"].ToString()))
                        {

                            string sVal = "0";
                            IsCompany = Convert.ToInt32(dtCompany.Rows[0]["Comp_groupcompany"].ToString());
                            //IsPersonId = DataAccess.GetIDValue("Person", "Pers_CompanyId=" + IsCompany, "Pers_PersonId", "PersonId");

                            //sVal = DataAccess.GetFieldValue("Company", "Comp_CompanyId=" + IsCompany, "Comp_CompanyId,Comp_PrimaryPersonId", "PrimaryPersonId");
                            sVal = MvcApplication.GetColumnValue("Select Comp_PrimaryPersonId From Company(Nolock) Where Comp_CompanyId=" + IsCompany);
                            if (!String.IsNullOrEmpty(sVal))
                                IsPersonId = Convert.ToInt32(sVal);
                        }
                    }
                }

                dtCompany.Clear();
            }
            catch (Exception ex)
            {
                throw;
            }
            return Isgroup;
        }

        public bool CheckInvoiceBy(int iCompanyId, ref string BillName, ref string BillAddrId, ref string ShipAddrId)
        {
            bool Isgroup = true;
            try
            {
                string InvoiceType = "";
                //DataSet ds = DataAccess.getDataWithFieldList("Company", "comp_companyid ='" + iCompanyId + "'", "comp_companyId,comp_InvoiceByGroup,comp_Name", "");
                DataTable dtCompany = MvcApplication.GetDataTable("Select comp_InvoiceByGroup,comp_Name From Company(Nolock) Where comp_companyid ='" + iCompanyId + "'");

                if (dtCompany.Rows.Count == 1)
                {
                    BillName = dtCompany.Rows[0]["Comp_Name"].ToString();

                    if (!String.IsNullOrEmpty(dtCompany.Rows[0]["Comp_InvoiceByGroup"].ToString()))
                        InvoiceType = dtCompany.Rows[0]["Comp_InvoiceByGroup"].ToString();

                    //Get the Address
                    BillAddrId = GetAddressBasedOnType(iCompanyId, "SalesLedger");

                    if (InvoiceType.ToLower() != "y")//group
                        ShipAddrId = GetAddressBasedOnType(iCompanyId, "NursingHome");
                    else
                        ShipAddrId = BillAddrId;

                }

                dtCompany.Clear();
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("ERROR:CheckInvoiceBy : " + ex.StackTrace);
            }
            return Isgroup;
        }

        public string GetAddressBasedOnType(int iCompId, string AddrType)
        {
            string _AddrId = "0";
            try
            {
                //Get Address Id

                //_AddrId = DataAccess.GetFieldValue("Address_Link", " adli_deleted is null and AdLi_CompanyID=" + iCompId + " and Adli_type='" + AddrType + "'", "AdLi_AddressLinkId,AdLi_AddressId", "AddressId");
                _AddrId = MvcApplication.GetColumnValue(" Select AdLi_AddressId From Address_Link(Nolock) Where adli_deleted is null and AdLi_CompanyID=" + iCompId + " and Adli_type='" + AddrType + "'");
                if (_AddrId == "") _AddrId = "0";
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("ERROR:GetAddressBasedOnType : " + ex.StackTrace);
            }
            return _AddrId;
        }

        /// <summary>
        /// Get VAT based on Product
        /// </summary>
        /// <param name="y"></param>
        /// <returns></returns>
        public double GetVAT(string _ProdId)
        {
            double _dVAT = 0.0d;
            int iCount = 0;

            try
            {
                #region Get Tax Data Values
                //get Tax Data Values
                //({'00':'0.00','01':'23.00','02':'0.00','03':'13.50','04':'0.00','05':'0.00','06':'0.00','07':'0.00','08':'0.00','09':'0.00','10':'0.00','11':'23.00','12':'0.00','13':'13.50','14':'0.00','15':'0.00','16':'0.00','17':'0.00','18':'0.00','19':'0.00','20':'0.00','21':'0.00','22':'0.00','23':'0.00','24':'0.00','25':'0.00','26':'0.00','27':'9.00','28':'9.00','29':'0.00','30':'0.00','31':'4.80','32':'4.80','33':'0.00','34':'0.00','35':'5.20','36':'5.20','37':'0.00','38':'0.00'})
                //string TaxData = DataAccess.GetFieldValue("Custom_SysParams", "parm_deleted is null and parm_name ='l50taxrates'", "Parm_id,Parm_Value", "Value");
                string TaxData = MvcApplication.GetColumnValue("Select ISNULL(Parm_Value,'')Parm_Value From Custom_SysParams(Nolock) Where parm_deleted is null and parm_name ='l50taxrates'");
                #endregion

                if (TaxData != "")
                {
                    #region Remove special chars from string
                    //remove special chars from string
                    var _removeChar = new string[] { "'", "(", ")", "{", "}" }; ;
                    foreach (var c in _removeChar)
                    {
                        TaxData = TaxData.Replace(c, string.Empty);
                    }
                    #endregion

                    #region Get VAT
                    //'00':'0.00','01':'23.00','02':'0.00'
                    string[] strSplit = TaxData.Split(',');
                    //'00':'0.00'
                    for (int i = 0; i <= (strSplit.Length - 1); i++)
                    {
                        string[] strSplit2 = strSplit[i].Split(':');
                        //'00':'0.00'
                        for (int j = 0; j <= (strSplit2.Length - 1); j++)
                        {
                            string sValue = strSplit2[j];

                            if (iCount == 1)
                            {
                                if (!String.IsNullOrEmpty(sValue))
                                    _dVAT = Convert.ToDouble(sValue);
                                break;
                            }

                            //If code matched with product
                            if (_ProdId == sValue)
                                iCount = 1;
                        }

                        if (_dVAT != 0)
                            break;
                    }
                    #endregion

                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return _dVAT;
        }

        /// <summary>
        /// Validate Date of Consent on Server side. 
        /// </summary>
        /// <param name="dtOfConsent"></param>
        /// <returns></returns>
        public bool ValidateDateOfConsent(DateTime dtOfConsent)
        {
            bool isValid = false;

            string sDT = dtOfConsent.ToString("dd/MM/yyyy");
            if (sDT != "01/01/0001")
            {
                DateTime CurrDate = DateTime.Now;
                DateTime minDate = DateTime.Now; // dtOfConsent.AddDays(-180);
                minDate = minDate.AddDays(-180);

                if (dtOfConsent < minDate || dtOfConsent > CurrDate)
                    isValid = false;
                else
                    isValid = true;
            }
            return isValid;

        }

        /// <summary>
        /// Validate Dates 
        /// </summary>
        /// <param name="dtOfConsent"></param>
        /// <param name="DOB"></param>
        /// <returns></returns>
        public int ValidateDates(DateTime dtOfConsent, DateTime DOB)
        {
            int isValid = 0;
            try
            {
                string sDT = dtOfConsent.ToString("dd/MM/yyyy");
                DateTime CurrDate = DateTime.Now;
                DateTime minDate = DateTime.Now;

                if (sDT != "01/01/0001")
                {
                    //dtOfConsent.AddDays(-180);
                    minDate = minDate.AddDays(-180);

                    if (dtOfConsent < minDate || dtOfConsent > CurrDate)
                        isValid = 1; //Invalid Date of Consent

                    int age = CurrDate.Year - DOB.Year;
                    if (CurrDate.Month < DOB.Month || (CurrDate.Month == DOB.Month && CurrDate.Day < DOB.Day))
                        age--;

                    if (age < 16)
                    {
                        if (isValid == 1)
                            isValid = 3; //Date Of Consent and bate of Birth are invalid.
                        else
                            isValid = 2; //Invalid Date of Birth
                    }


                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("\n Error in ValidateDates: " + ex.Message);
            }

            return isValid;
        }

        String strValue;
        [HttpPost]
        public void Search(string strWhereClause)
        {
            if (strWhereClause != "" && strWhereClause != null)
            {
                if (strWhereClause.Contains("undefined"))
                {
                    strWhereClause = strWhereClause.Replace("undefined", "");
                }
                Session["strWhereClause"] = strWhereClause;
            }
            else
            {
                Session["strWhereClause"] = "";
            }
            // return RedirectToAction("Details", new { vettingid = 0, companyid = Session["companyid"].ToString(), personid = Session["personid"].ToString() });
        }
    }
}
