using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nursing_Homes.Models;
using System.Data;
using Nursing_Homes.Repository;
using Nursing_Homes.CRMWebService;
using Password.Generation;
using System.Xml;
using System.Configuration;

namespace Nursing_Homes.Controllers
{
    public class HomeController : Controller
    {
        //EncodeDecodePass encodeDecodePass = new EncodeDecodePass();
        string _UpgradeRequired = "";
        bool UpgradeRequired = false;
        //
        // GET: /Home/
        EncodeDecodePass objEncodeDecodePass = new EncodeDecodePass();
        public ActionResult Index()
        {
            return View();
        }

        /*S:User Login Area*/
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {

            ViewBag.ReturnUrl = returnUrl;

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(Login objLogin)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    TempData["loginStatus"] = null;
                    //VS
                    _UpgradeRequired = System.Configuration.ConfigurationManager.AppSettings["UpgradeRequired"];
                    UpgradeRequired = Convert.ToBoolean(_UpgradeRequired);

                    if (UpgradeRequired == true)
                    {
                        UpdateWebConfig();
                    }

                    string strSQL = "select pers_password from person(Nolock) where pers_username = @username";
                    string strPassword = MvcApplication.GetColumnValue(strSQL, new System.Data.SqlClient.SqlParameter("@username", objLogin.username));
                    string strUser = strPassword;

                    strSQL = "select pers_FirstName from person(Nolock) where pers_username = @username";
                    string strFirstName = MvcApplication.GetColumnValue(strSQL, new System.Data.SqlClient.SqlParameter("@username", objLogin.username));

                    if (strUser != "")
                    {
                        string DecryptPwd = objEncodeDecodePass.DecryptData(strPassword);
                        if (DecryptPwd == objLogin.password)
                        {
                            bool success = _ValidatePortalUser(objLogin.username.Trim(), strPassword);
                            Session["UserSession"] = objLogin.username;
                            Session["firstname"] = strFirstName;
                            //ToDo:Set default session timeout.
                            Session.Timeout = 20;
                            return RedirectToAction("Dashboard", "Dashboard", new { companyid = Session["Companyid"], personid = Session["personid"] });
                        }
                        else
                        {
                            ModelState.AddModelError("Error", "Invalid User Name Or Password");
                            TempData["loginStatus"] = "Invalid User Name Or Password.";
                        }
                    }
                    else
                    {

                        ModelState.AddModelError("Error", "Invalid User Name Or Password");
                        TempData["loginStatus"] = "Invalid User Name Or Password.";

                    }
                    return View(objLogin);
                }
                catch(Exception ex)
                {
                    ModelState.AddModelError("Error", ex.Message+ "Stack Trace:" + ex.StackTrace);
                    return View(objLogin);
                }
                
            //VS
            //    bool success = _ValidatePortalUser(objLogin.username.Trim(), objLogin.password);
            //    if (success == false)
            //    {
            //        ModelState.AddModelError("Error", "Invalid User Name Or Password");
            //        TempData["loginStatus"] = "Invalid User Name Or Password.";
            //        return View(objLogin);
            //    }
            //    else if (success == true)
            //    {
            //        //Save session value.
            //        Session["UserSession"] = objLogin.username;
            //        //ToDo:Set default session timeout.
            //        Session.Timeout = 20;


            //        return RedirectToAction("Dashboard", "Dashboard", new { companyid = Session["Companyid"], personid = Session["personid"] });
            //    }
            //    else
            //    {
            //        //ModelState.AddModelError("Error", "Unable to Login.");
            //        //TempData["loginStatus"] = "Unable to Login. Please contact to Administrator";
            //        return View(objLogin);
            //    }
        }

            else
            {
               return View(objLogin);
            }
        }
     


        //VS
        public void UpdateWebConfig()
        {

            string _UpgradeRequired = System.Configuration.ConfigurationManager.AppSettings["UpgradeRequired"];
            bool UpgradeRequired = Convert.ToBoolean(_UpgradeRequired);

            if (UpgradeRequired == true)
            {
                getallusers();

                string configFilePath = AppDomain.CurrentDomain.BaseDirectory + "Web.config";
               //string configFilePath = AppDomain.CurrentDomain.BaseDirectory + "Config.xml";
                XmlDocument docService = new XmlDocument();
                docService.Load(configFilePath);
                docService.SelectSingleNode("//appSettings/add[@key='UpgradeRequired']").Attributes["value"].Value = "false";
                ConfigurationManager.RefreshSection("appSettings");
                docService.Save(configFilePath);
            }

        }
        //VS
        public void getallusers()
        {
            string strSQL = "select pers_password,* from person(Nolock) where pers_password is not null and pers_password !=''";
           // string strSQL = "select * from person(Nolock) where Pers_personId = 1610";
            string strPassword = MvcApplication.GetColumnValue(strSQL);
            DataTable dtPersonRec = MvcApplication.GetDataTable(strSQL);
            if (dtPersonRec.Rows.Count > 0)
            {
                for (int i = 0; i < dtPersonRec.Rows.Count; i++)
                {
                    if (Convert.ToString(dtPersonRec.Rows[i]["pers_password"]) != null || Convert.ToString(dtPersonRec.Rows[i]["pers_password"]) != "")
                    {
                        int ID = Convert.ToInt32(dtPersonRec.Rows[i]["Pers_PersonId"]);
                        string EncryptUsersPassWord = objEncodeDecodePass.EncryptData(Convert.ToString(dtPersonRec.Rows[i]["pers_password"]));

                        //int status = MvcApplication.ChangePassword(ID, EncryptUsersPassWord);
                        MvcApplication.ChangePassword(ID, EncryptUsersPassWord);
                    }
                   
                }
            }
        }
        //VS

        /*S:Forgot Password Area*/
        [HttpGet]
        public ActionResult ForgotPassword(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(People objPeople)
        {
            try
            {
                #region Skip Model validation.
                TempData["ForgotPassStatus"] = null;
                ModelState.Remove("PersonFirstName");
                ModelState.Remove("PersonLasttName");
                ModelState.Remove("Role");
                ModelState.Remove("Phone");
                ModelState.Remove("Password");
                ModelState.Remove("OldPassword");
                ModelState.Remove("ConfirmPassword");
                ModelState.Remove("Status");
                #endregion

                if (ModelState.IsValid)
                {
                    string sPass = "", sEmailTemplate = "", sSubject = "", sFirstName = "";
                    int iErrorCount = 0;
                    DataTable dtPerson = new DataTable();
                    //Check whether User name exists with email address.
                    //bool Success = ForgotPassword(objPeople.UserName, objPeople.Email, ref sPass, ref sFirstName);

                    //User is exists, send email. 
                    #region Old Code
                    /*
                    if (Success == true)
                    {
                       
                        //Get Email template
                        MyNursingHomesController objHome = new MyNursingHomesController();
                        objHome.GetEmailTemplate("Forgot Password", ref sEmailTemplate, ref sSubject);

                        if (sEmailTemplate != "")
                        {
                            //Replace Email data. 
                            sEmailTemplate = sEmailTemplate.Replace("#FirstName#", sFirstName);
                            sEmailTemplate = sEmailTemplate.Replace("#UserName#", objPeople.UserName);
                            sEmailTemplate = sEmailTemplate.Replace("#Pass#", sPass);


                            //Send Email to User.
                            bool IsEmailSent = objHome.SendEmail(objPeople.Email, "", sEmailTemplate, sSubject, 0, 0, 0); //0:Use for GardaVetting Only.

                            if (IsEmailSent == true)
                            {
                                TempData["ForgotPassStatus"] = "Your password has been sent to the your registered email address.";
                                return RedirectToAction("Login", "Home");
                            }
                        }
                        else
                        {
                            TempData["ForgotPassStatus"] = "Email template is not found in CRM.Please contact to administrator.";
                        }

                        
                    }
                    else
                    {
                        TempData["ForgotPassStatus"] = "Please enter valid username and registered email address.";
                    }
                          */
                    #endregion

                    dtPerson = MvcApplication.ForgotPassword(objPeople.UserName.Trim(), objPeople.Email.ToString());
                    if (dtPerson.Rows.Count > 0)
                    {

                        

                        //Get Email template
                        MyNursingHomesController objHome = new MyNursingHomesController();
                        objHome.GetEmailTemplate("Forgot Password", ref sEmailTemplate, ref sSubject);
                        if (sEmailTemplate != "")
                        {
                            #region Person Details
                            sFirstName = Convert.ToString(dtPerson.Rows[0]["Pers_FirstName"]);
                            sPass = Convert.ToString(dtPerson.Rows[0]["pers_password"]);
                            string DecryptPwd = objEncodeDecodePass.DecryptData(sPass);
                            #endregion

                            #region Email template.
                            //Replace Email data. 
                            sEmailTemplate = sEmailTemplate.Replace("#FirstName#", sFirstName);
                            sEmailTemplate = sEmailTemplate.Replace("#UserName#", objPeople.UserName);
                            sEmailTemplate = sEmailTemplate.Replace("#Pass#", DecryptPwd);
                            #endregion

                            //Send Email to User.
                            bool IsEmailSent = objHome.SendEmail(objPeople.Email, "other", sEmailTemplate, sSubject, 0, 0, 0); //0:Use for GardaVetting Only.

                            if (IsEmailSent == true)
                            {
                                TempData["ForgotPassStatus"] = "Your password has been sent to the your registered email address.";
                                return RedirectToAction("Login", "Home");
                            }
                        }
                        else
                        {
                            TempData["ForgotPassStatus"] = "Email template is not found in CRM.Please contact to administrator.";
                        }

                    }
                    else
                    {
                        TempData["ForgotPassStatus"] = "Please enter valid username and registered email address.";
                    }
                }
                else
                {
                    return View(objPeople);
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Forgot Password Page: " + ex.Message.ToString());
            }
            return View();
        }

        public bool ForgotPassword(string UserName, string EmailAddress, ref string sPass, ref string FName)
        {
            #region Declaration.
            bool isValid = false;
            int iPersonId = 0;
            #endregion

            try
            {
                #region Get Person Details.
                DataSet dsPerson = DataAccess.Search("Person", "pers_Username ='" + (UserName ?? "").Replace("'", "''") + "'");
                if (dsPerson.Tables.Count > 0)
                {
                    iPersonId = Convert.ToInt32(dsPerson.Tables[0].Rows[0]["PersonId"]);
                    sPass = Convert.ToString(dsPerson.Tables[0].Rows[0]["password"]);
                    FName = Convert.ToString(dsPerson.Tables[0].Rows[0]["FirstName"]);

                    //get Email Address Of person.
                    int epdDataId = DataAccess.GetIDValue("CRMEmailPhoneData", "epd_EntityID=13 and epd_recordId=" + iPersonId, "epd_DataID", "DataID");
                    if (epdDataId > 0) isValid = true;
                }
                #endregion
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Forgot Password Method: " + ex.Message.ToString());
            }

            return isValid;
        }


        /*E:Forgot Password Area*/

        /*S:Change Password Area*/
        [HttpGet]
        public ActionResult Changepassword(int personid)
        {
            //MvcApplication.LogonWebService();
            People objPeople = new People();
            try
            {
                int ipersonid = Convert.ToInt32(Session["personid"].ToString());
                int icompanyid = Convert.ToInt32(Session["companyid"].ToString());

                objPeople.PersonID = ipersonid;
                objPeople.CompanyID = icompanyid;

                //DataSet ds = DataAccess.getDataWithFieldList("person", "pers_personid='" + ipersonid + "'", "pers_personid, pers_username, pers_password", "");
                string UserName = MvcApplication.GetColumnValue("Select pers_username From Person(Nolock) Where pers_personid=" + ipersonid);
                if (UserName != "")
                    objPeople.UserName = UserName;
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error in Changepassword");
                DataAccess.Generatelog("Error Details in Changepassword : " + ex.StackTrace.ToString());
            }


            return View(objPeople);
        }

        [HttpPost]
        public ActionResult Changepassword(People objPeople)
        {
            //Modify by Gaurav Gurav, 30-10-2020, Add Old Password , Confirm Password Field 
            //MvcApplication.LogonWebService();
            ModelState.Remove("PersonFirstName");
            ModelState.Remove("PersonLasttName");
            ModelState.Remove("Role");
            ModelState.Remove("Phone");
            ModelState.Remove("Email");
            ModelState.Remove("Status");

            string sUserName = objPeople.UserName;
            string sPassword = objPeople.Password;
            bool IsValid = true;
            //DataSet ds = DataAccess.getDataWithFieldList("person", "pers_username='" + sUserName + "' and pers_password='" + sPassword + "'", "pers_personid", "");

            string PersId = MvcApplication.GetColumnValue("Select pers_personid From Person(Nolock) Where pers_username=@username and pers_password=@password",
                new System.Data.SqlClient.SqlParameter("@username", sUserName.Trim()),
                new System.Data.SqlClient.SqlParameter("@password", sPassword));
            string strPassword = MvcApplication.GetColumnValue("Select pers_password From Person(Nolock) Where pers_username=@username",
                new System.Data.SqlClient.SqlParameter("@username", sUserName));
            string DecryptPwd = objEncodeDecodePass.DecryptData(strPassword);

            if (PersId != "")
            {
                IsValid = false;
                ViewBag.InValidPassword = "Password is already in Use";
            }
            else if (objPeople.OldPassword !=null && DecryptPwd != objPeople.OldPassword)
            {
                IsValid = false;
                ViewBag.InValidPassword = "The Old Password you are entering is Incorrect";
            }
            else if (objPeople.Password != objPeople.ConfirmPassword)
            {
                IsValid = false;
                ViewBag.InValidPassword = "The Confirm Password not match with New Password";
            }


            if (IsValid == false)
            {
                return View(objPeople);
            }
            else
            {
                if (ModelState.IsValid)
                {


                    string EncryptPwd = objEncodeDecodePass.EncryptData(objPeople.Password);

                    int status = MvcApplication.ChangePassword(Convert.ToInt32(objPeople.PersonID), objPeople.Password);

                    string sEmailTemplate = "", sSubject = "", sToEmailAddress = "";
                    int sAdminPersonID = Convert.ToInt32(Session["personid"]);
                    sToEmailAddress = MvcApplication.GetColumnValue("Select epd_EmailAddress from CRMEmailPhoneData(Nolock) Where epd_EntityID=13 and epd_recordId = " + objPeople.PersonID);

                    MyNursingHomesController objHome = new MyNursingHomesController();

                    objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                    objHome._BuildEmailBody(objPeople.CompanyID, ref sEmailTemplate, ref sAdminPersonID);

                    if (sToEmailAddress != "")
                        objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, objPeople.CompanyID, sAdminPersonID, 0);//0:GardaVetting Veeting Id.

                    status = MvcApplication.ChangePassword(Convert.ToInt32(objPeople.PersonID), EncryptPwd);

                    //20170321:ToDo
                    //return RedirectToAction("Login", "Home");
                    return RedirectToAction("Dashboard", "DashBoard", new { companyid = Session["companyid"], personid = Session["personid"] });
                }
                else
                {
                    return View(objPeople);
                }
            }

            if (ModelState.IsValid)
            {

                #region Update Portal Credentails
                /*
                //Update Portal Credentails
                ewarebase[] CRMBase = new ewarebase[1];

                updateresult CRMUpdateResult;
                person UpdatePerson = new person();

                CRMBase = new ewarebase[1];
                UpdatePerson.personid = objPeople.PersonID;
                UpdatePerson.personidSpecified = true;
                UpdatePerson.username = objPeople.UserName;
                UpdatePerson.password = objPeople.Password;
                CRMBase[0] = UpdatePerson;
                CRMUpdateResult = MvcApplication.CRMWebService.update("Person", CRMBase);

                */
                #endregion
                string EncryptPwd = objEncodeDecodePass.EncryptData(objPeople.Password);
                
                    int status = MvcApplication.ChangePassword(Convert.ToInt32(objPeople.PersonID), objPeople.Password);

                string sEmailTemplate = "", sSubject = "", sToEmailAddress = "";
                int sAdminPersonID = Convert.ToInt32(Session["personid"]);
                sToEmailAddress = MvcApplication.GetColumnValue("Select epd_EmailAddress from CRMEmailPhoneData(Nolock) Where epd_EntityID=13 and epd_recordId = " + objPeople.PersonID);

                MyNursingHomesController objHome = new MyNursingHomesController();
                // objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);                
                // BuildEmailBody(objPeople.CompanyID ref sEmailTemplate, ref sToEmailAddress, ref sPortalPassword, sPortalPassword, objPeople.PersonID.ToString());
                //bool IsEmailSent = objHome.SendEmail(sToEmailAddress, "", sEmailTemplate, sSubject, objPeople.CompanyID, objPeople.PersonID, 0); //0:Use for GardaVetting Only. 

                objHome.GetEmailTemplate("PortalLogin", ref sEmailTemplate, ref sSubject);
                objHome._BuildEmailBody(objPeople.CompanyID, ref sEmailTemplate, ref sAdminPersonID);

                if (sToEmailAddress != "")
                    objHome.SendEmail(sToEmailAddress, "other", sEmailTemplate, sSubject, objPeople.CompanyID, sAdminPersonID, 0);//0:GardaVetting Veeting Id.

                //20170321:ToDo
                //return RedirectToAction("Login", "Home");
                return RedirectToAction("Dashboard", "DashBoard", new { companyid = Session["companyid"], personid = Session["personid"] });
            }
            else
            {
                return View(objPeople);
            }
        }
        /*E:Change Password Area*/


        public ActionResult LogOff()
        {

            Session.Remove("GroupCompany");
            Session.Remove("Status");
            Session.Remove("UserType");
            Session.Remove("Companyid");
            Session.Remove("UserSession");
            //Session.Remove("MembershipStatus");
            //MvcApplication.LogOffWebService();
            Session.Clear();
            TempData.Clear();

            return RedirectToAction("Login", "Home");
        }

        public Double CalculateMembershipAmount(bool IsGroupCompany, bool IsPaymentByGroup, int iCompanyID)
        {
            //MvcApplication.LogonWebService();
            try
            {
                double dblMembershipAmt = 0.00;
                DataSet ds = new DataSet();
                double dblProdPrice = 0.0;
                int iCount = 0;

                dblProdPrice = MvcApplication.GetProductCost(0, "MEMBERSHIP");

                DataSet dsMaxBeds = DataAccess.getDataWithFieldList("custom_captions", "capt_family='comp_MaxBeds' and capt_familytype ='Choices'", "capt_code", "");

                string _where = "";
                //S:
                if (IsGroupCompany == true && IsPaymentByGroup == true)
                    _where = " and comp_groupcompany=" + iCompanyID;
                else
                {
                    _where = " and comp_companyid=" + iCompanyID;

                    iCount = MvcApplication.GetCompanyRegBedsLevel(iCompanyID);
                    if (iCount > 0)
                        iCount = iCount - 1; // already increamented in loop.
                }
                //E:

                //RK:20170130:Display Amount if Company stage != MembershipPaid.
                ds = DataAccess.getDataWithFieldList("company", "comp_stage!='MembershipPaid' " + _where, "comp_companyid,comp_registeredbeds", "comp_registeredbeds desc");

                if (ds.Tables.Count > 0)
                {

                    /*
                     * RK:23Oct2017: Added Order by in above query and skip this lines. 
                    DataTable dt = ds.Tables[0];
                    dt.DefaultView.Sort = "registeredbeds desc";
                    dt = dt.DefaultView.ToTable();
                    ds = new DataSet();
                    ds.Tables.Add(dt);
                     */

                    DataTable dtMaxBeds = dsMaxBeds.Tables[0];
                    dtMaxBeds.DefaultView.Sort = "code desc";
                    dtMaxBeds = dtMaxBeds.DefaultView.ToTable();
                    dsMaxBeds = new DataSet();
                    dsMaxBeds.Tables.Add(dtMaxBeds);

                    //TODO -18Sept2017
                    //int iCount = 0;

                    #region Calculate Beds and cost.
                    foreach (DataRow RowData in ds.Tables[0].Rows)
                    {
                        iCount++;
                        double dblMaxBeds = 0;
                        double RegisterdBeds = 0;

                        if (!String.IsNullOrEmpty(RowData["registeredbeds"].ToString()))
                        {
                            RegisterdBeds = Convert.ToDouble(RowData["registeredbeds"].ToString());
                        }

                        if (iCount == 1)
                        {
                            dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[0]["code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                            {
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            }
                            else
                            {
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                            }
                        }
                        else if (iCount > 1 && iCount < 6)
                        {
                            dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[1]["code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                            {
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            }
                            else
                            {
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                            }
                        }
                        else if (iCount > 5 && iCount < 11)
                        {
                            dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[2]["code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                            {
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            }
                            else
                            {
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                            }
                        }
                        else
                        {
                            dblMaxBeds = Convert.ToDouble(dsMaxBeds.Tables[0].Rows[3]["code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                            {
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            }
                            else
                            {
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                            }
                        }
                    }
                    #endregion

                }

                return dblMembershipAmt;
            }
            catch (Exception ex)
            {
                return 0.00;
                DataAccess.Generatelog("Error in CalculateMembershipAmount");
                DataAccess.Generatelog("Error Details in CalculateMembershipAmount : " + ex.StackTrace.ToString());
            }

        }


        public string BuildEmailBody(int sCompanyID, ref string sEmailTemplate, ref string sToEmailAddress, ref string sPortalUserName, string sPortalPassword, string sAdminPersonID)
        {
            //MvcApplication.LogonWebService();
            string sPersonFullName = "";
            string sUserName = "";
            string sPersonID = "";
            string _sTemplate = "";
            string sCompanyName = "";
            string sNursingHome = "";

            string sLastName = "", sFirstname = "";

            try
            {

                DataSet dsPerson = DataAccess.getDataWithFieldList("Person", " pers_personid = '" + sAdminPersonID + "'", "pers_companyid,pers_personid, pers_firstname, pers_lastname", "personid");
                if (dsPerson.Tables.Count > 0)
                {
                    sLastName = dsPerson.Tables[0].Rows[0]["lastname"].ToString();
                    sFirstname = dsPerson.Tables[0].Rows[0]["firstname"].ToString();
                    sPersonFullName = sFirstname + " " + sLastName;

                    sPersonID = dsPerson.Tables[0].Rows[0]["personid"].ToString();
                    sCompanyID = Convert.ToInt32(dsPerson.Tables[0].Rows[0]["companyid"].ToString());
                }

                DataSet dsEmail = DataAccess.getDataWithFieldList("CRMEmailPhoneData", " epd_recordid='" + sAdminPersonID + "' and epd_entityid='13'", "epd_EmailAddress", "epd_EmailAddress");
                if (dsEmail.Tables.Count > 0)
                {
                    sUserName = dsEmail.Tables[0].Rows[0]["EmailAddress"].ToString();
                    sToEmailAddress = sUserName;

                    //RK
                    //sPortalUserName = sUserName;
                    sPortalUserName = sLastName + sFirstname[0] + sPersonID;
                }

                DataSet dsCompany = DataAccess.getDataWithFieldList("Company", "comp_companyid='" + sCompanyID + "'", "comp_nursinghomename,comp_name,comp_companyid", "");
                if (dsCompany.Tables.Count > 0)
                {
                    sCompanyName = dsCompany.Tables[0].Rows[0]["name"].ToString();
                    sNursingHome = dsCompany.Tables[0].Rows[0]["nursinghomename"].ToString();
                }

                sEmailTemplate = sEmailTemplate.Replace("#PersonName#", sPersonFullName);

                //RK
                //sEmailTemplate = sEmailTemplate.Replace("#username#", sUserName);
                sEmailTemplate = sEmailTemplate.Replace("#username#", sPortalUserName);

                sEmailTemplate = sEmailTemplate.Replace("#password#", sPortalPassword);
                sEmailTemplate = sEmailTemplate.Replace("#CompanyName#", sCompanyName);
                sEmailTemplate = sEmailTemplate.Replace("#NursingHomeName#", sNursingHome);

            }
            catch (Exception ex)
            {

                DataAccess.Generatelog("Error In BuildEmailBody");
                DataAccess.Generatelog("Error Details : " + ex.StackTrace);
            }


            return _sTemplate;
        }

        public bool _ValidatePortalUser(string sUserName, string sPassword)
        {
            //MvcApplication.LogonWebService();
            bool IsValid = false, IsGroupCompany = false, IsPaymentByGroup = false, IsEnabled = true;
            int iCompanyID = 0, iPersonID = 0;
            string sQuery = "";

            sQuery = " Select pers_personId,Pers_CompanyId,pers_Menu_GroupdDetails,pers_Menu_MyNursingHome,pers_Menu_MyPeopleAdmin,pers_Menu_MyVetting,pers_Menu_MyPayments,pers_Menu_Events,pers_Menu_Recruitment,pers_Menu_MyQueries,pers_Menu_MyTraining,ISNULL(pers_isenabled,'N')pers_isenabled  ";
            sQuery += " From Person(nolock) Where Pers_Deleted is null and  pers_username=@username and pers_password=@password";

            DataTable dtPerson = MvcApplication.GetDataTable(sQuery,
                new System.Data.SqlClient.SqlParameter("@username", sUserName),
                new System.Data.SqlClient.SqlParameter("@password", sPassword));

            if (dtPerson.Rows.Count > 0)
            {
                IsValid = true;
                iPersonID = Convert.ToInt32(dtPerson.Rows[0]["pers_personid"].ToString());
                iCompanyID = Convert.ToInt32(dtPerson.Rows[0]["pers_companyid"].ToString());

                #region Session Values
                Session["Menu_GroupdDetails"] = dtPerson.Rows[0]["pers_Menu_GroupdDetails"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_GroupdDetails"].ToString();
                Session["Menu_MyNursingHome"] = dtPerson.Rows[0]["pers_Menu_MyNursingHome"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyNursingHome"].ToString();
                Session["Menu_MyPeopleAdmin"] = dtPerson.Rows[0]["pers_Menu_MyPeopleAdmin"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyPeopleAdmin"].ToString();
                Session["Menu_MyVetting"] = dtPerson.Rows[0]["pers_Menu_MyVetting"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyVetting"].ToString();
                Session["Menu_MyPayments"] = dtPerson.Rows[0]["pers_Menu_MyPayments"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyPayments"].ToString();
                Session["Menu_Events"] = dtPerson.Rows[0]["pers_Menu_Events"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_Events"].ToString();
                Session["Menu_Recruitment"] = dtPerson.Rows[0]["pers_Menu_Recruitment"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_Recruitment"].ToString();
                Session["Menu_MyQueries"] = dtPerson.Rows[0]["pers_Menu_MyQueries"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyQueries"].ToString();
                Session["Menu_MyTraining"] = dtPerson.Rows[0]["pers_Menu_MyTraining"].ToString() == "" ? "N" : dtPerson.Rows[0]["pers_Menu_MyTraining"].ToString();
                #endregion

                #region set user unable/disable.
                if (dtPerson.Rows[0]["pers_isenabled"].ToString().ToLower() != "y")
                {
                    IsEnabled = false;
                    IsValid = false;
                    ModelState.AddModelError("Error", "Rights to User are not Provide Contact to Admin");
                    return IsValid;
                }
                #endregion

                string sGroupName = "";
                int iGroupCompanyID = 0;
                sQuery = "Select isnull(comp_groupcompany,0)comp_groupcompany,comp_name,comp_membershipstatus,comp_stage,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany,comp_companyid,comp_InvoiceByGroup,comp_nursinghomename";
                sQuery += " From Company(Nolock) Where comp_companyid=" + iCompanyID;

                DataTable dtCompany = MvcApplication.GetDataTable(sQuery);
                if (dtCompany.Rows.Count > 0)
                {
                    string IsGComp = "";
                    IsGComp = Convert.ToString(dtCompany.Rows[0]["comp_isgroupcompany"]);

                    if (IsGComp == "Y")
                    {
                        #region Login For Group Company
                        Session["GroupCompany"] = dtCompany.Rows[0]["comp_isgroupcompany"].ToString();
                        iCompanyID = Convert.ToInt32(dtCompany.Rows[0]["comp_companyid"].ToString());

                        IsGroupCompany = true;

                        if (dtCompany.Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y")
                            IsPaymentByGroup = true;

                        sGroupName = dtCompany.Rows[0]["comp_name"].ToString();
                        Session["GroupName"] = dtCompany.Rows[0]["comp_name"].ToString();
                        Session["NursingHomeName"] = "";
                        #endregion
                    }
                    else
                    {
                        #region Nursing Home Part Of Group

                        iGroupCompanyID = Convert.ToInt32(dtCompany.Rows[0]["comp_groupcompany"].ToString());

                        if (iGroupCompanyID > 0)
                        {

                            sQuery = "Select comp_InvoiceByGroup,comp_companyid,comp_name,comp_nursinghomename From Company(Nolock) Where comp_companyid= " + iGroupCompanyID;
                            DataTable dtGroup = MvcApplication.GetDataTable(sQuery);

                            if (dtGroup.Rows.Count > 0)
                            {
                                Session["GroupName"] = dtGroup.Rows[0]["comp_name"].ToString();
                                Session["NursingHomeName"] = dtCompany.Rows[0]["comp_nursinghomename"].ToString();
                            }

                            if (dtGroup.Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y")
                                IsPaymentByGroup = true;

                            dtGroup.Clear();
                        }
                        else
                        {
                            Session["GroupName"] = "";
                            Session["NursingHomeName"] = dtCompany.Rows[0]["comp_nursinghomename"].ToString();
                        }
                        #endregion

                        Session["GroupCompany"] = null;
                        IsGroupCompany = false;
                    }

                    //Membership Status
                    #region Membership Status
                    Session["MembershipStatus"] = dtCompany.Rows[0]["comp_membershipstatus"].ToString();
                    #endregion

                    int status = 0;
                    if (dtCompany.Rows[0]["comp_stage"].ToString() == "PendingPayment")
                    {
                        //RK:20170819:S: add validation to Hide If Payment entry done with GRP/NH 
                        #region Payment Status.
                        Session["ButtonStatus"] = null;
                        #endregion

                        #region Calculate Cost
                        double dblMembershipAmt = _CalculateMembershipAmount(IsGroupCompany, IsPaymentByGroup, iCompanyID);
                        if (dblMembershipAmt > 0)
                        {
                            if (IsGroupCompany == true && IsPaymentByGroup == true)
                            {
                                Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                            }
                            else if (IsGroupCompany == false && IsPaymentByGroup == false)
                            {
                                Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                            }
                        }
                        else
                            status = 1;
                        #endregion

                    }
                    else
                        status = 1;


                    if (status == 1)
                        Session["Status"] = null;
                    //RK:20170819:E: add validation to Hide If Payment entry done with GRP/NH 

                    Session["UserType"] = "person";
                    Session["Companyid"] = Convert.ToString(dtCompany.Rows[0]["comp_companyid"]);
                    Session["personid"] = iPersonID;



                    dtCompany.Clear();
                    dtPerson.Clear();

                }
            }


            return IsValid;
        }

        //New Customization
        public bool _ValidatePortalUserOld(string sUserName, string sPassword)
        {
            //MvcApplication.LogonWebService();
            bool IsValid = false, IsGroupCompany = false, IsPaymentByGroup = false, IsEnabled = false;
            int iCompanyID = 0, iPersonID = 0;
            string sGroupName = "", IsGComp = "";
            int iGroupCompanyID = 0;

            DataSet dsPerson = new DataSet();
            try
            {
                dsPerson = MvcApplication.Sp_ValidatePortalUser(sUserName.Trim(), sPassword);

                DataAccess.Generatelog("\n dsPerson:" + dsPerson.Tables.Count);

                if (dsPerson.Tables.Count > 0)
                {
                    //Table 0
                    if (dsPerson.Tables[0].Rows.Count > 0)
                    {
                        DataAccess.Generatelog("\n dsPerson[0]");

                        IsValid = true;
                        iPersonID = Convert.ToInt32(dsPerson.Tables[0].Rows[0]["pers_personid"].ToString());
                        iCompanyID = Convert.ToInt32(dsPerson.Tables[0].Rows[0]["pers_companyid"].ToString());

                        #region Session Values
                        Session["Menu_GroupdDetails"] = dsPerson.Tables[0].Rows[0]["pers_Menu_GroupdDetails"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_GroupdDetails"].ToString();
                        Session["Menu_MyNursingHome"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyNursingHome"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyNursingHome"].ToString();
                        Session["Menu_MyPeopleAdmin"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyPeopleAdmin"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyPeopleAdmin"].ToString();
                        Session["Menu_MyVetting"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyVetting"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyVetting"].ToString();
                        Session["Menu_MyPayments"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyPayments"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyPayments"].ToString();
                        Session["Menu_Events"] = dsPerson.Tables[0].Rows[0]["pers_Menu_Events"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_Events"].ToString();
                        Session["Menu_Recruitment"] = dsPerson.Tables[0].Rows[0]["pers_Menu_Recruitment"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_Recruitment"].ToString();
                        Session["Menu_MyQueries"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyQueries"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyQueries"].ToString();
                        Session["Menu_MyTraining"] = dsPerson.Tables[0].Rows[0]["pers_Menu_MyTraining"].ToString() == "" ? "N" : dsPerson.Tables[0].Rows[0]["pers_Menu_MyTraining"].ToString();
                        #endregion

                        #region set user unable/disable.
                        if (dsPerson.Tables[0].Rows[0]["pers_isenabled"].ToString().ToLower() != "y")
                        {
                            IsEnabled = false;
                            IsValid = false;
                            ModelState.AddModelError("Error", "Rights to User are not Provide Contact to Admin");
                            return IsValid;
                        }
                        #endregion
                    }

                    //Table 1
                    if (dsPerson.Tables[1].Rows.Count > 0)
                    {
                        DataAccess.Generatelog("\n dsPerson[1]");
                        //if (!String.IsNullOrEmpty(dsPerson.Tables[1].Rows[0]["comp_isgroupcompany"].ToString()))
                        IsGComp = Convert.ToString(dsPerson.Tables[1].Rows[0]["comp_isgroupcompany"]);
                        if (IsGComp == "Y")
                        {
                            #region Login For Group Company
                            Session["comp_GroupCompany"] = dsPerson.Tables[1].Rows[0]["comp_isgroupcompany"].ToString();
                            iCompanyID = Convert.ToInt32(dsPerson.Tables[1].Rows[0]["comp_companyid"].ToString());

                            IsGroupCompany = true;

                            if (dsPerson.Tables[1].Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y")
                                IsPaymentByGroup = true;

                            sGroupName = dsPerson.Tables[1].Rows[0]["Comp_name"].ToString();
                            Session["GroupName"] = dsPerson.Tables[1].Rows[0]["Comp_name"].ToString();
                            Session["NursingHomeName"] = "";
                            #endregion
                        }
                        else
                        {

                            #region Nursing Home Part Of Group
                            iGroupCompanyID = Convert.ToInt32(dsPerson.Tables[1].Rows[0]["comp_groupcompany"].ToString());

                            if (iGroupCompanyID > 0)
                            {
                                if (dsPerson.Tables[2].Rows.Count > 0)
                                {
                                    Session["GroupName"] = dsPerson.Tables[1].Rows[0]["Comp_name"].ToString();
                                    Session["NursingHomeName"] = dsPerson.Tables[2].Rows[0]["comp_nursinghomename"].ToString();
                                }

                                if (dsPerson.Tables[2].Rows[0]["comp_InvoiceByGroup"].ToString().ToLower() == "y")
                                    IsPaymentByGroup = true;
                            }
                            else
                            {
                                Session["GroupName"] = "";
                                Session["NursingHomeName"] = dsPerson.Tables[1].Rows[0]["Comp_nursinghomename"].ToString();
                            }
                            #endregion

                            Session["GroupCompany"] = null;
                            IsGroupCompany = false;
                        }

                        if (!String.IsNullOrEmpty(dsPerson.Tables[1].Rows[0]["Comp_membershipstatus"].ToString()))
                            Session["MembershipStatus"] = dsPerson.Tables[1].Rows[0]["Comp_membershipstatus"].ToString();

                        int status = 0;
                        if (dsPerson.Tables[1].Rows[0]["comp_stage"].ToString() == "PendingPayment")
                        {
                            //RK:20170819:S: add validation to Hide If Payment entry done with GRP/NH 
                            #region Payment Status.
                            Session["ButtonStatus"] = null;
                            #endregion

                            double dblMembershipAmt = _CalculateMembershipAmount(IsGroupCompany, IsPaymentByGroup, iCompanyID);
                            if (dblMembershipAmt > 0)
                            {
                                if (IsGroupCompany == true && IsPaymentByGroup == true)
                                {
                                    Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                                }
                                else if (IsGroupCompany == false && IsPaymentByGroup == false)
                                {
                                    Session["Status"] = "Payment is Pending - Membership Fee = € " + " " + dblMembershipAmt + " Click here to Make Payment ";
                                }
                            }
                            else
                                status = 1;
                        }
                        else
                            status = 1;


                        if (status == 1)
                            Session["Status"] = null;


                        Session["UserType"] = "person";
                        Session["Companyid"] = iCompanyID;
                        Session["personid"] = iPersonID;
                    }

                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Error In _ValidatePortalUser methos:" + ex.Message);
                DataAccess.Generatelog("Error In _ValidatePortalUser methos:" + ex.Message);
            }

            return IsValid;
        }

        public Double _CalculateMembershipAmount(bool IsGroupCompany, bool IsPaymentByGroup, int iCompanyID)
        {
            //MvcApplication.LogonWebService();
            try
            {
                double dblMembershipAmt = 0.00;
                DataSet ds = new DataSet();
                double dblProdPrice = 0.0;
                int iCount = 0;

                dblProdPrice = MvcApplication.GetProductCost(0, "MEMBERSHIP");

                //DataSet dsMaxBeds = DataAccess.getDataWithFieldList("custom_captions", "capt_family='comp_MaxBeds' and capt_familytype ='Choices'", "capt_code", "");
                DataTable dtMaxBeds = MvcApplication.GetDataTable("Select ISNULL(capt_code,0) capt_code FROM custom_captions(Nolock) Where capt_family='comp_MaxBeds' and capt_familytype ='Choices' order by Capt_Code desc");
                string _where = "and 1=1 ";
                //S:
                if (IsGroupCompany == true && IsPaymentByGroup == true)
                    _where = " and comp_groupcompany=" + iCompanyID;
                else
                {
                    _where = " and comp_companyid=" + iCompanyID;

                    iCount = MvcApplication.GetCompanyRegBedsLevel(iCompanyID);
                    if (iCount > 0)
                        iCount = iCount - 1; // already increamented in loop.
                }
                //E:

                //RK:20170130:Display Amount if Company stage != MembershipPaid.
                DataTable dtCompany = MvcApplication.GetDataTable("Select comp_companyid,comp_registeredbeds FROM Company(Nolock) Where comp_stage!='MembershipPaid' " + _where + " Order by comp_registeredbeds desc");

                if (dtCompany.Rows.Count > 0)
                {
                    #region Calculate Beds and cost.
                    foreach (DataRow RowData in dtCompany.Rows)
                    {
                        iCount++;
                        double dblMaxBeds = 0;
                        double RegisterdBeds = 0;

                        if (!String.IsNullOrEmpty(RowData["comp_registeredbeds"].ToString()))
                        {
                            RegisterdBeds = Convert.ToDouble(RowData["comp_registeredbeds"].ToString());
                        }

                        if (iCount == 1)
                        {
                            dblMaxBeds = Convert.ToDouble(dtMaxBeds.Rows[0]["capt_code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            else
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                        }
                        else if (iCount > 1 && iCount < 6)
                        {
                            dblMaxBeds = Convert.ToDouble(dtMaxBeds.Rows[1]["capt_code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            else
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                        }
                        else if (iCount > 5 && iCount < 11)
                        {
                            dblMaxBeds = Convert.ToDouble(dtMaxBeds.Rows[2]["capt_code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            else
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                        }
                        else
                        {
                            dblMaxBeds = Convert.ToDouble(dtMaxBeds.Rows[3]["capt_code"].ToString());

                            if (RegisterdBeds >= dblMaxBeds)
                                dblMembershipAmt += dblMaxBeds * dblProdPrice;
                            else
                                dblMembershipAmt += RegisterdBeds * dblProdPrice;
                        }
                    }
                    #endregion

                }

                return dblMembershipAmt;
            }
            catch (Exception ex)
            {
                return 0.00;
                DataAccess.Generatelog("Error in CalculateMembershipAmount");
                DataAccess.Generatelog("Error Details in CalculateMembershipAmount : " + ex.StackTrace.ToString());
            }

        }

        public Double _DisplayMembershipAmount(int CompId)
        {
            double dblProdPrice = 0.0;
            try
            {
                string _Query = " Select comp_InvoiceByGroup,ISNULL(comp_isgroupcompany,'N')comp_isgroupcompany From Company(Nolock) Where comp_companyid = " + CompId;
                DataTable dtcompany = MvcApplication.GetDataTable(_Query);
                if (dtcompany.Rows.Count > 0)
                {
                    bool IsPaymentByGroup = false, IsGroupCompany = false;
                    if (Convert.ToString(dtcompany.Rows[0]["comp_InvoiceByGroup"]).ToLower() == "y")
                        IsPaymentByGroup = true;
                    if (Convert.ToString(dtcompany.Rows[0]["comp_isgroupcompany"]).ToLower() == "y")
                        IsGroupCompany = true;

                    HomeController objHome = new HomeController();
                    dblProdPrice = objHome._CalculateMembershipAmount(IsGroupCompany, IsPaymentByGroup, CompId);
                }
            }
            catch (Exception ex)
            {
                DataAccess.Generatelog("Display Membership Amount:" + ex.Message);
            }
            return dblProdPrice;
        }
    }
}
